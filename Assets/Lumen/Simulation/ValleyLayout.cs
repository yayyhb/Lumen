using System;
using System.Collections.Generic;
using static Lumen.Simulation.ZoneSimulation;

namespace Lumen.Simulation
{
    // Terrain depends only on the shared number. Settlement rolls use a separate stream.
    public sealed class ValleyLayout
    {
        public const int Version=1;
        public readonly int Key,Attempt,Rows,Middle;
        public readonly bool Highland;
        public int PassCell=>Id(12,Middle+(Highland?-30:30));
        public int Offset=>Middle-RiverMap.Middle;
        readonly int[] crossings={4,12,20};
        public int Crossing(int column)=>crossings[column];
        public bool Bridge(int x)=>Array.IndexOf(crossings,x)>=0;
        public bool OnRiver(int z)=>Math.Abs(z-Middle)<=1;
        public bool Path(int cell)
        {
            if((uint)cell>=Rows*Width) return false;
            int x=CellX(cell),z=CellZ(cell);
            return (!OnRiver(z) || Bridge(x)) && (x%2==0 || z%2==0);
        }

        public ValleyLayout(int key,int attempt,bool highland=false)
        {
            if((uint)key>999999999 || attempt<0 || (key==0 && attempt!=0))
                throw new ArgumentException("Invalid valley key");
            Highland=highland;
            if(highland && key==0) throw new ArgumentException("Highland requires a map key");
            Key=key;
            Attempt=attempt;
            Rows=key==0?RiverMap.Rows:201;
            Middle=RiverMap.Middle;
            if(key==0) return;
            var terrain=new DeterministicRng((ulong)key*2654435761UL);
            Middle=88+terrain.NextInt(13)*2;
            for(int i=0;i<3;i++) crossings[i]=2+i*8+terrain.NextInt(3)*2;
        }
    }

    public sealed partial class ZoneSimulation
    {
        public ValleyLayout Valley {get;}
        public int StartCell {get;private set;}
        readonly int[] foundingPlots=new int[6];
        public int BankDirection(int cell)=>CellZ(cell)<Valley.Middle?1:-1;
        public FoodKind FoodAt(int cell)
        {
            if(Valley==null || Valley.Key==0) return RiverMap.FoodAt(cell);
            if(!Valley.Highland && Math.Abs(CellZ(cell)-Valley.Middle)==3) return FoodKind.Fish;
            int sector=SectorAt(cell);
            return sector==0 || sector==11?FoodKind.Berries:FoodKind.Meat;
        }

        void GenerateValley()
        {
            int m=Valley.Middle;
            var roll=new DeterministicRng(((ulong)Valley.Key<<32)+(uint)Valley.Attempt+1UL);
            roll.NextUInt();
            roll.NextUInt();
            // Draw without replacement. Even rows and columns form a permanent connected network.
            for(int col=0;col<3;col++)
            for(int row=0;row<4;row++)
            {
                int s=4*col+row, x=4+col*8;
                int min=row==0?0:row==1?m-8:row==2?m+1:m+9;
                int max=row==0?m-9:row==1?m:row==2?m+8:MapHeight-1;
                int side=row<2?-1:1;
                bool outer=row==0 || row==3;
                int z=m+side*(outer?14+2*roll.NextInt(6):4);
                var owner=s==0?FactionId.Player:s==11?FactionId.Enemy:FactionId.None;
                sectors[s]=new SectorState(s,col==0?0:x-3,x+4,min,max,Id(x,z),owner);
                var pool=new List<int>();
                for(int dx=-3;dx<=3;dx+=2)
                for(int dz=-3;dz<=3;dz+=2)
                {
                    int plot=Id(x+dx,z+dz);
                    if(!Valley.OnRiver(z+dz) && Math.Abs(z+dz-m)!=3) pool.Add(plot);
                }
                int Take()
                {
                    int index=roll.NextInt(pool.Count);
                    int plot=pool[index];
                    pool.RemoveAt(index);
                    return plot;
                }
                if(owner!=FactionId.None)
                {
                    int first=s==0?0:3;
                    for(int i=0;i<3;i++) foundingPlots[first+i]=Take();
                }
                AddDeposit(Take(),0);
                AddDeposit(Take(),1);
                AddDeposit(outer?Take():Id(x-3+2*roll.NextInt(4),m+side*3),2);
                rocks.Add(Take());
                if(!outer) continue;
                for(int depth=33;depth<Math.Min(m,MapHeight-1-m);depth+=12)
                {
                    int px=x-3+2*roll.NextInt(4);
                    AddDeposit(Id(px,m+side*depth),roll.NextInt(2));
                }
            }
            int store=foundingPlots[0];
            StartCell=Id(CellX(store)+1,CellZ(store)-2);
        }
    }
}
