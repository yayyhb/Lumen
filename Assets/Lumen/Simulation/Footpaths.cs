using System;

namespace Lumen.Simulation
{
    // Eight samples per three-metre cell. Accumulate distance, never time spent standing still.
    public sealed class Footpaths
    {
        public const int Samples=8,Width=ZoneSimulation.Width*Samples,Height=RiverMap.Rows*Samples;
        readonly int Size;
        readonly ValleyLayout map;
        public int PixelHeight=>map.Rows*Samples;
        public Footpaths(ValleyLayout valley=null)
        {
            map=valley??new ValleyLayout(0,0);
            Size=Width*PixelHeight;
            wear=new byte[Size]; known=new byte[Size]; recent=new byte[Size/8];
            changed=new bool[map.Rows*ZoneSimulation.Width];
        }
        public const int PathThreshold=54, Road=255;
        readonly byte[] wear,known,recent;
        readonly bool[] changed;
        public int Revision {get; private set;}
        internal byte[] Visible=>known;
        int Index(int x,int z)=>Math.Min(PixelHeight-1,Math.Max(0,(2*z+300)/75))*Width+
            Math.Min(Width-1,Math.Max(0,(2*x+300)/75));
        public int At(int x,int z)=>known[Index(x,z)];
        internal int Traffic(int x,int z)=>wear[Index(x,z)];
        static int Cell(int i)=>ZoneSimulation.Id(i%Width/Samples,i/Width/Samples);

        internal bool RoadThroughPlot(int cell)
        {
            int start=(ZoneSimulation.CellZ(cell)*Width+ZoneSimulation.CellX(cell))*Samples;
            for(int row=0;row<Samples;row++)
            for(int col=0;col<Samples;col++)
                if(wear[start+row*Width+col]==Road) return true;
            return false;
        }

        // One grace period after use. Age by simulation time, never by wall clock.
        internal void Regrow()
        {
            for(int i=0;i<Size;i++)
            {
                if(wear[i]==0 || wear[i]==Road || (recent[i>>3]&(1<<(i&7)))!=0) continue;
                wear[i]=(byte)Math.Max(0,wear[i]-8);
                changed[Cell(i)]=true;
            }
            Array.Clear(recent,0,recent.Length);
        }

        internal void Compact(int x0,int z0,int dx,int dz,ZoneSimulation zone)
        {
            for(int j=0;j<=12;j++)
            {
                int x=300+2*(x0+dx*j/12),z=300+2*(z0+dz*j/12);
                for(int v=Math.Max(0,z/75-3);v<=Math.Min(PixelHeight-1,z/75+3);v++)
                for(int u=Math.Max(0,x/75-3);u<=Math.Min(Width-1,x/75+3);u++)
                {
                    int a=u*75+37-x,b=v*75+37-z;
                    if(a*a+b*b>160*160 || map.OnRiver(v/Samples)) continue;
                    int i=v*Width+u;
                    int cell=Cell(i);
                    if(zone.Sectors[zone.SectorAt(cell)].Owner!=FactionId.Player ||
                       (zone.IsLandPlot(cell) && !zone.IsPlotFree(cell))) continue;
                    wear[i]=Road;
                    changed[Cell(i)]=true;
                }
            }
        }

        internal void Walk(int x0,int z0,int x1,int z1)
        {
            int dx=x1-x0,dz=z1-z0;
            int distance=(int)Math.Round(Math.Sqrt(dx*dx+dz*dz));
            if(distance==0) return;
            int parts=(distance+24)/25;
            for(int j=0;j<parts;j++)
            {
                // Half-centimetre coordinates relative to the southwest edge of the map.
                int x=300+2*x0+dx*(2*j+1)/parts,z=300+2*z0+dz*(2*j+1)/parts;
                for(int v=Math.Max(0,z/75-2);v<=Math.Min(PixelHeight-1,z/75+2);v++)
                for(int u=Math.Max(0,x/75-2);u<=Math.Min(Width-1,x/75+2);u++)
                {
                    if(map.OnRiver(v/Samples)) continue;
                    int a=u*75+37-x,b=v*75+37-z;
                    int weight=19600-a*a-b*b;
                    if(weight<=0) continue;
                    int i=v*Width+u,amount=(weight*distance+49000*parts)/(98000*parts);
                    if(amount==0 || wear[i]==Road) continue;
                    recent[i>>3]|=(byte)(1<<(i&7));
                    wear[i]=(byte)Math.Min(Road-1,wear[i]+amount);
                    changed[ZoneSimulation.Id(u/Samples,v/Samples)]=true;
                }
            }
        }

        // Do not show new enemy tracks outside current sight. Keep the last observed surface.
        internal void Observe(VisibilityState[] sight)
        {
            bool update=false;
            for(int c=0;c<changed.Length;c++)
            {
                if(!changed[c] || sight[c]!=VisibilityState.Visible) continue;
                int at=(ZoneSimulation.CellZ(c)*Width+ZoneSimulation.CellX(c))*Samples;
                for(int row=0;row<Samples;row++,at+=Width) Array.Copy(wear,at,known,at,Samples);
                changed[c]=false;
                update=true;
            }
            if(update) Revision++;
        }

        internal uint Fingerprint()
        {
            uint result=0;
            for(int i=0;i<Size;i++) result=unchecked(result*31+wear[i]+256u*known[i]);
            foreach(byte b in recent) result=unchecked(result*31+b);
            return result;
        }

        internal string Save()
        {
            var bytes=new byte[Size*2+recent.Length];
            Array.Copy(wear,bytes,Size);
            Array.Copy(known,0,bytes,Size,Size);
            Array.Copy(recent,0,bytes,Size*2,recent.Length);
            return "2:"+Convert.ToBase64String(bytes);
        }
        internal void Load(string data)
        {
            if(data==null) throw new ArgumentException("Missing path data");
            bool old=!data.StartsWith("2:",StringComparison.Ordinal);
            int length=Size*2+(old?0:recent.Length);
            if(data.Length!=(length+2)/3*4+(old?0:2)) throw new ArgumentException("Invalid path data");
            var bytes=Convert.FromBase64String(old?data:data.Substring(2));
            if(bytes.Length!=length) throw new ArgumentException("Invalid path grid");
            if(!old) Array.Copy(bytes,Size*2,recent,0,recent.Length);
            Array.Copy(bytes,wear,Size);
            Array.Copy(bytes,Size,known,0,Size);
            for(int i=0;i<Size;i++)
            {
                if(old)
                {
                    if(known[i]>wear[i]) throw new ArgumentException("Invalid observed wear");
                    if(wear[i]==Road) wear[i]=Road-1;
                    if(known[i]==Road) known[i]=Road-1;
                }
                if((known[i]==Road && wear[i]!=Road) ||
                   ((wear[i]!=0 || known[i]!=0) && map.OnRiver(i/Width/Samples)))
                    throw new ArgumentException("Invalid road surface");
                if(known[i]!=wear[i]) changed[Cell(i)]=true;
            }
            Revision++;
        }
    }
}
