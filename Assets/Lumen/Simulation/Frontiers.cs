using System;
using System.Collections.Generic;

namespace Lumen.Simulation
{
    [Serializable]
    public sealed class PioneerOrder
    {
        public int cell=-1,step,left,worker=-1,work;
        public PioneerOrder Copy()=>(PioneerOrder)MemberwiseClone();
    }

    public sealed partial class ZoneSimulation
    {
        // 0 neutral, 1 south, 2 north. Old campaigns retain their sector rules.
        byte[] land;
        PioneerOrder[] orders;
        public bool Borders=>land!=null;
        public int BoundaryRevision {get;private set;}
        public FactionId OwnerAt(int cell)=>(uint)cell>=MapCells?FactionId.None:
            Borders?(FactionId)(land[cell]-1):sectors[SectorAt(cell)].Owner;
        public int PioneerTarget(FactionId side)=>Borders?orders[(int)side].cell:-1;
        public int PioneerWork(FactionId side)=>Borders?orders[(int)side].work:0;
        public int StoneTicks=>4*Rules.tickHz;
        public int PioneerId(FactionId side)=>Borders?orders[(int)side].worker:-1;
        static readonly int[] directions={1,-1,Width,-Width};

        bool OwnsLand(FactionId side,SectorState sector)
        {
            for(int z=sector.MinZ;z<=sector.MaxZ;z++)
            for(int x=sector.MinX;x<=sector.MaxX;x++)
                if(OwnerAt(Id(x,z))==side) return true;
            return false;
        }

        void InitBorders()
        {
            if(Valley.Key==0) throw new ArgumentException("Borders require generated valley");
            land=new byte[MapCells];
            orders=new[]{new PioneerOrder(),new PioneerOrder()};
            foreach(var b in buildings)
                if(b.Kind==BuildingKind.Store) Spread(b.Owner,b.Cell,9);
        }

        static bool Within(int a,int b,int radius)
        {
            int dx=CellX(a)-CellX(b),dz=CellZ(a)-CellZ(b);
            return dx*dx+dz*dz<=radius*radius;
        }
        bool Touch(int a,int b)=>(uint)b<MapCells && Manhattan(a,b)==1;
        bool OpenGround(int cell)=>!Valley.OnRiver(CellZ(cell)) || Valley.Bridge(CellX(cell));
        bool Adjacent(FactionId side,int cell)
        {
            foreach(int d in directions)
                if(Touch(cell,cell+d) && OwnerAt(cell+d)==side) return true;
            return false;
        }
        void Mark(FactionId side,int cell)
        {
            land[cell]=(byte)((int)side+1);
            BoundaryRevision++;
        }
        // Cardinal flood within the radius. Unfinished sites block claims and provide no link.
        void Spread(FactionId side,int center,int radius)
        {
            var queue=new Queue<int>();
            var seen=new HashSet<int>{center};
            queue.Enqueue(center);
            while(queue.Count>0)
            {
                int cell=queue.Dequeue();
                if(OwnerAt(cell)==FactionId.None) Mark(side,cell);
                foreach(int d in directions)
                {
                    int next=cell+d;
                    if(!Touch(cell,next) || !Within(center,next,radius) || !seen.Add(next) || !OpenGround(next)) continue;
                    if(OwnerAt(next)!=FactionId.None && OwnerAt(next)!=side) continue;
                    var site=BuildingAt(next);
                    if(site!=null && (site.UnderConstruction || site.Owner!=side)) continue;
                    queue.Enqueue(next);
                }
            }
        }

        bool Claimable(FactionId side,int cell)=>(uint)cell<MapCells && OwnerAt(cell)==FactionId.None &&
            OpenGround(cell) && BuildingAt(cell)==null && Adjacent(side,cell);

        public bool Supported(FactionId side,int cell)
        {
            foreach(var b in buildings)
                if(b.Owner==side && b.Kind==BuildingKind.CivilOutpost && !b.UnderConstruction && Within(cell,b.Cell,6))
                    return true;
            return false;
        }

        public ZoneResult SendPioneer(FactionId side,int first,int step,int length)
        {
            if(!Borders || (uint)side>=2 || length<1 || length>6 || Array.IndexOf(directions,step)<0)
                return ZoneResult.Invalid;
            if(Outcome!=ZoneOutcome.Ongoing && !(side==FactionId.Player && Outcome==ZoneOutcome.Victory))
                return ZoneResult.ZoneEnded;
            if(PioneerTarget(side)>=0) return ZoneResult.Occupied;
            if((uint)first>=MapCells || VisibilityAt(side,first)!=VisibilityState.Visible) return ZoneResult.NotVisible;
            if(!Claimable(side,first) || !Touch(first,first-step) || OwnerAt(first-step)!=side)
                return ZoneResult.WrongTerritory;
            if(PrimaryStoreOf(side)==null || Faction(side).Free(1)<1) return ZoneResult.Cost;
            orders[(int)side]=new PioneerOrder{cell=first,step=step,left=length};
            return ZoneResult.Ok;
        }

        bool AssignPioneer(CivilianEntity c,BuildingEntity store)
        {
            var order=orders[(int)c.Owner];
            if(order.cell<0 || order.worker!=-1) return false;
            if(!Claimable(c.Owner,order.cell) || Faction(c.Owner).Free(1)<1)
            {
                orders[(int)c.Owner]=new PioneerOrder();
                return false;
            }
            order.worker=c.Id;
            c.Task=CivilianJob.Pioneer;
            c.Target=DoorOf(store.Cell);
            Faction(c.Owner).Reserved[1]++;
            return true;
        }

        void EndPioneer(CivilianEntity c,bool flee)
        {
            var f=Faction(c.Owner);
            bool carrying=c.Bag[1]!=0;
            orders[(int)c.Owner]=new PioneerOrder();
            c.Task=CivilianJob.Idle;
            if(c.Bag[1]==0) f.Reserved[1]--;
            else if(flee || PrimaryStoreOf(c.Owner)==null)
            {
                f.FledCargo[1]++;
                c.Bag[1]=0;
            }
            else
            {
                c.Target=DoorOf(PrimaryStoreOf(c.Owner).Cell);
                c.Item=1;
                c.Task=CivilianJob.Deliver;
            }
            if(c.Task!=CivilianJob.Deliver && carrying) f.Incoming[1]--;
        }

        void WorkBoundary(CivilianEntity c,int assistance)
        {
            var order=orders[(int)c.Owner];
            var f=Faction(c.Owner);
            if(c.Bag[1]==0)
            {
                f.Reserved[1]--;
                f.Stock[1]--;
                f.Incoming[1]++; // keep the return slot free if another claim wins
                c.Bag[1]=1;
                c.Target=Lane(order.cell);
                return;
            }
            int rate=Supported(c.Owner,order.cell)?2:1;
            order.work+=rate*(c.Owner==FactionId.Player && assistance==-2?2:1);
            if(order.work<StoneTicks) return;
            f.Incoming[1]--;
            f.Spent[1]++;
            c.Bag[1]=0;
            Mark(c.Owner,order.cell);
            c.Task=CivilianJob.Idle;
            order.worker=-1;
            order.work=0;
            int next=order.cell+order.step;
            if(--order.left>0 && Touch(order.cell,next) && Claimable(c.Owner,next) && f.Free(1)>0)
                order.cell=next;
            else orders[(int)c.Owner]=new PioneerOrder();
        }

        void LoadBorders(ZoneSimulationDto dto)
        {
            if(!Borders)
            {
                if(!string.IsNullOrEmpty(dto.land) || dto.pioneers?.Length>0) throw new ArgumentException("Unexpected frontier data");
                return;
            }
            land=Convert.FromBase64String(dto.land);
            if(land.Length!=MapCells || dto.pioneers?.Length!=2) throw new ArgumentException("Invalid frontier size");
            for(int i=0;i<land.Length;i++)
                if(land[i]>2 || land[i]!=0 && !OpenGround(i)) throw new ArgumentException("Invalid boundary");
            for(int n=0;n<2;n++)
            {
                var o=orders[n]=dto.pioneers[n]?.Copy()??throw new ArgumentException("Missing order");
                if(o.cell==-1 && o.worker==-1 && o.work==0 && o.left==0) continue;
                if((uint)o.cell>=MapCells || !OpenGround(o.cell) || Array.IndexOf(directions,o.step)<0 ||
                   o.left<1 || o.left>6 || (uint)o.work>=StoneTicks) throw new ArgumentException("Invalid order");
                if(o.worker==-1 && o.work==0) continue;
                var c=CivilianById(o.worker);
                if(c==null || (int)c.Owner!=n || c.Task!=CivilianJob.Pioneer || !c.CanWork ||
                   (uint)c.Bag[1]>1 || c.Bag[1]==0 && o.work>0 || c.Bag[1]==1 && c.Target!=Lane(o.cell))
                    throw new ArgumentException("Invalid pioneer");
            }
        }
    }

    public sealed partial class FrontRun
    {
        public int FirstNeutral(int step)
        {
            if(!Zone.Borders || Zone.OwnerAt(Cell)!=Player || (step!=1 && step!=-1 && step!=ZoneSimulation.Width && step!=-ZoneSimulation.Width)) return -1;
            int at=Cell;
            for(int i=0;i<4;i++)
            {
                int next=at+step;
                if((uint)next>=Zone.MapCells || ZoneSimulation.Manhattan(at,next)!=1 || !Visible(next)) break;
                if(Zone.OwnerAt(next)!=Player) return Zone.OwnerAt(next)==FactionId.None?next:-1;
                at=next;
            }
            return -1;
        }
        public bool CanHelpPioneer=>Zone.Borders && Load<0 && GatherLeft==0 && Near(Zone.PioneerTarget(Player),420);
    }
}
