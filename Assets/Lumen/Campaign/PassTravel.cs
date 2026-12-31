using System;
using Lumen.Simulation;

namespace Lumen.Campaign
{
    public sealed partial class Dynasty
    {
        public FrontRun Visit {get; private set;}
        public bool Visiting=>Visit!=null;
        public FrontRun ViewWorld=>Visit??World;
        public bool HasPass=>World.Zone.IndividualCapture && Region<2;
        public bool AtPass
        {
            get
            {
                if(!HasPass) return false;
                int cell=ViewWorld.Zone.Valley.PassCell;
                long dx=ViewWorld.X-ZoneSimulation.CellX(cell)*FrontRun.Spacing;
                long dz=ViewWorld.Z-ZoneSimulation.CellZ(cell)*FrontRun.Spacing;
                return dx*dx+dz*dz<=420*420;
            }
        }

        // Propose the switch on a copy. The caller publishes it only after the save succeeds.
        public Dynasty PrepareVisit()
        {
            if(!AtPass || Region!=1 || !World.Peaceful || World.Load>=0 || World.GatherLeft>0) return null;
            var state=Export();
            state.visiting=!Visiting;
            state.visitX=state.visitZ=0;
            if(state.visiting)
            {
                var old=state.road.settlements[0].lastSimSnapshot;
                var layout=new ValleyLayout(old.valleyKey,old.valleyAttempt);
                state.visitX=ZoneSimulation.CellX(layout.PassCell)*FrontRun.Spacing;
                state.visitZ=ZoneSimulation.CellZ(layout.PassCell)*FrontRun.Spacing;
            }
            return new Dynasty(catalog,baseRules,state);
        }

        void OpenVisit(int x,int z)
        {
            if(!HasPass || Region!=1 || !World.Peaceful || World.Load>=0 || World.GatherLeft>0 ||
                !World.Zone.Valley.Highland || !AtPass) throw new ArgumentException("Invalid return journey");
            Visit=Road.VisitValley(Rules(0),World.People,x,z);
        }
    }

    public sealed partial class DynastyRoad
    {
        internal FrontRun VisitValley(ZoneRules rules,PeopleState identity,int x,int z)
        {
            var snapshot=villages[0].LastSimSnapshot;
            if(snapshot.borderVersion!=2 || snapshot.highland) throw new ArgumentException("Invalid home valley");
            var run=new FrontRun(ZoneSimulation.RestoreFromSnapshot(rules,snapshot,legacyView:true),identity,x,z);
            RefreshVisit(run);
            return run;
        }

        internal void RefreshVisit(FrontRun run)
        {
            var home=villages[0];
            run.Zone.ApplyLegacyMaterialization(home.Stock,home.DepositRemaining,home.ActiveWorkers);
        }
    }
}

namespace Lumen.Simulation
{
    public sealed partial class FrontRun
    {
        // This detached view never advances the valley economy. DynastyRoad is authoritative.
        internal FrontRun(ZoneSimulation view,PeopleState identity,int x,int z)
        {
            Zone=view;
            if(!Walkable(x,z)) throw new ArgumentException("Invalid visit position");
            X=x;
            Z=z;
            people=identity.Copy();
            people.travellers=Array.Empty<Traveller>();
            people.region=0;
            people.companion=-1;
            people.stage=BondStage.None;
            carrier=new CivilianEntity(identity.leaderId,Player,Cell,Camp.Stock.Length);
            leader=new CombatUnit(identity.leaderId,Player,UnitKind.Melee,Cell,Zone.Rules.UnitFor(UnitKind.Melee).maxHp,0);
            Zone.PlaceObserver(Cell);
        }

        internal void WalkVisit(int x,int z)
        {
            if(Math.Abs((long)x)>100 || Math.Abs((long)z)>100) throw new ArgumentOutOfRangeException();
            int denom=Math.Max(100,(int)Math.Sqrt(x*x+z*z))*Zone.Rules.tickHz;
            int nx=X+x*510/denom,nz=Z+z*510/denom;
            if(Walkable(nx,Z)) X=nx;
            if(Walkable(X,nz)) Z=nz;
            Zone.PlaceObserver(Cell);
        }
    }

    public sealed partial class ZoneSimulation
    {
        void SettleTraveller(FactionId side,int spawn)
        {
            BuildingEntity home=null;
            foreach(var b in buildings)
                if(b.Owner==side && Beds(b)>Used(b.Id)) { home=b; break; }
            if(home==null)
            {
                int plot=-1;
                for(int i=0;i<MapCells;i++)
                    if(OwnerAt(i)==side && IsPlotFree(i) && (plot<0 || Manhattan(i,spawn)<Manhattan(plot,spawn))) plot=i;
                if(plot<0) throw new InvalidOperationException("No expedition housing");
                home=CreateBuilding(BuildingKind.Home,side,plot);
            }
            SpawnCivilian(side,spawn).HomeId=home.Id;
            SchedulePlace(home,Beds(home)-Used(home.Id));
        }
    }
}
