using System;
using System.Collections.Generic;

namespace Lumen.Simulation
{
    [Serializable]
    public sealed class Rules
    {
        public int[] start, deposits, shopCost, homeCost, recipe;
        public int capacity, workTicks, gatherTicks, initialPeople, perHome, limit;
        public void Validate()
        {
            foreach (var a in new[]{start,shopCost,homeCost,recipe})
                if (a == null || a.Length != 4 || Array.Exists(a,v=>v<0 || v>capacity))
                    throw new ArgumentException("Invalid stock or cost");
            if (deposits == null || deposits.Length != 3 || Array.Exists(deposits,v=>v<=0)
                || capacity<1 || initialPeople<1 || limit<initialPeople || perHome<1
                || recipe[3]!=0 || recipe[0]<1 || recipe[1]<1 || workTicks<1 || gatherTicks<1)
                throw new ArgumentException("Invalid scenario");
        }
    }

    public enum Site { Empty, Wood, Stone, Food, Store, Rock, Workshop, Home }
    public enum Job { Idle, Out, Gather, Deliver, Collect, Supply, Craft, Return }
    public enum Result { Ok, BadSite, Occupied, Cost, Limit, Invalid }

    public sealed class Person
    {
        public int Cell {get; internal set;}
        public int From {get; internal set;}
        public Job Task {get; internal set;}
        public int Item {get; internal set;} = -1;
        public int Target {get; internal set;}
        internal int Timer;
        internal int Shop;
        internal int[] Bag = new int[4];
        public int Cargo(int item) => Bag[item];
    }

    public sealed class Settlement
    {
        public const int Width=13, Height=11, Store=70, Door=Store-Width, Step=4;
        public static int Id(int x,int z)=>z*Width+x;
        // Only odd/odd cells may contain sites. Even rows and columns form permanent lanes.
        public static bool Plot(int i)=>i>=0 && i<Width*Height && i%Width%2==1 && i/Width%2==1;
        readonly Site[] sites = new Site[Width*Height];
        readonly int[] source={Id(1,7),Id(11,7),Id(3,1)};
        readonly bool[] busy=new bool[Width*Height];
        readonly int[] stock, left, incoming=new int[4], reserved=new int[4];
        readonly List<Person> people=new List<Person>();
        readonly Rules rules;
        int cursor;
        public int Tick {get;private set;}
        public int Produced {get;private set;}
        public IReadOnlyList<Person> People=>people;
        public int Stock(int i)=>stock[i];
        public int Free(int i)=>stock[i]-reserved[i];
        public int Incoming(int i)=>incoming[i];
        public int Remaining(int i)=>left[i];
        public Site At(int cell)=>sites[cell];
        public Settlement(Rules config)
        {
            config.Validate();
            rules=config;
            stock=(int[])rules.start.Clone();
            left=(int[])rules.deposits.Clone();
            sites[Store]=Site.Store;
            for(int i=0;i<3;i++) sites[source[i]]=(Site)(i+1);
            foreach(int i in new[]{Id(3,7),Id(9,3),Id(7,9),Id(1,3)}) sites[i]=Site.Rock;
            for(int i=0;i<rules.initialPeople;i++) Spawn();
        }
        void Spawn()=>people.Add(new Person{Cell=Door,From=Door,Target=Door});
        bool Has(int[] cost)
        {
            for(int i=0;i<4;i++) if(Free(i)<cost[i]) return false;
            return true;
        }
        public Result Check(Site kind,int cell)
        {
            if(kind!=Site.Workshop && kind!=Site.Home) return Result.Invalid;
            if(!Plot(cell)) return Result.BadSite;
            if(sites[cell]!=Site.Empty) return Result.Occupied;
            if(kind==Site.Home && people.Count+rules.perHome>rules.limit) return Result.Limit;
            return Has(kind==Site.Home?rules.homeCost:rules.shopCost)?Result.Ok:Result.Cost;
        }
        public Result Build(Site kind,int cell)
        {
            var result=Check(kind,cell);
            if(result!=Result.Ok) return result;
            var cost=kind==Site.Home?rules.homeCost:rules.shopCost;
            for(int i=0;i<4;i++) stock[i]-=cost[i];
            sites[cell]=kind;
            if(kind==Site.Home) for(int i=0;i<rules.perHome;i++) Spawn();
            return Result.Ok;
        }
        void Assign(Person p)
        {
            if(stock[3]+incoming[3]<rules.capacity && Has(rules.recipe))
            {
                for(int s=0;s<sites.Length;s++)
                {
                    if(sites[s]!=Site.Workshop || busy[s]) continue;
                    busy[s]=true;
                    incoming[3]++;
                    for(int i=0;i<4;i++) reserved[i]+=rules.recipe[i];
                    p.Shop=s;
                    p.Task=Job.Collect;
                    p.Target=Door;
                    return;
                }
            }
            for(int n=0;n<3;n++)
            {
                int i=cursor++%3;
                cursor%=3;
                if(left[i]<=0 || busy[source[i]] || stock[i]+incoming[i]>=rules.capacity) continue;
                busy[source[i]]=true;
                incoming[i]++;
                p.Item=i;
                p.Task=Job.Out;
                p.Target=source[i]-Width;
                return;
            }
        }
        public void Advance()
        {
            Tick++;
            foreach(var p in people)
            {
                if(Tick%Step==0) p.From=p.Cell;
                if(p.Task==Job.Idle) { Assign(p); continue; }
                if(p.Cell!=p.Target)
                {
                    if(Tick%Step!=0) continue;
                    int x=p.Cell%Width, z=p.Cell/Width, tx=p.Target%Width, tz=p.Target/Width;
                    if(z==tz) p.Cell+=Math.Sign(tx-x);
                    else if(x%2==1) p.Cell+=x<=tx?1:-1;
                    else p.Cell+=Width*Math.Sign(tz-z);
                    continue;
                }
                if(p.From!=p.Cell) continue;
                if(p.Timer>0 && --p.Timer>0) continue;
                switch(p.Task)
                {
                    case Job.Out:
                        p.Task=Job.Gather; p.Timer=rules.gatherTicks; break;
                    case Job.Gather:
                        left[p.Item]--; p.Bag[p.Item]++;
                        busy[source[p.Item]]=false;
                        p.Target=Door; p.Task=Job.Deliver; break;
                    case Job.Collect:
                        for(int i=0;i<4;i++)
                        {
                            reserved[i]-=rules.recipe[i];
                            stock[i]-=rules.recipe[i];
                            p.Bag[i]=rules.recipe[i];
                        }
                        p.Task=Job.Supply; p.Target=p.Shop-Width; break;
                    case Job.Supply:
                        p.Task=Job.Craft; p.Timer=rules.workTicks; break;
                    case Job.Craft:
                        Array.Clear(p.Bag,0,4); p.Item=3; p.Bag[3]=1;
                        Produced++; busy[p.Shop]=false; p.Target=Door; p.Task=Job.Return; break;
                    case Job.Return:
                    case Job.Deliver:
                        stock[p.Item]++; incoming[p.Item]--; p.Bag[p.Item]=0;
                        p.Task=Job.Idle; p.Item=-1; break;
                }
            }
        }
    }
}
