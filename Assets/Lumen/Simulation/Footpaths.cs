using System;

namespace Lumen.Simulation
{
    // Eight samples per three-metre cell. Accumulate distance, never time spent standing still.
    public sealed class Footpaths
    {
        public const int Samples=8,Width=ZoneSimulation.Width*Samples,Height=RiverMap.Rows*Samples;
        const int Size=Width*Height;
        readonly byte[] wear=new byte[Size],known=new byte[Size];
        readonly bool[] changed=new bool[Size/(Samples*Samples)];
        public int Revision {get; private set;}
        internal byte[] Visible=>known;
        public int At(int x,int z)=>known[Math.Min(Height-1,Math.Max(0,(2*z+300)/75))*Width+
            Math.Min(Width-1,Math.Max(0,(2*x+300)/75))];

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
                for(int v=Math.Max(0,z/75-2);v<=Math.Min(Height-1,z/75+2);v++)
                for(int u=Math.Max(0,x/75-2);u<=Math.Min(Width-1,x/75+2);u++)
                {
                    if(RiverMap.OnRiver(v/Samples)) continue;
                    int a=u*75+37-x,b=v*75+37-z;
                    int weight=19600-a*a-b*b;
                    if(weight<=0) continue;
                    int i=v*Width+u,amount=(weight*distance+49000*parts)/(98000*parts);
                    if(amount==0 || wear[i]==255) continue;
                    wear[i]=(byte)Math.Min(255,wear[i]+amount);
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
            return result;
        }

        internal string Save()=>Convert.ToBase64String(wear)+Convert.ToBase64String(known);
        internal void Load(string data)
        {
            if(data==null || data.Length!=Size*8/3) throw new ArgumentException("Invalid path data");
            var bytes=Convert.FromBase64String(data);
            if(bytes.Length!=Size*2) throw new ArgumentException("Invalid path grid");
            Array.Copy(bytes,wear,Size);
            Array.Copy(bytes,Size,known,0,Size);
            for(int i=0;i<Size;i++)
            {
                if(known[i]>wear[i]) throw new ArgumentException("Invalid observed wear");
                if(known[i]!=wear[i]) changed[ZoneSimulation.Id(i%Width/Samples,i/Width/Samples)]=true;
            }
            Revision++;
        }
    }
}
