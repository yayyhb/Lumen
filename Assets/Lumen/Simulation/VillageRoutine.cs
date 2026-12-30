namespace Lumen.Simulation
{
    public enum VillagePeriod { Morning, Midday, Afternoon, Evening }
    public enum VillageActivity { Ready, Working, Walking, Meeting, Talking, Resting, ReturningHome, AtHome, AtStore }

    public sealed partial class ZoneSimulation
    {
        public const int PeriodSeconds=15;
        int PeriodTicks=>PeriodSeconds*Rules.tickHz;
        public VillagePeriod Period=>(VillagePeriod)((Tick/PeriodTicks)%4);
        public int VillageDay=>Tick/(PeriodTicks*4)+1;

        // A PC-6 hut and its two residents were created together, in contiguous entity order.
        // Founders have a place at the store. A captured house never counts as home for a refugee.
        public BuildingEntity HomeOf(CivilianEntity person)
        {
            foreach(var b in buildings)
                if(b.Kind==BuildingKind.Home && b.Owner==person.Owner && person.Id>b.Id &&
                   person.Id-b.Id<=Rules.perHome) return b;
            return null;
        }

        int VillageStop(CivilianEntity person)
        {
            var store=PrimaryStoreOf(person.Owner);
            if(store==null) return person.Cell;
            if(Period==VillagePeriod.Evening)
            {
                var home=HomeOf(person);
                if(home!=null) return DoorOf(home.Cell);
            }
            int door=DoorOf(store.Cell);
            if(Period==VillagePeriod.Morning || Period==VillagePeriod.Evening) return door;
            // Keep the doorway clear and choose the same relative side at both starting villages.
            int dir=CellX(door)<Width/2?-1:1;
            int dest=door+(Period==VillagePeriod.Midday?dir:-dir);
            return RiverMap.Path(dest) && CellZ(dest)==CellZ(door) && sectors[SectorAt(dest)].Owner==person.Owner?
                dest:door;
        }

        void VisitVillage(CivilianEntity person,bool ready)
        {
            person.Target=VillageStop(person);
            if(ready && person.Cell!=person.Target) WalkWorker(person,true);
        }

        public CivilianEntity ConversationPartner(CivilianEntity person)
        {
            if(Trails==null || Period!=VillagePeriod.Midday || person.Task!=CivilianJob.Idle ||
                person.TravelLeft>0 || person.Cell!=VillageStop(person)) return null;
            foreach(var other in civilians)
                if(other.Id!=person.Id && other.Owner==person.Owner && other.Cell==person.Cell &&
                   other.Task==CivilianJob.Idle && other.TravelLeft==0) return other;
            return null;
        }

        public VillageActivity ActivityOf(CivilianEntity person)
        {
            if(person.Task!=CivilianJob.Idle) return VillageActivity.Working;
            if(Trails==null || Tick==0) return VillageActivity.Ready;
            if(person.Cell!=VillageStop(person) || person.TravelLeft>0)
                return Period==VillagePeriod.Evening && HomeOf(person)!=null?
                    VillageActivity.ReturningHome:VillageActivity.Walking;
            switch(Period)
            {
                case VillagePeriod.Midday:
                    return ConversationPartner(person)==null?VillageActivity.Meeting:VillageActivity.Talking;
                case VillagePeriod.Afternoon: return VillageActivity.Resting;
                case VillagePeriod.Evening: return HomeOf(person)==null?VillageActivity.AtStore:VillageActivity.AtHome;
                default: return VillageActivity.AtStore;
            }
        }
    }
}
