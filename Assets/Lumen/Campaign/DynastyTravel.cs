using System;
using System.Collections.Generic;
using Lumen.Simulation;
using Lumen.Progression;

namespace Lumen.Campaign
{
    public sealed partial class Dynasty
    {
        // Only the active zone rolls back. The road owns past expeditions, deliveries and global time.
        public Dynasty PrepareRetry(string culture,DifficultyLevel difficulty,AiPersonality personality)
        {
            if(!World.Ended || (uint)difficulty>3 || (uint)personality>3) return null;
            bool defeat=World.Zone.Outcome==ZoneOutcome.Defeat;
            if(defeat)
            {
                if(culture!=World.People.home) return null;
            }
            else if(Heir!=null || difficulty!=World.Zone.Difficulty || personality!=World.Zone.EnemyPersonality)
                return null;
            if(Region==2?culture!=RiverScenario.Egypt:!RiverScenario.Known(culture)) return null;
            return RestartFromEntry(culture,difficulty,personality);
        }

        internal Dynasty RestartFromEntry(string culture,DifficultyLevel difficulty,AiPersonality personality)
        {
            var state=Export();
            var s=state.entry;
            var layout=World.Zone.Valley;
            if(layout.Key!=0)
            {
                var fresh=new FrontRun(World.Zone.Rules,difficulty,personality,World.Zone.Seed,
                    layout.Key,checked(layout.Attempt+1),World.Zone.Borders,World.Zone.IndividualCapture).Snapshot();
                fresh.people=s.people;
                state.entry=s=fresh;
            }
            s.people.home=culture;
            s.people.attempt=checked(World.People.attempt+1);
            s.defeats=World.Defeats;
            s.lastDefeatTick=World.LastDefeatTick;
            s.lastDifficulty=(int)World.LastDifficulty;
            s.lastProfile=(int)World.LastProfile;
            s.zone.difficulty=(int)difficulty;
            s.ai.personality=s.zone.enemyPersonality=(int)personality;
            state.active=s;
            state.family=state.entryFamily.Copy();
            state.showFilm=false;
            return new Dynasty(catalog,baseRules,state);
        }

        public bool PartnerTravels=>Region==0 && World.Bond==BondStage.Married;
        public ExpeditionManifest Plan()
        {
            if(Region>=2) return null;
            return new ExpeditionManifest{sourceLegacyZoneId=Location.id,targetZoneId=catalog.Zones[Region+1].id,
                extraWorkers=PartnerTravels?1:0};
        }

        public TravelStatus CheckTravel(ExpeditionManifest trip)
        {
            var gate=Gate();
            if(gate!=TravelStatus.Ready) return gate;
            if(PartnerTravels && (trip==null || trip.extraWorkers<1 || World.Zone.CivilianById(World.Companion)?.IsActive!=true))
                return TravelStatus.Source;
            var check=Road.Check(World,trip);
            return check==ExpeditionResult.Ok?TravelStatus.Ready:check==ExpeditionResult.ExceedsCapacity?
                TravelStatus.Capacity:TravelStatus.Source;
        }

        // Prepare the next state off the live session. Commit it only after the save succeeds.
        public Dynasty PrepareTravel(ExpeditionManifest trip,DifficultyLevel difficulty,AiPersonality personality)
        {
            if(CheckTravel(trip)!=TravelStatus.Ready || Region==0 && HasPass && !AtPass) return null;
            var next=new Dynasty(catalog,baseRules,Export());
            next.Cross(trip,difficulty,personality);
            return next;
        }

        void Cross(ExpeditionManifest trip,DifficultyLevel difficulty,AiPersonality personality)
        {
            var old=World;
            var people=old.People;
            int destination=Region+1;
            var target=catalog.Zones[destination];
            bool highland=destination==1 && old.Zone.IndividualCapture;
            var config=Rules(destination,highland);
            int key=highland?1+(int)(((long)old.Zone.Valley.Key*48271+7919)%999999999):0;
            var arrival=new FrontRun(config,difficulty,personality,highland?(ulong)key:(ulong)target.defaultSeed,
                key,borders:highland,capture:highland);
            bool partner=PartnerTravels;
            var workers=new List<int>();
            if(partner) workers.Add(old.Companion);
            foreach(var c in old.Zone.Civilians)
            {
                if(workers.Count==trip.extraWorkers) break;
                if(c.Owner==Own && c.CanWork && !workers.Contains(c.Id)) workers.Add(c.Id);
            }
            if(destination==2)
            {
                Succeed(people,false);
                people.scenario=RiverScenario.Nile;
                people.home=people.rival=RiverScenario.Egypt;
                ShowFilm=true;
            }
            else
            {
                var done=new List<string>();
                foreach(var tech in config.techs) if(HasTech(tech.id)) done.Add(tech.id);
                arrival.Camp.Research.RestoreState(new FactionResearchDto{completedTechIds=done.ToArray()});
            }
            int first=arrival.Zone.Civilians.Count;
            Road.Depart(old,arrival,trip,workers);
            // Recover dropped cargo once as part of the peaceful handover.
            foreach(var b in family.parcels) Road.ReturnToSource(b.resource);
            family.parcels=Array.Empty<Parcel>();
            people.region=destination;
            people.attempt=1;
            people.store=-1;
            people.travellers=new Traveller[workers.Count];
            for(int i=0;i<workers.Count;i++)
            {
                var c=old.Person(workers[i]);
                people.travellers[i]=new Traveller{id=arrival.Zone.Civilians[first+i].Id,key=old.ResidentKey(c.Id),
                    age=c.Age,name=c.Name,culture=c.Culture,partnerName=old.PartnerName(c.Id)};
            }
            people.companion=partner?people.travellers[0].id:-1;
            if(!partner) people.stage=BondStage.None;
            var state=arrival.Snapshot();
            state.people=people;
            state.defeats=old.Defeats;
            state.lastDefeatTick=old.LastDefeatTick;
            state.lastDifficulty=(int)old.LastDifficulty;
            state.lastProfile=(int)old.LastProfile;
            World=new FrontRun(config,state);
            if(destination==2)
                Elder.homeCell=ZoneSimulation.NearestLane(ZoneSimulation.DoorOf(World.Zone.PrimaryStoreOf(Own).Cell)-1);
            for(int i=0;i<family.heirs.Length;i++) family.heirs[i].cell=HomeCell(i);
            Enter();
        }

        int HomeCell(int index)
        {
            var store=World.Zone.PrimaryStoreOf(Own);
            int door=store==null?World.Cell:ZoneSimulation.DoorOf(store.Cell);
            int x=ZoneSimulation.CellX(door),z=ZoneSimulation.CellZ(door);
            var taken=new HashSet<int>{door};
            if(Elder!=null) taken.Add(Elder.homeCell);
            foreach(var h in family.history)
                if(h.region==Region)
                    foreach(var sibling in h.children)
                        if(sibling.id!=h.after) taken.Add(sibling.cell);
            for(int i=0;i<index;i++) taken.Add(family.heirs[i].cell);
            for(int radius=1;radius<ZoneSimulation.Width;radius++)
                for(int dz=-radius;dz<=radius;dz++)
                    for(int dx=radius;dx>=-radius;dx--)
                    {
                        if(Math.Abs(dx)+Math.Abs(dz)!=radius || (uint)(x+dx)>=ZoneSimulation.Width || (uint)(z+dz)>=World.Zone.MapHeight) continue;
                        int cell=ZoneSimulation.Id(x+dx,z+dz);
                        if(World.Zone.Lane(cell)==cell && !taken.Contains(cell)) return cell;
                    }
            return door;
        }
    }
}
