using System;

namespace Lumen.Space
{
    [Serializable]
    public sealed class OrbitSite
    {
        public string id, name;
        public int x, z;
    }

    [Serializable]
    public sealed class OrbitRules
    {
        public string version;
        public int tickHz, walkingSpeed, flightSpeed, extractionTicks, journeyTicks, assemblyTicks;
        public int deposit, capacity, cargoLimit, kits, mineCost, stationCost, habitatCost;
        public OrbitSite[] sites;

        public void Validate()
        {
            if(string.IsNullOrEmpty(version) || sites?.Length!=3 || tickHz<1 || tickHz>60 ||
                walkingSpeed<1 || walkingSpeed>30 || flightSpeed<walkingSpeed || flightSpeed>100 ||
                extractionTicks<1 || journeyTicks<1 || assemblyTicks<1 || mineCost<1 || kits<mineCost ||
                habitatCost<1 || stationCost<1 || capacity<Math.Max(stationCost,habitatCost) ||
                cargoLimit<1 || cargoLimit>capacity || deposit<stationCost+2*habitatCost || deposit>100000)
                throw new ArgumentException("Invalid orbital economy.");
            for(int i=0;i<sites.Length;i++)
            {
                var s=sites[i];
                if(s==null || string.IsNullOrEmpty(s.id) || string.IsNullOrEmpty(s.name) ||
                    s.x< -3000 || s.x>3000 || s.z< -2200 || s.z>2500) throw new ArgumentException("Invalid site.");
                for(int j=0;j<i;j++)
                    if(s.id==sites[j].id || OrbitSimulation.Distance(s.x-sites[j].x,s.z-sites[j].z)<2000)
                        throw new ArgumentException("Duplicate or overlapping site.");
            }
        }
    }

    [Serializable]
    public sealed class Colony
    {
        public bool surveyed, mine, route, habitat;
        public int remaining, kits, stock, extraction, modules;
        // Each route has exactly one freighter. Negative time denotes a return leg.
        public int flight, cargo, delivered;
        internal Colony Copy() => (Colony)MemberwiseClone();
    }

    [Serializable]
    public sealed class OrbitState
    {
        public int tick, site, x, z, altitude, vx, vz, vy, course=-1;
        public bool flying, factory;
        public int assembly, modules, produced;
        public int[] stores=new int[2];
        public Colony[] colonies=new Colony[2];

        internal OrbitState Copy()
        {
            var c=(OrbitState)MemberwiseClone();
            c.stores=(int[])stores.Clone();
            c.colonies=Array.ConvertAll(colonies,p=>p.Copy());
            return c;
        }
    }

    public enum OrbitAction { Survey, BuildMine, EnableRoute, BuildFactory, BuildHabitat, Launch, Land, Approach, CancelCourse }

    public sealed class OrbitSimulation
    {
        public const int Hub=2, Radius=910, DockZ=-470, VeinX=350, VeinZ=180, HomeX=-350, HomeZ=180;
        public OrbitRules Rules { get; }
        readonly OrbitState state;
        internal OrbitState Live => state;
        public OrbitState Snapshot() => state.Copy();
        public bool Complete => state.colonies[0].habitat && state.colonies[1].habitat;
        public int Tick => state.tick;

        public OrbitSimulation(OrbitRules rules, OrbitState saved=null)
        {
            rules.Validate();
            Rules=rules;
            if(saved!=null)
            {
                ValidateState(saved);
                state=saved.Copy();
                return;
            }
            state=new OrbitState{x=rules.sites[0].x,z=rules.sites[0].z+DockZ+240};
            for(int i=0;i<2;i++) state.colonies[i]=new Colony {remaining=rules.deposit,kits=rules.kits};
        }

        public static int Distance(int x,int z) => (int)Math.Sqrt((long)x*x+(long)z*z);
        public int Range(int site,int dx=0,int dz=DockZ) =>
            Distance(state.x-Rules.sites[site].x-dx,state.z-Rules.sites[site].z-dz);

        public bool Can(OrbitAction action,int site)
        {
            if((uint)site>Hub) return false;
            var p=site==Hub?null:state.colonies[site];
            switch(action)
            {
                case OrbitAction.Survey: return p!=null && !p.surveyed && !state.flying &&
                    state.site==site && Range(site,VeinX,VeinZ)<=260;
                case OrbitAction.BuildMine: return p!=null && p.surveyed && !p.mine && p.kits>=Rules.mineCost;
                case OrbitAction.EnableRoute: return p!=null && p.mine && !p.route;
                case OrbitAction.BuildFactory: return site==Hub && !state.factory &&
                    state.stores[0]>=Rules.stationCost && state.stores[1]>=Rules.stationCost;
                case OrbitAction.BuildHabitat: return p!=null && !p.habitat && p.modules>=Rules.habitatCost;
                case OrbitAction.Launch: return !state.flying && state.site==site && Range(site)<=300;
                case OrbitAction.Land: return state.flying && Range(site)<=310 && state.altitude<=700;
                case OrbitAction.Approach: return state.flying || state.site==site;
                case OrbitAction.CancelCourse: return state.course>=0;
                default: return false;
            }
        }

        public bool Execute(OrbitAction action,int site)
        {
            if(!Can(action,site)) return false;
            var p=site==Hub?null:state.colonies[site];
            switch(action)
            {
                case OrbitAction.Survey: p.surveyed=true; break;
                case OrbitAction.BuildMine: p.kits-=Rules.mineCost; p.mine=true; break;
                case OrbitAction.EnableRoute: p.route=true; break;
                case OrbitAction.BuildFactory:
                    for(int i=0;i<2;i++) state.stores[i]-=Rules.stationCost;
                    state.factory=true;
                    break;
                case OrbitAction.BuildHabitat: p.modules-=Rules.habitatCost; p.habitat=true; break;
                case OrbitAction.Launch:
                case OrbitAction.Land:
                    state.flying=action==OrbitAction.Launch;
                    state.site=site;
                    state.altitude=state.flying?520:0;
                    state.x=Rules.sites[site].x;
                    state.z=Rules.sites[site].z+DockZ+(state.flying?0:240);
                    state.course=-1;
                    state.vx=state.vz=state.vy=0;
                    break;
                case OrbitAction.Approach: state.course=site; break;
                case OrbitAction.CancelCourse: state.course=-1; break;
            }
            return true;
        }

        // World-space thrust is quantized by the input adapter. One step always represents one logical tick.
        public void Step(int x=0,int z=0,int lift=0)
        {
            if(x< -100 || x>100 || z< -100 || z>100 || lift< -100 || lift>100)
                throw new ArgumentOutOfRangeException("thrust");
            state.tick++;
            Move(x,z,lift);
            for(int i=0;i<2;i++) AdvanceRoute(i);
            if(state.factory && state.stores[0]>0 && state.stores[1]>0 &&
                state.modules<Rules.capacity && ++state.assembly>=Rules.assemblyTicks)
            {
                state.stores[0]--;
                state.stores[1]--;
                state.modules++;
                state.produced++;
                state.assembly=0;
            }
        }

        static int Clamp(int n,int min,int max) => Math.Max(min,Math.Min(max,n));
        static int Ease(int v,int target) => v+Clamp(target-v,-8,8);

        public void Waypoint(int site,out int x,out int z)
        {
            bool survey=!state.flying && site<Hub && !state.colonies[site].surveyed;
            x=Rules.sites[site].x+(survey?VeinX:0);
            z=Rules.sites[site].z+(state.flying?DockZ:survey?VeinZ-170:DockZ+230);
        }

        void Move(int x,int z,int lift)
        {
            int speed=state.flying?Rules.flightSpeed:Rules.walkingSpeed;
            bool arrived=false;
            if(x!=0 || z!=0 || lift!=0) state.course=-1;
            if(state.course>=0)
            {
                Waypoint(state.course,out int tx,out int tz);
                int dx=tx-state.x,dz=tz-state.z;
                int divisor=Math.Max(speed,Distance(dx,dz));
                state.vx=dx*speed/divisor;
                state.vz=dz*speed/divisor;
                state.vy=state.flying?Clamp(520-state.altitude,-24,24):0;
                arrived=divisor==speed && state.altitude+state.vy==(state.flying?520:0);
            }
            else
            {
                int scale=Math.Max(100,Distance(x,z));
                state.vx=state.flying?Ease(state.vx,x*speed/scale):x*speed/scale;
                state.vz=state.flying?Ease(state.vz,z*speed/scale):z*speed/scale;
                state.vy=state.flying?Ease(state.vy,lift*24/100):0;
            }
            int nx=state.x+state.vx,nz=state.z+state.vz;
            if(state.flying)
            {
                state.x=Clamp(nx,-4200,4200);
                state.z=Clamp(nz,-3500,3700);
                state.altitude=Clamp(state.altitude+state.vy,430,1850);
            }
            else
            {
                var s=Rules.sites[state.site];
                int d=Math.Max(Radius,Distance(nx-s.x,nz-s.z));
                int px=(nx-s.x)*Radius/d,pz=(nz-s.z)*Radius/d;
                if(Distance(px,pz-DockZ)<155 || Distance(px-VeinX,pz-VeinZ)<120 ||
                    (state.site==Hub && state.factory && Distance(px-HomeX,pz-HomeZ)<150)) return;
                if(state.site<Hub && state.colonies[state.site].habitat)
                {
                    int dx=Math.Abs(px-HomeX),dz=pz-HomeZ;
                    if((dx>=129 && dx<=174 && Math.Abs(dz)<160) ||
                        (dx<170 && (Math.Abs(dz-150)<23 || (Math.Abs(dz+150)<23 && dx>58)))) return;
                }
                state.x=s.x+px;
                state.z=s.z+pz;
            }
            if(arrived)
            {
                state.course=-1;
                state.vx=state.vz=state.vy=0;
            }
        }

        void AdvanceRoute(int i)
        {
            var p=state.colonies[i];
            if(p.mine && p.remaining>0 && p.stock<Rules.capacity && ++p.extraction>=Rules.extractionTicks)
            {
                p.remaining--;
                p.stock++;
                p.extraction=0;
            }
            if(!p.route) return;
            if(p.flight>0)
            {
                if(--p.flight!=0) return;
                state.stores[i]+=p.cargo;
                p.delivered+=p.cargo;
                var other=state.colonies[1-i];
                int need=other.habitat?0:Math.Max(0,Rules.habitatCost-other.modules-(other.flight<0?other.cargo:0));
                int available=p.habitat || p.modules>=Rules.habitatCost ? Math.Max(0,state.modules-need):state.modules;
                p.cargo=Math.Min(Math.Min(available,Rules.cargoLimit),Rules.capacity-p.modules);
                state.modules-=p.cargo;
                p.flight=-Rules.journeyTicks;
            }
            else if(p.flight<0)
            {
                if(++p.flight!=0) return;
                p.modules+=p.cargo;
                p.cargo=0;
            }
            else
            {
                int n=Math.Min(Math.Min(p.stock,Rules.cargoLimit),Rules.capacity-state.stores[i]);
                if(n==0 && (state.modules==0 || p.modules>=Rules.capacity)) return;
                p.stock-=n;
                p.cargo=n;
                p.flight=Rules.journeyTicks;
            }
        }

        public void ValidateState(OrbitState s)
        {
            if(s==null || s.tick<0 || (uint)s.site>Hub || s.colonies?.Length!=2 || s.stores?.Length!=2 ||
                s.course< -1 || s.course>Hub || s.x< -4200 || s.x>4200 || s.z< -3500 || s.z>3700 ||
                s.vx< -100 || s.vx>100 || s.vz< -100 || s.vz>100 || s.vy< -24 || s.vy>24 ||
                s.modules<0 || s.modules>Rules.capacity || s.produced<0 || s.produced>Rules.deposit ||
                s.assembly<0 || s.assembly>=Rules.assemblyTicks ||
                (s.flying ? s.altitude<430 || s.altitude>1850 : s.altitude!=0 ||
                    (s.course>=0 && s.course!=s.site) ||
                    Distance(s.x-Rules.sites[s.site].x,s.z-Rules.sites[s.site].z)>Radius+1))
                throw new ArgumentException("Invalid flight state.");
            int total=s.modules;
            for(int i=0;i<2;i++)
            {
                var p=s.colonies[i];
                if(p==null || p.remaining<0 || p.remaining>Rules.deposit || p.stock<0 || p.stock>Rules.capacity ||
                    p.kits!=Rules.kits-(p.mine?Rules.mineCost:0) || p.modules<0 || p.modules>Rules.capacity ||
                    p.flight< -Rules.journeyTicks || p.flight>Rules.journeyTicks || p.cargo<0 || p.cargo>Rules.cargoLimit ||
                    p.extraction<0 || p.extraction>=Rules.extractionTicks || s.stores[i]<0 || s.stores[i]>Rules.capacity ||
                    (p.mine && !p.surveyed) || (p.route && !p.mine) || (p.flight!=0 && !p.route) ||
                    (p.flight==0 && p.cargo!=0) || (p.habitat && !s.factory) ||
                    p.delivered!=s.stores[i]+s.produced+(s.factory?Rules.stationCost:0) ||
                    p.remaining+p.stock+(p.flight>0?p.cargo:0)+p.delivered!=Rules.deposit)
                    throw new ArgumentException("Invalid cargo balance.");
                total+=p.modules+(p.habitat?Rules.habitatCost:0)+(p.flight<0?p.cargo:0);
            }
            if(total!=s.produced) throw new ArgumentException("Invalid module balance.");
        }
    }
}
