using System;
using System.Collections.Generic;
using Lumen.Simulation;
using Lumen.Campaign;

namespace Lumen.Networking
{
    // PC-5 has its own protocol. No timeline commands or currency exist here.
    public enum Intent { Move=20, Order, Strike, Gather, Cancel, Deliver, Village, Child, Parcel, Exports,
        Film, Trade, Depart, Withdraw, Restart }

    [Serializable]
    public sealed class AllianceOrder
    {
        public int seat,revision,person,sequence,tick;
        public Intent kind;
        public int a,b,c;
        public string name;
        public ZoneCommand command;
        public ExpeditionManifest trip;
    }

    [Serializable]
    public sealed class AllianceState
    {
        public int tick,revision;
        public DynastyState[] districts;
        public int[] sequences;
        public Shipment[] cargo;
    }

    [Serializable]
    public sealed class AllianceBoard
    {
        public int seat,tick,revision,sequence,failed=-1,incoming;
        public bool military,won;
        public bool[] online,ready,victories;
        public string[] leaders;
    }

    // Every person and entity is identified by the pair (authenticated seat, local id).
    public sealed class Alliance
    {
        readonly Dynasty[] games;
        readonly int[] sequences,dx,dz,expires;
        readonly bool[] online;
        readonly AllianceOrder[] plans;
        readonly List<Shipment> freight=new List<Shipment>();
        public int Tick {get; private set;}
        public int Revision {get; private set;}=1;
        public int Count=>games.Length;
        public Dynasty District(int seat)=>games[seat];
        public int Failed=>Array.FindIndex(games,g=>g.World.Zone.Outcome==ZoneOutcome.Defeat);
        public int Lost=>Failed>=0?Failed:Array.FindIndex(games,g=>g.World.Health==0);
        public bool Won=>Array.TrueForAll(games,g=>g.World.Peaceful);
        public bool Dirty {get; private set;}
        public void Saved()=>Dirty=false;
        public bool Connected(int seat)=>online[seat];

        public Alliance(params Dynasty[] districts)
        {
            if(districts==null || districts.Length<2 || districts.Length>4 ||
                Array.Exists(districts,d=>d==null || d.Region!=districts[0].Region ||
                    d.World.Zone.Difficulty!=districts[0].World.Zone.Difficulty) ||
                new HashSet<Dynasty>(districts).Count!=districts.Length) throw new ArgumentException("Districts");
            games=(Dynasty[])districts.Clone();
            sequences=new int[Count]; dx=new int[Count]; dz=new int[Count]; expires=new int[Count];
            online=new bool[Count]; online[0]=true;
            plans=new AllianceOrder[Count];
        }

        public AllianceState Export()=>new AllianceState{tick=Tick,revision=Revision,
            districts=Array.ConvertAll(games,g=>g.Export()),sequences=(int[])sequences.Clone(),cargo=freight.ToArray()};

        public static Alliance Restore(CampaignCatalog catalog,ZoneRules rules,AllianceState s)
        {
            if(s==null || s.tick<0 || s.revision<1 || s.districts==null || s.cargo==null ||
               s.sequences==null || s.sequences.Length!=s.districts.Length || Array.Exists(s.sequences,i=>i<0))
                throw new ArgumentException("Invalid alliance");
            var team=new Alliance(Array.ConvertAll(s.districts,d=>new Dynasty(catalog,rules,d))){Tick=s.tick,Revision=s.revision};
            Array.Copy(s.sequences,team.sequences,team.Count);
            int slots=team.games[0].World.Camp.Stock.Length;
            var reserved=new int[team.Count,slots];
            foreach(var t in s.cargo)
            {
                if((uint)t.to>=team.Count || (uint)t.item>=slots || t.amount<1 || t.due<=s.tick ||
                   t.due-s.tick>rules.tickHz*2 || t.amount>team.games[t.to].World.Camp.Incoming[t.item]-reserved[t.to,t.item])
                    throw new ArgumentException("Unreserved cargo");
                reserved[t.to,t.item]+=t.amount;
                team.freight.Add(t);
            }
            return team;
        }

        public void Connect(int seat,bool value)
        {
            online[seat]=value;
            dx[seat]=dz[seat]=0;
            if(!value) plans[seat]=null;
        }

        public AllianceBoard Board(int i)
        {
            var b=new AllianceBoard{seat=i,tick=Tick,revision=Revision,sequence=sequences[i],failed=Lost,
                military=Failed>=0,won=Won,online=(bool[])online.Clone(),ready=Array.ConvertAll(plans,p=>p!=null),
                leaders=Array.ConvertAll(games,g=>g.World.People.leaderName),victories=Array.ConvertAll(games,g=>g.World.Peaceful)};
            foreach(var t in freight) if(t.to==i) b.incoming+=t.amount;
            return b;
        }

        public ZoneResult Apply(int seat,AllianceOrder o)
        {
            if(o==null || (uint)seat>=Count || !online[seat] || o.seat!=seat ||
               o.revision!=Revision || o.sequence!=sequences[seat]+1) return ZoneResult.Invalid;
            var g=games[seat];
            var w=g.World;
            sequences[seat]=o.sequence;
            if(o.tick<0 || o.tick>Tick || Tick-o.tick>2*w.Zone.Rules.tickHz || w.LeaderId!=o.person)
                return ZoneResult.Invalid;
            if(o.kind==Intent.Withdraw) { plans[seat]=null; return ZoneResult.Ok; }
            if(plans[seat]!=null && o.kind!=Intent.Move) return ZoneResult.Occupied;
            if(Lost>=0)
            {
                if(o.kind!=Intent.Restart || (uint)o.a>3 || (uint)o.b>3 ||
                    (g.Region==2?o.name!=RiverScenario.Egypt:!RiverScenario.Known(o.name)) ||
                    (Failed>=0 && o.name!=w.People.home)) return ZoneResult.Invalid;
                plans[seat]=new AllianceOrder{kind=o.kind,a=o.a,b=o.b,name=o.name};
                return ZoneResult.Ok;
            }
            if(o.kind==Intent.Move)
            {
                if(o.a< -100 || o.a>100 || o.b< -100 || o.b>100) return ZoneResult.Invalid;
                dx[seat]=o.a; dz[seat]=o.b; expires[seat]=Tick+4;
                return ZoneResult.Ok;
            }
            ZoneResult result;
            switch(o.kind)
            {
                case Intent.Order:
                    var c=o.command;
                    if(c==null || c.Actor!=FactionId.Player || (uint)c.Kind>8 || (uint)c.BuildingKind>6 ||
                        c.UnitIds?.Length>64 || c.TechId?.Length>64 ||
                        ((c.Kind==ZoneCommandKind.Build || c.Kind==ZoneCommandKind.MoveUnits ||
                          c.Kind==ZoneCommandKind.DefendPosition) && (uint)c.Cell>=ZoneSimulation.CellCount))
                        return ZoneResult.Invalid;
                    result=w.Command(c); break;
                case Intent.Strike: result=w.Strike(o.a); break;
                case Intent.Gather: result=w.Collect(o.a); break;
                case Intent.Deliver: result=w.Deposit(o.a); break;
                case Intent.Cancel: w.CancelGather(); result=ZoneResult.Ok; break;
                case Intent.Village: result=w.Village((VillageAction)o.a,o.b); break;
                case Intent.Child: result=g.WelcomeChild(o.person,o.name,o.a==1)?ZoneResult.Ok:ZoneResult.Invalid; break;
                case Intent.Parcel: result=g.RecoverParcel(o.a)?ZoneResult.Ok:ZoneResult.BadSite; break;
                case Intent.Exports:
                    if((uint)o.a>=g.Region) return ZoneResult.Invalid;
                    g.Road.SetExports(o.a,o.b==1); result=ZoneResult.Ok; break;
                case Intent.Film:
                    if(!g.ShowFilm) return ZoneResult.Invalid;
                    g.DismissFilm(); result=ZoneResult.Ok; break;
                case Intent.Trade: result=Ship(seat,o.a,o.b,o.c); break;
                case Intent.Depart:
                    if(!Won || freight.Count!=0 || (uint)o.a>3 || (uint)o.b>3 ||
                        g.CheckTravel(o.trip)!=TravelStatus.Ready) return ZoneResult.Invalid;
                    var m=o.trip;
                    plans[seat]=new AllianceOrder{kind=o.kind,a=o.a,b=o.b,trip=new ExpeditionManifest{
                        sourceLegacyZoneId=m.sourceLegacyZoneId,targetZoneId=m.targetZoneId,goods=(int[])m.goods.Clone(),
                        extraWorkers=m.extraWorkers,meleeFighters=m.meleeFighters,rangedFighters=m.rangedFighters}};
                    return ZoneResult.Ok;
                default: return ZoneResult.Invalid;
            }
            if(result==ZoneResult.Ok) { Dirty=true; plans[seat]=null; }
            return result;
        }

        ZoneResult Ship(int from,int to,int item,int n)
        {
            if((uint)to>=Count || to==from || (uint)item>=games[from].World.Camp.Stock.Length || n<1)
                return ZoneResult.Invalid;
            if(Array.Exists(plans,p=>p!=null)) return ZoneResult.Occupied;
            var src=games[from].World;
            var dst=games[to].World;
            if(n>src.Camp.Free(item)) return ZoneResult.Cost;
            if(n>dst.Zone.CapacityOf(FactionId.Player)-dst.Camp.Stock[item]-dst.Camp.Incoming[item]) return ZoneResult.Limit;
            src.Camp.Stock[item]-=n;
            src.Camp.Spent[item]+=n;
            dst.Camp.Incoming[item]+=n;
            freight.Add(new Shipment{to=to,item=item,amount=n,due=Tick+2*src.Zone.Rules.tickHz});
            Array.Clear(plans,0,Count);
            return ZoneResult.Ok;
        }

        public void Advance()
        {
            if(Lost>=0) return;
            for(int i=0;i<Count;i++)
            {
                var g=games[i];
                bool active=online[i] && Tick<expires[i];
                bool won=g.World.Peaceful;
                if(g.Step(active?dx[i]:0,active?dz[i]:0))
                {
                    dx[i]=dz[i]=0; plans[i]=null; Dirty=true;
                }
                if(won!=g.World.Peaceful) Dirty=true;
                if(plans[i]!=null && g.CheckTravel(plans[i].trip)!=TravelStatus.Ready) plans[i]=null;
            }
            Tick++;
            for(int j=freight.Count-1;j>=0;j--)
            {
                var t=freight[j];
                if(t.due>Tick) continue;
                var camp=games[t.to].World.Camp;
                camp.Incoming[t.item]-=t.amount;
                camp.Stock[t.item]+=t.amount;
                camp.ExternalReceived[t.item]+=t.amount;
                freight.RemoveAt(j);
                Dirty=true;
            }
            if(Lost>=0) { Array.Clear(plans,0,Count); Dirty=true; }
        }

        // Publish the entire group only after its new checkpoint is durable.
        public bool Transition(Action<Alliance> persist)
        {
            if(persist==null || Array.IndexOf(online,false)>=0 || Array.IndexOf(plans,null)>=0) return false;
            bool restart=Lost>=0;
            var worlds=new Dynasty[Count];
            for(int i=0;i<Count;i++)
            {
                var p=plans[i];
                var w=games[i].World;
                if(restart)
                {
                    if(p.kind!=Intent.Restart) return false;
                    worlds[i]=games[i].RestartFromEntry(p.name,Failed>=0?(DifficultyLevel)plans[0].a:w.Zone.Difficulty,
                        Failed>=0?(AiPersonality)plans[0].b:w.Zone.EnemyPersonality);
                }
                else
                {
                    if(p.kind!=Intent.Depart || freight.Count>0) return false;
                    worlds[i]=games[i].PrepareTravel(p.trip,(DifficultyLevel)plans[0].a,(AiPersonality)plans[0].b);
                    if(worlds[i]==null) return false;
                }
            }
            var next=new Alliance(worlds){Tick=Tick,Revision=checked(Revision+1)};
            Array.Copy(sequences,next.sequences,Count);
            persist(next);
            Array.Copy(worlds,games,Count);
            Revision=next.Revision;
            freight.Clear();
            Array.Clear(plans,0,Count);
            Array.Clear(dx,0,Count); Array.Clear(dz,0,Count);
            Dirty=false;
            return true;
        }
    }
}
