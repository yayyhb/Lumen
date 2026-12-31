using System;
using static Lumen.Simulation.ZoneSimulation;

namespace Lumen.Simulation
{
    public enum FoodKind { Berries, Fish, Meat }

    // Buildings occupy odd/odd plots. The remaining nodes stay connected as settlements grow.
    public static class RiverMap
    {
        public const int Rows=33,Middle=16;
        public const string Version="river-pc6-1";
        const int Cells=Rows*Width;
        // Food plots retain their PC-6 IDs, worker destinations and remaining stock.
        public static FoodKind FoodAt(int cell)
        {
            int z=CellZ(cell);
            if(z==Middle-3 || z==Middle+3) return FoodKind.Fish;
            return cell==Id(1,1) || cell==Id(Width-2,Rows-2)?FoodKind.Berries:FoodKind.Meat;
        }

        public static int BankDirection(int cell)=>CellZ(cell)<Middle?1:-1;
        public static bool OnRiver(int z)=>z>=Middle-1 && z<=Middle+1;
        public static bool Bridge(int x)=>x==4 || x==12 || x==20;
        public static bool Water(int x,int z)=>OnRiver(z) && !Bridge(x);
        public static bool Path(int cell)
        {
            if((uint)cell>=Cells) return false;
            int x=CellX(cell),z=CellZ(cell);
            return !Water(x,z) && (x%2==0 || z%2==0);
        }

        // Bounded A* workspace per zone. Prices are read afresh at each decision.
        internal sealed class Navigation
        {
            readonly int[] cost,score,first,open;
            public Navigation(int cells)
            {
                cost=new int[cells]; score=new int[cells]; first=new int[cells]; open=new int[cells];
            }
            static int Estimate(int a,int b)
            {
                int dx=Math.Abs(CellX(a)-CellX(b)),dz=Math.Abs(CellZ(a)-CellZ(b));
                return 80*Math.Max(dx,dz)+32*Math.Min(dx,dz);
            }

            public int Next(ZoneSimulation zone,FactionId owner,int start,int target,bool local)
            {
                var map=zone.Valley;
                if(!map.Path(start) || !map.Path(target)) throw new ArgumentException("Off river path");
                if(start==target) return target;
                Array.Clear(cost,0,cost.Length);
                cost[start]=1;
                open[0]=start;
                int count=1;
                while(count>0)
                {
                    int best=0;
                    for(int i=1;i<count;i++)
                        if(score[open[i]]<score[open[best]] ||
                          (score[open[i]]==score[open[best]] && open[i]<open[best])) best=i;
                    int at=open[best];
                    open[best]=open[--count];
                    if(at==target) return first[at];
                    int x=CellX(at),z=CellZ(at);
                    for(int dz=-1;dz<=1;dz++)
                    for(int dx=-1;dx<=1;dx++)
                    {
                        if((dx==0 && dz==0) || (uint)(x+dx)>=Width || (uint)(z+dz)>=map.Rows) continue;
                        int next=Id(x+dx,z+dz);
                        if(!map.Path(next)) continue;
                        if(local && zone.Sectors[zone.SectorAt(next)].Owner!=owner) continue;
                        bool diagonal=dx!=0 && dz!=0;
                        if(diagonal)
                        {
                            if(map.OnRiver(z) || map.OnRiver(z+dz)) continue;
                            int flank=x%2==1?Id(x,z+dz):Id(x+dx,z);
                            if(local && zone.Sectors[zone.SectorAt(flank)].Owner!=owner) continue;
                            if(zone.VisibilityAt(owner,flank)!=VisibilityState.Visible || !zone.IsPlotFree(flank)) continue;
                        }
                        int discount=0;
                        if(zone.VisibilityAt(owner,at)==VisibilityState.Visible &&
                           zone.VisibilityAt(owner,next)==VisibilityState.Visible)
                        {
                            // Sample along the edge, so a crossing alone gives little incentive.
                            for(int k=1;k<=4;k++)
                            {
                                int wear=zone.Trails.Traffic(x*300+dx*k*60,z*300+dz*k*60);
                                discount+=wear==Footpaths.Road?5:wear>=Footpaths.PathThreshold?3:0;
                            }
                        }
                        int price=cost[at]+(diagonal?(100-discount)*141/100:100-discount);
                        if(cost[next]!=0 && price>=cost[next]) continue;
                        if(cost[next]==0) open[count++]=next;
                        cost[next]=price;
                        score[next]=price+Estimate(next,target);
                        first[next]=at==start?next:first[at];
                    }
                }
                if(local) return start;
                throw new InvalidOperationException("No river route");
            }
        }
    }

    public sealed partial class ZoneSimulation
    {
        RiverMap.Navigation navigation;
        public int RiverStep(FactionId owner,int cell,int target,bool local=false)
        {
            if(Trails==null) throw new InvalidOperationException("No river map");
            if(navigation==null) navigation=new RiverMap.Navigation(MapCells);
            return navigation.Next(this,owner,cell,target,local);
        }
        public static int TravelTicks(int from,int to,int ticks)=>
            CellX(from)!=CellX(to) && CellZ(from)!=CellZ(to)?(ticks*141+50)/100:ticks;
        public int MapHeight=>Rules.RiverCrossing?Valley.Rows:Height;
        public Footpaths Trails {get;}
        public int MapCells=>Width*MapHeight;
        public int Lane(int cell)=>NearestLane(cell,MapHeight,Valley);
        public bool IsLandPlot(int cell)=>(uint)cell<MapCells && CellX(cell)%2==1 && CellZ(cell)%2==1 &&
            (!Rules.RiverCrossing || !Valley.OnRiver(CellZ(cell)));

        void SetupClassicRiver()
        {
            for(int col=0;col<3;col++)
            for(int row=0;row<4;row++)
            {
                int s=4*col+row, x=4+col*8;
                int z=row==0?4:row==1?12:row==2?20:28;
                int min=row==0?0:row==1?8:row==2?17:25;
                int max=row==0?7:row==1?16:row==2?24:32;
                sectors[s]=new SectorState(s,col==0?0:x-3,x+4,min,max,Id(x,z),
                    s==0?FactionId.Player:s==11?FactionId.Enemy:FactionId.None);
            }
            // Mirror each southern group across the valley, keeping the bridge approaches clear.
            void Pair(int x,int z,int item)
            {
                AddDeposit(Id(x,z),item);
                AddDeposit(Id(Width-1-x,RiverMap.Rows-1-z),item);
            }
            for(int x=1;x<Width;x+=8)
            {
                Pair(x,5,0); Pair(x+4,5,1); Pair(x,1,2);
                Pair(x+2,11,0); Pair(x+6,11,1); Pair(x,13,2);
                rocks.Add(Id(x+6,7));
                rocks.Add(Id(Width-1-x-6,25));
            }
        }

        void SetupRiver()
        {
            if(Valley.Key==0) SetupClassicRiver();
            else GenerateValley();
            var own=CreateBuilding(BuildingKind.Store,FactionId.Player,Valley.Key==0?Id(3,3):foundingPlots[0]);
            var rival=CreateBuilding(BuildingKind.Store,FactionId.Enemy,Valley.Key==0?Id(21,29):foundingPlots[3]);
            for(int i=0;i<Rules.initialPeople;i++)
            {
                SpawnCivilian(own.Owner,DoorOf(own.Cell));
                SpawnCivilian(rival.Owner,DoorOf(rival.Cell));
            }
            HouseFounders(own.Owner);
            HouseFounders(rival.Owner);
        }
    }
}
