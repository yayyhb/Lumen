using System;
using static Lumen.Simulation.ZoneSimulation;

namespace Lumen.Simulation
{
    // Fixed lanes never intersect a building plot. Cache a shortest path tree per requested destination.
    public static class RiverMap
    {
        public const int Rows=33,Middle=16;
        public const string Version="river-pc6-1";
        const int Cells=Rows*Width;
        static readonly short[][] routes=new short[Cells][];
        public static bool OnRiver(int z)=>z>=Middle-1 && z<=Middle+1;
        public static bool Bridge(int x)=>x==4 || x==12 || x==20;
        public static bool Water(int x,int z)=>OnRiver(z) && !Bridge(x);
        public static bool Path(int cell)
        {
            if((uint)cell>=Cells) return false;
            int x=CellX(cell),z=CellZ(cell);
            return !Water(x,z) && (x%2==0 || z%2==0);
        }

        public static int Next(int cell,int target)
        {
            if(!Path(cell) || !Path(target)) throw new ArgumentException("Off river path");
            var table=routes[target];
            if(table==null)
            {
                table=new short[Cells];
                var queue=new int[Cells];
                int head=0,end=0;
                void Visit(int node,int parent)
                {
                    if(!Path(node) || table[node]!=0) return;
                    table[node]=(short)(parent+1);
                    queue[end++]=node;
                }
                Visit(target,target);
                while(head<end)
                {
                    int n=queue[head++];
                    Visit(n-Width,n);
                    Visit(n+Width,n);
                    if(CellX(n)>0) Visit(n-1,n);
                    if(CellX(n)<Width-1) Visit(n+1,n);
                }
                routes[target]=table;
            }
            return table[cell]-1;
        }
    }

    public sealed partial class ZoneSimulation
    {
        public int MapHeight=>Rules.RiverCrossing?RiverMap.Rows:Height;
        public Footpaths Trails {get;}
        public int MapCells=>Width*MapHeight;
        public int Lane(int cell)=>NearestLane(cell,MapHeight);
        public bool IsLandPlot(int cell)=>(uint)cell<MapCells && CellX(cell)%2==1 && CellZ(cell)%2==1 &&
            (!Rules.RiverCrossing || !RiverMap.OnRiver(CellZ(cell)));

        void SetupRiver()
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
            var own=CreateBuilding(BuildingKind.Store,FactionId.Player,Id(3,3));
            var rival=CreateBuilding(BuildingKind.Store,FactionId.Enemy,Id(21,29));
            for(int i=0;i<Rules.initialPeople;i++)
            {
                SpawnCivilian(own.Owner,DoorOf(own.Cell));
                SpawnCivilian(rival.Owner,DoorOf(rival.Cell));
            }
        }
    }
}
