using System;
using System.Collections.Generic;

namespace Lumen.Simulation
{
    public sealed partial class ZoneSimulation
    {
        public int DayTicks=>4*PeriodTicks;
        public int ChildhoodTicks=>3*DayTicks;
        internal Func<int,bool> LeaderFamily;

        public int Children(FactionId owner)
        {
            int n=0;
            foreach(var c in civilians) if(c.Owner==owner && c.IsActive && c.Dependent) n++;
            return n;
        }

        public int AdultCapacity(FactionId owner)
        {
            if(Trails==null) return Rules.populationLimit;
            int n=0;
            foreach(var b in buildings) if(b.Owner==owner) n+=Beds(b);
            return n;
        }

        // Direct parents always precede their children. Include both branches and common ancestors.
        internal bool Related(int first,int second)
        {
            var a=CivilianById(first);
            var b=CivilianById(second);
            if(a==null || b==null) return false;
            if(first==second) return true;
            if(a.ParentA==0 && b.ParentA==0) return false;
            var left=new HashSet<int>();
            var right=new HashSet<int>();
            void Collect(CivilianEntity c,HashSet<int> set)
            {
                if(!set.Add(c.Id) || c.ParentA==0) return;
                Collect(CivilianById(c.ParentA),set);
                Collect(CivilianById(c.ParentB),set);
            }
            Collect(a,left);
            Collect(b,right);
            return left.Overlaps(right);
        }

        bool Single(CivilianEntity c)=>c.CanWork && c.PartnerId==0 &&
            (c.Owner!=FactionId.Player || LeaderFamily?.Invoke(c.Id)!=true);

        bool Passing(CivilianEntity a,CivilianEntity b)
        {
            // One roll on arrival from different directions, or when crossing on the same lane.
            if(a.Cell==b.Cell) return a.From!=b.From && Math.Max(a.TravelLeft,b.TravelLeft)==1;
            if(a.From!=b.Cell || b.From!=a.Cell || a.TravelLeft==0 || b.TravelLeft==0) return false;
            int remaining=a.TravelLeft+b.TravelLeft-TravelTicks(a.From,a.Cell,Rules.workerStepTicks);
            return remaining==1 || remaining==2;
        }

        void MeetOnRoad()
        {
            for(int i=0;i<civilians.Count;i++)
            {
                var a=civilians[i];
                if(!Single(a)) continue;
                for(int j=i+1;j<civilians.Count;j++)
                {
                    var b=civilians[j];
                    if(a.Owner!=b.Owner || !Passing(a,b) || !Single(b) || Related(a.Id,b.Id)) continue;
                    if(rng.NextInt(2)!=0) continue;
                    a.PartnerId=b.Id;
                    b.PartnerId=a.Id;
                    a.PairedAt=b.PairedAt=Tick;
                    Emit("VillageCouple",a.Owner,a.Id,b.Id.ToString());
                    break;
                }
            }
        }

        int Beds(BuildingEntity home)=>home.Kind==BuildingKind.Home && !home.UnderConstruction?Rules.perHome:0;

        int Used(int id)
        {
            int n=0;
            foreach(var c in civilians)
                if(c.IsActive && (c.Dependent?c.ReservedHomeId:c.HomeId)==id) n++;
            return n;
        }

        int ChildPlacesLeft(int id)
        {
            if(id==0) return 0;
            int free=0;
            foreach(var c in civilians)
                if(c.IsActive && c.HomeId==id) free+=c.Dependent?-1:1;
            return free;
        }

        void HouseFounders(FactionId owner,int leaderCell=-1)
        {
            bool mirror=owner==FactionId.Enemy;
            int Plot(int x,int z)=>mirror?Id(Width-1-x,MapHeight-1-z):Id(x,z);
            bool Available(int cell)=>cell!=leaderCell && IsPlotFree(cell) && sectors[SectorAt(cell)].Owner==owner &&
                !Trails.RoadThroughPlot(cell);
            for(int start=0;start<Rules.initialPeople;start+=Rules.perHome)
            {
                int cell=Valley.Key==0?Plot(start==0?1:5,3):foundingPlots[(mirror?4:1)+start/Rules.perHome];
                // Old villages can already have a building or a road on the new starting lot.
                if(!Available(cell))
                {
                    cell=-1;
                    for(int i=0;i<MapCells;i++)
                        if(Available(i)) { cell=i; break; }
                    if(cell<0) return;
                }
                BuildingEntity house=null;
                for(int i=start;i<Math.Min(start+Rules.perHome,Rules.initialPeople);i++)
                {
                    var c=CivilianById(3+i*2+(mirror?1:0));
                    if(c==null || c.Owner!=owner || !c.IsActive || c.HomeId!=0) continue;
                    if(house==null) house=CreateBuilding(BuildingKind.Home,owner,cell);
                    c.HomeId=house.Id;
                }
                if(house!=null && start+Rules.perHome>Rules.initialPeople)
                    SchedulePlace(house,start+Rules.perHome-Rules.initialPeople);
            }
        }

        void SchedulePlace(BuildingEntity home,int places)
        {
            // One existing or future adult per bed. Only newly created places accept arrivals.
            home.PlacesLeft=places;
            home.NextResidentTick=places>0?Tick+PeriodTicks+rng.NextInt(2*PeriodTicks+1):0;
        }

        void FillPlace(BuildingEntity home)
        {
            CivilianEntity first=null;
            int familyHome=0,eligible=0;
            foreach(var c in civilians)
            {
                if(c.Owner!=home.Owner || !c.CanWork || c.PartnerId<=c.Id) continue;
                var other=CivilianById(c.PartnerId);
                if(!other.CanWork) continue;
                int id=ChildPlacesLeft(c.HomeId)>0?c.HomeId:ChildPlacesLeft(other.HomeId)>0?other.HomeId:0;
                if(id==0 || rng.NextInt(++eligible)!=0) continue;
                first=c;
                familyHome=id;
            }
            if(first!=null)
            {
                var child=SpawnCivilian(home.Owner,DoorOf(BuildingById(familyHome).Cell));
                child.ParentA=first.Id;
                child.ParentB=first.PartnerId;
                child.BornAt=Tick;
                child.Dependent=true;
                child.HomeId=familyHome;
                child.ReservedHomeId=home.Id;
                Emit("VillageBirth",home.Owner,child.Id,home.Id.ToString());
            }
            else
            {
                var adult=SpawnCivilian(home.Owner,DoorOf(home.Cell));
                adult.HomeId=home.Id;
                Emit("VillageArrival",home.Owner,adult.Id,home.Id.ToString());
            }
            SchedulePlace(home,home.PlacesLeft-1);
        }

        void RehouseChildren(FactionId owner)
        {
            foreach(var child in civilians)
            {
                if(child.Owner!=owner || !child.IsActive || !child.Dependent || ChildPlacesLeft(child.HomeId)>=0) continue;
                // A worker can flee while away from home. Prefer the other parent's household.
                child.HomeId=0;
                foreach(int parent in new[]{child.ParentA,child.ParentB})
                {
                    int home=CivilianById(parent).HomeId;
                    if(ChildPlacesLeft(home)>0) { child.HomeId=home; break; }
                }
                if(child.HomeId==0)
                    foreach(var b in buildings)
                        if(b.Owner==owner && Beds(b)>0 && ChildPlacesLeft(b.Id)>0) { child.HomeId=b.Id; break; }
                if(child.HomeId==0) SendCivilianFleeing(child);
            }
        }

        void AdvanceFamilies()
        {
            foreach(var c in civilians)
            {
                if(!c.Dependent || !c.IsActive || Tick-c.BornAt<ChildhoodTicks) continue;
                c.HomeId=c.ReservedHomeId;
                c.ReservedHomeId=0;
                c.Dependent=false;
                Emit("VillageAdult",c.Owner,c.Id,c.HomeId.ToString());
            }
            MeetOnRoad();
            foreach(var b in buildings)
                if(b.NextResidentTick==Tick) FillPlace(b);
        }

        void RestoreHouseholds(int version,int leaderCell)
        {
            if(version<0 || version>1) throw new ArgumentException("Unknown household version");
            int previous=0;
            foreach(var c in civilians)
            {
                if(c.Id<=previous || c.Id>=nextEntityId || BuildingById(c.Id)!=null || FighterById(c.Id)!=null)
                    throw new ArgumentException("Invalid resident identity");
                previous=c.Id;
                if(version==0)
                {
                    if(c.HomeId!=0 || c.ParentA!=0 || c.PartnerId!=0) throw new ArgumentException("Unexpected legacy household");
                    foreach(var b in buildings)
                        if(b.Kind==BuildingKind.Home && c.IsActive && b.Owner==c.Owner &&
                           c.Id>b.Id && c.Id-b.Id<=Rules.perHome) c.HomeId=b.Id;
                }
                if(c.HomeId!=0 && c.IsActive && HomeOf(c)==null)
                    throw new ArgumentException("Invalid hut");
                if(c.ParentA!=0)
                {
                    var a=CivilianById(c.ParentA);
                    var b=CivilianById(c.ParentB);
                    if(a==null || b==null || a.Id>=b.Id || b.Id>=c.Id || a.Owner!=c.Owner || b.Owner!=c.Owner ||
                       a.PartnerId!=b.Id || a.PairedAt>c.BornAt || c.BornAt<=0 || c.BornAt>Tick ||
                       (c.IsActive && c.Dependent!=(Tick-c.BornAt<ChildhoodTicks)))
                        throw new ArgumentException("Invalid ancestry or age");
                }
                else if(c.ParentB!=0 || c.BornAt!=0 || c.Dependent) throw new ArgumentException("Missing parents");
                if(c.Dependent && c.IsActive)
                {
                    var future=BuildingById(c.ReservedHomeId);
                    if(future==null || future.Kind!=BuildingKind.Home || future.Owner!=c.Owner || c.HomeId==0 ||
                       c.Task!=CivilianJob.Idle || c.PreferredResource!=-1 || c.Item!=-1 || c.Timer!=0 ||
                       c.TargetBuildingId!=-1 || c.TargetDepositCell!=-1 || Array.Exists(c.Bag,n=>n!=0))
                        throw new ArgumentException("Invalid child or reserved place");
                }
                else if(c.ReservedHomeId!=0) throw new ArgumentException("Unexpected reservation");
            }
            foreach(var c in civilians)
            {
                if(c.PartnerId==0 && c.PairedAt==0) continue;
                var partner=CivilianById(c.PartnerId);
                if(partner==null || partner.Owner!=c.Owner || partner.PartnerId!=c.Id || partner.PairedAt!=c.PairedAt ||
                   c.PairedAt<1 || c.PairedAt>Tick || c.Dependent || (c.BornAt>0 && c.PairedAt-c.BornAt<ChildhoodTicks) ||
                   Related(c.Id,partner.Id)) throw new ArgumentException("Invalid pair");
            }
            if(version==0)
            {
                HouseFounders(FactionId.Player,leaderCell);
                HouseFounders(FactionId.Enemy,leaderCell);
            }
            foreach(var b in buildings)
            {
                int used=Used(b.Id);
                if(b.PlacesLeft<0 || b.PlacesLeft>Beds(b)-used || ChildPlacesLeft(b.Id)<0 ||
                   (b.PlacesLeft==0)!=(b.NextResidentTick==0) || (b.NextResidentTick!=0 && (b.NextResidentTick<=Tick ||
                   b.NextResidentTick-Tick>3*PeriodTicks || used>=Beds(b))))
                    throw new ArgumentException("Invalid or overfilled hut");
            }
        }
    }
}
