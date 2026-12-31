using System;
using Lumen.AI;

namespace Lumen.Simulation
{
    public sealed partial class ZoneSimulation
    {
        // Only a first-person session registers an additional viewpoint.
        int observerCell=-1;
        internal void PlaceObserver(int cell)
        {
            if(observerCell==cell) return;
            observerCell=cell;
            RecomputeVisibility();
        }

        public ResourceDeposit DepositAt(int cell) => deposits.TryGetValue(cell,out var d)?d:null;

        internal void ExchangeHit(CombatUnit attacker,CombatUnit defender)
            => ResolveAttack(attacker,defender,Rules.UnitFor(attacker.Kind));
    }

    [Serializable]
    public sealed class FrontState
    {
        public PeopleState people;
        public ZoneSimulationDto zone;
        public ZoneAiDto ai;
        public int x,z,source=-1,load=-1,gatherLeft,foodCargo;
        public int health,cooldown,defeats,lastDefeatTick,lastDifficulty,lastProfile;
    }

    public sealed partial class FrontRun
    {
        public const int Spacing=300;
        const FactionId Player=FactionId.Player;
        const int Founder=1000000000;
        readonly CivilianEntity carrier;
        int PersonalId=>carrier.Id;
        public int LeaderId=>PersonalId;
        readonly ZoneAiController ai;
        public ZoneSimulation Zone {get;}
        public FactionState Camp => Zone.Faction(Player);
        public int X {get; private set;}
        public int Z {get; private set;}
        public int Cell => CellAt(X,Z);
        public int Load => carrier.Task==CivilianJob.Deliver?carrier.Item:-1;
        public FoodKind FoodCargo=>carrier.FoodCargo;
        public int Gathering => carrier.TargetDepositCell;
        public int GatherLeft => carrier.Timer;
        public int GatherItem => Gathering<0?-1:carrier.Item;
        readonly CombatUnit leader;
        public int Health => leader.Hp;
        public int MaxHealth => leader.MaxHp;
        public int Cooldown => leader.AttackCooldown;
        public bool Ended => Health==0 || Zone.Outcome==ZoneOutcome.Defeat;
        public bool Peaceful => Zone.Outcome==ZoneOutcome.Victory;
        public int Defeats {get; private set;}
        public int LastDefeatTick {get; private set;}
        public DifficultyLevel LastDifficulty {get; private set;}
        public AiPersonality LastProfile {get; private set;}

        public FrontRun Next(DifficultyLevel level,AiPersonality profile,ulong seed=42,int valleyKey=0,int valleyAttempt=0,bool borders=false,bool capture=false)
        {
            if(!Ended && !Peaceful) throw new InvalidOperationException("Match still active");
            if(Health==0) { level=Zone.Difficulty; profile=Zone.EnemyPersonality; }
            var next=new FrontRun(Zone.Rules,level,profile,seed,valleyKey,valleyAttempt,borders,capture)
            {
                Defeats=Defeats,LastDefeatTick=LastDefeatTick,LastDifficulty=LastDifficulty,LastProfile=LastProfile
            };
            if(Health==0 && HasPeople)
            {
                next.people=People;
                next.people.attempt=checked(people.attempt+1);
                next.people.store=-1;
                next.ClearBond();
            }
            return next;
        }
        public static int CellAt(int x,int z) => ZoneSimulation.Id((x+150)/Spacing,(z+150)/Spacing);
        public bool Visible(int cell) => (uint)cell<Zone.MapCells &&
            Zone.VisibilityAt(Player,cell)==VisibilityState.Visible;

        public FrontRun(ZoneRules rules,DifficultyLevel difficulty,AiPersonality personality,ulong seed=42,int valleyKey=0,int valleyAttempt=0,bool borders=false,bool capture=false)
        {
            if((uint)difficulty>3 || (uint)personality>3) throw new ArgumentOutOfRangeException();
            Zone=new ZoneSimulation(rules,difficulty,personality,seed,valleyKey:valleyKey,valleyAttempt:valleyAttempt,borders:borders,capture:capture);
            Zone.EnableNileSources();
            carrier=new CivilianEntity(Founder,Player,0,Camp.Stock.Length);
            ai=new ZoneAiController(FactionId.Enemy,personality);
            X=(rules.RiverCrossing?4:3)*Spacing;
            Z=70;
            if(valleyKey!=0) { X=ZoneSimulation.CellX(Zone.StartCell)*Spacing; Z=ZoneSimulation.CellZ(Zone.StartCell)*Spacing; }
            leader=new CombatUnit(PersonalId,Player,UnitKind.Melee,Cell,rules.UnitFor(UnitKind.Melee).maxHp,0);
            Zone.PlaceObserver(Cell);
        }

        public FrontRun(ZoneRules rules,FrontState s)
        {
            if(s?.zone==null || s.ai==null || s.ai.faction!=(int)FactionId.Enemy ||
               s.ai.personality!=s.zone.enemyPersonality || (uint)s.zone.difficulty>3 ||
               (uint)s.ai.personality>3 || s.zone.tick<0 || (uint)s.zone.outcome>2 ||
               s.ai.lastPlanTick>s.zone.tick) throw new ArgumentException("Invalid front data");
            Zone=ZoneSimulation.RestoreFromSnapshot(rules,s.zone,leaderCell:CellAt(s.x,s.z));
            Zone.EnableNileSources(CellAt(s.x,s.z));
            carrier=new CivilianEntity(s.people?.version==2?s.people.leaderId:Founder,Player,0,Camp.Stock.Length);
            ai=ZoneAiController.RestoreFromState(s.ai);
            X=s.x;
            Z=s.z;
            var melee=rules.UnitFor(UnitKind.Melee);
            if((uint)s.health>melee.maxHp || (uint)s.cooldown>melee.attackIntervalTicks ||
               (s.health==0 && Zone.Outcome!=ZoneOutcome.Ongoing) || s.defeats<0 ||
               (uint)s.lastDifficulty>3 || (uint)s.lastProfile>3 || s.lastDefeatTick<0 ||
               (Zone.Outcome==ZoneOutcome.Defeat && (s.defeats==0 || s.lastDefeatTick!=Zone.Tick)))
                throw new ArgumentException("Invalid leader or match history");
            leader=new CombatUnit(PersonalId,Player,UnitKind.Melee,Cell,melee.maxHp,0)
                {Hp=s.health,AttackCooldown=s.cooldown};
            Defeats=s.defeats;
            LastDefeatTick=s.lastDefeatTick;
            LastDifficulty=(DifficultyLevel)s.lastDifficulty;
            LastProfile=(AiPersonality)s.lastProfile;
            if(!Walkable(X,Z) || s.source< -1 || (s.load!=-1 && !Zone.CanGather(s.load)) ||
               (s.source>=0 && s.load>=0) || (s.source<0 && s.gatherLeft!=0))
                throw new ArgumentException("Invalid player location or cargo");
            foreach(var d in Zone.Deposits)
                if(d.Remaining<0 || (d.ReservedByWorkerId==PersonalId && d.Cell!=s.source))
                    throw new ArgumentException("Invalid reservation");
            if(s.source>=0)
            {
                var d=Zone.DepositAt(s.source);
                if(d==null || d.ReservedByWorkerId!=PersonalId || d.Remaining<1 ||
                   s.gatherLeft<1 || s.gatherLeft>rules.gatherTicks || !InGatherRange(s.source))
                    throw new ArgumentException("Invalid source");
                carrier.TargetDepositCell=d.Cell;
                carrier.Item=d.ResourceIndex;
                carrier.Timer=s.gatherLeft;
                carrier.Task=CivilianJob.Gather;
            }
            if((uint)s.foodCargo>2 || s.foodCargo!=0 && (Zone.Trails==null || s.load!=2 || s.zone.foodVersion==0))
                throw new ArgumentException("Invalid leader food");
            carrier.FoodCargo=(FoodKind)s.foodCargo;
            if(s.load>=0)
            {
                carrier.Item=s.load;
                carrier.Bag[s.load]=1;
                carrier.Task=CivilianJob.Deliver;
            }
            foreach(var owner in new[]{Player,FactionId.Enemy})
            {
                var f=Zone.Faction(owner);
                for(int i=0;i<f.Stock.Length;i++)
                    if(f.Stock[i]<0 || f.Free(i)<0 || f.Reserved[i]<0 ||
                       f.Incoming[i]<(owner==Player && carrier.Item==i?1:0) ||
                       (long)f.Stock[i]+f.Incoming[i]>Zone.CapacityOf(owner))
                        throw new ArgumentException("Invalid stock");
            }
            Zone.PlaceObserver(Cell);
            if(s.people?.version>0) RestorePeople(s.people);
        }

        public FrontState Snapshot() => new FrontState
        {
            people=People,zone=Zone.ExportSnapshot(),ai=ai.ExportState(),x=X,z=Z,source=Gathering,
            gatherLeft=GatherLeft,load=Load,foodCargo=(int)FoodCargo,health=Health,cooldown=Cooldown,defeats=Defeats,
            lastDefeatTick=LastDefeatTick,lastDifficulty=(int)LastDifficulty,lastProfile=(int)LastProfile
        };

        bool InReach(CombatUnit unit,UnitKind weapon)
        {
            int range=Zone.Rules.UnitFor(weapon).range*Spacing;
            if(!Near(unit.Cell,range)) return false;
            int dx=ZoneSimulation.CellX(unit.Cell)*Spacing-X,dz=ZoneSimulation.CellZ(unit.Cell)*Spacing-Z;
            int steps=Math.Max(Math.Abs(dx),Math.Abs(dz))/25;
            for(int i=1;i<steps;i++)
                if(!Walkable(X+dx*i/steps,Z+dz*i/steps)) return false;
            return true;
        }

        public ZoneResult Strike(int id)
        {
            if(Ended || Peaceful) return ZoneResult.ZoneEnded;
            if(Zone.CivilianById(id)!=null) return ZoneResult.CivilianProtected;
            var u=Zone.FighterById(id);
            if(u==null || u.State!=UnitState.Active) return ZoneResult.Invalid;
            if(u.Owner==Player) return ZoneResult.WrongOwner;
            if(!Visible(u.Cell)) return ZoneResult.NotVisible;
            if(Cooldown>0 || Load>=0 || GatherLeft>0) return ZoneResult.Occupied;
            if(!InReach(u,leader.Kind)) return ZoneResult.BadSite;
            Zone.ExchangeHit(leader,u);
            return ZoneResult.Ok;
        }

        void DefendAgainstLeader()
        {
            foreach(var u in Zone.Fighters)
            {
                if(u.Owner==Player || u.State!=UnitState.Active || u.Order==UnitOrder.Retreat ||
                   u.AttackCooldown>0 || Zone.VisibilityAt(u.Owner,Cell)!=VisibilityState.Visible ||
                   !InReach(u,u.Kind)) continue;
                Zone.ExchangeHit(u,leader);
                if(Health==0) break;
            }
        }

        bool Near(int cell,int distance)
        {
            if((uint)cell>=Zone.MapCells) return false;
            int dx=X-ZoneSimulation.CellX(cell)*Spacing,dz=Z-ZoneSimulation.CellZ(cell)*Spacing;
            return dx*dx+dz*dz<=distance*distance;
        }

        bool Walkable(int x,int z)
        {
            if(x< -100 || x>7300 || z< -100 || z>(Zone.MapHeight-1)*Spacing+100) return false;
            int cell=CellAt(x,z);
            if(Zone.Rules.RiverCrossing && Zone.Valley.OnRiver(ZoneSimulation.CellZ(cell)))
                return Zone.Valley.Bridge(ZoneSimulation.CellX(cell)) && Math.Abs(x-ZoneSimulation.CellX(cell)*Spacing)<=110;
            if(!Zone.IsLandPlot(cell) || Zone.IsPlotFree(cell)) return true;
            return Math.Abs(x-ZoneSimulation.CellX(cell)*Spacing)>144 ||
                   Math.Abs(z-ZoneSimulation.CellZ(cell)*Spacing)>144;
        }

        public ZoneResult CheckSite(BuildingKind kind,int cell)
        {
            if(Ended) return ZoneResult.ZoneEnded;
            if(!Visible(cell)) return ZoneResult.NotVisible;
            if(!Near(cell,1050) || Near(cell,221)) return ZoneResult.BadSite;
            return Zone.ValidateSite(Player,kind,cell,Peaceful);
        }

        public ZoneResult Command(ZoneCommand cmd)
        {
            if(Ended) return ZoneResult.ZoneEnded;
            if(cmd==null || cmd.Actor!=Player) return ZoneResult.WrongOwner;
            switch(cmd.Kind)
            {
                case ZoneCommandKind.Build:
                    var result=CheckSite(cmd.BuildingKind,cmd.Cell);
                    if(result!=ZoneResult.Ok) return result;
                    break;
                case ZoneCommandKind.MoveUnits:
                case ZoneCommandKind.DefendPosition:
                    if(!Visible(cmd.Cell)) return ZoneResult.NotVisible;
                    break;
                case ZoneCommandKind.SetFormation:
                    if((uint)cmd.Formation>3) return ZoneResult.Invalid;
                    break;
                case ZoneCommandKind.TrainUnit:
                    if((uint)cmd.UnitKind>1) return ZoneResult.Invalid;
                    break;
                case ZoneCommandKind.StartResearch:
                    if(string.IsNullOrEmpty(cmd.TechId)) return ZoneResult.Invalid;
                    break;
            }
            if(Peaceful)
            {
                if(cmd.Kind==ZoneCommandKind.StartResearch) return Zone.RequestSettlementResearch(Player,cmd.TechId);
                return Zone.SettlementOrder(cmd);
            }
            return Zone.Execute(cmd);
        }

        bool InGatherRange(int cell)
        {
            if(Near(cell,380)) return true;
            // Keep the original plot usable, including for saved work in progress.
            // At a fishing station the adjoining bank is also within reach.
            if(Zone.Trails==null || Zone.DepositAt(cell)?.ResourceIndex!=2 ||
                Zone.FoodAt(cell)!=FoodKind.Fish) return false;
            return Near(cell+Zone.BankDirection(cell)*ZoneSimulation.Width,380);
        }

        public ZoneResult CheckCollect(int cell)
        {
            if(Ended) return ZoneResult.ZoneEnded;
            if(!InGatherRange(cell) || !Visible(cell)) return ZoneResult.BadSite;
            var d=Zone.DepositAt(cell);
            if(d==null || d.Remaining<1) return ZoneResult.Invalid;
            if(Zone.OwnerAt(d.Cell)!=Player) return ZoneResult.WrongTerritory;
            if(Camp.Stock[d.ResourceIndex]+Camp.Incoming[d.ResourceIndex]>=Zone.CapacityOf(Player))
                return ZoneResult.Limit;
            return d.ReservedByWorkerId!=-1 || carrier.Task!=CivilianJob.Idle?ZoneResult.Occupied:ZoneResult.Ok;
        }

        public ZoneResult Collect(int cell)
        {
            var check=CheckCollect(cell);
            if(check!=ZoneResult.Ok) return check;
            var d=Zone.DepositAt(cell);
            if(!ResourceTransfer.Reserve(Camp,carrier,d,Zone.CapacityOf(Player))) return ZoneResult.Occupied;
            carrier.Task=CivilianJob.Gather;
            carrier.Timer=Zone.Rules.gatherTicks;
            return ZoneResult.Ok;
        }

        public ZoneResult Deposit(int cell)
        {
            if(Ended) return ZoneResult.ZoneEnded;
            var b=Zone.BuildingAt(cell);
            if(b==null || b.Kind!=BuildingKind.Store || b.Owner!=Player || !Near(cell,380))
                return ZoneResult.BadSite;
            if(Load<0) return ZoneResult.Invalid;
            ResourceTransfer.Deliver(Camp,carrier);
            return ZoneResult.Ok;
        }

        public void CancelGather()
        {
            if(Gathering<0) return;
            var d=Zone.DepositAt(Gathering);
            d.ReservedByWorkerId=-1;
            Camp.Incoming[carrier.Item]--;
            carrier.TargetDepositCell=carrier.Item=-1;
            carrier.Timer=0;
            carrier.Task=CivilianJob.Idle;
        }

        public void Step(int x=0,int z=0,int helpSite=-1)
        {
            if(Ended) return;
            if(Math.Abs((long)x)>100 || Math.Abs((long)z)>100) throw new ArgumentOutOfRangeException();
            int denom=Math.Max(100,(int)Math.Sqrt(x*x+z*z))*Zone.Rules.tickHz;
            int nx=X+x*510/denom,nz=Z+z*510/denom;
            int beforeX=X,beforeZ=Z;
            if(Walkable(nx,Z)) X=nx;
            if(Walkable(X,nz)) Z=nz;
            Zone.Trails?.Walk(beforeX,beforeZ,X,Z);
            leader.Cell=Cell;
            if(Cooldown>0) leader.AttackCooldown--;
            Zone.PlaceObserver(Cell);
            if(Gathering>=0)
            {
                var d=Zone.DepositAt(Gathering);
                if(!InGatherRange(Gathering) || Zone.OwnerAt(d.Cell)!=Player) CancelGather();
                else if(--carrier.Timer==0)
                {
                    Zone.TakeResource(carrier,d,Zone.Tick+1);
                    carrier.Task=CivilianJob.Deliver;
                    Camp.Research.RecordPracticalDiscovery("gather");
                }
            }
            HelpingSite=helpSite==-2 && CanHelpPioneer?-2:helpSite>0 && CheckHelp(helpSite)==ZoneResult.Ok?helpSite:-1;
            if(Peaceful) Zone.AdvancePeacefulSettlement(HelpingSite);
            else
            {
                ai.Step(Zone);
                Zone.Advance(HelpingSite,this);
                if(Zone.Outcome==ZoneOutcome.Defeat)
                {
                    Defeats++;
                    LastDefeatTick=Zone.Tick;
                    LastDifficulty=Zone.Difficulty;
                    LastProfile=Zone.EnemyPersonality;
                }
                else if(!Peaceful) DefendAgainstLeader();
            }
            if(HelpingSite>0 && CheckHelp(HelpingSite)!=ZoneResult.Ok) HelpingSite=-1;
            if(!Ended && Companion>0 && Bond!=BondStage.Married && !Zone.CivilianById(Companion).IsActive)
                ClearBond();
        }
    }
}
