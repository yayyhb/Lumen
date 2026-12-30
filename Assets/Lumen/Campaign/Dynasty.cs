using System;
using System.Collections.Generic;
using Lumen.Simulation;
using Lumen.Progression;

namespace Lumen.Campaign
{
    [Serializable]
    public sealed class Successor
    {
        public int id,parent,otherParent,cell;
        public string name;
        public LeaderLook look;
        public Successor Copy()=>new Successor{id=id,parent=parent,otherParent=otherParent,cell=cell,name=name,look=look.Copy()};
    }

    [Serializable]
    public sealed class Succession
    {
        public int before,after,otherParent,clock,region;
        public string from,to;
        public bool died;
    }

    [Serializable]
    public sealed class Parcel
    {
        public int owner,resource,x,z;
    }

    [Serializable]
    public sealed class FamilyState
    {
        public Successor[] heirs=Array.Empty<Successor>();
        public Succession[] history=Array.Empty<Succession>();
        public Parcel[] parcels=Array.Empty<Parcel>();
        public FamilyState Copy()=>new FamilyState
        {
            heirs=Array.ConvertAll(heirs,h=>h.Copy()),
            history=Array.ConvertAll(history,h=>new Succession{before=h.before,after=h.after,otherParent=h.otherParent,
                clock=h.clock,region=h.region,from=h.from,to=h.to,died=h.died}),
            parcels=Array.ConvertAll(parcels,p=>new Parcel{owner=p.owner,resource=p.resource,x=p.x,z=p.z})
        };

        public void Validate(FrontRun run,int clock)
        {
            var p=run.People;
            if(heirs==null || heirs.Length>1 || history==null || parcels==null || p?.version!=2 ||
               p.leaderId!=run.LeaderId) throw new ArgumentException("Missing household");
            int expected=1000000000,previous=-1,lastRegion=0;
            string name=null;
            foreach(var h in history)
            {
                if(h.before!=expected || h.after!=expected+1 || h.otherParent<=0 || h.otherParent>=1000000000 ||
                   h.clock<previous || h.clock>clock || h.region<lastRegion || h.region>p.region ||
                   !RiverScenario.NameAllowed(h.from) || !RiverScenario.NameAllowed(h.to) ||
                   (name!=null && name!=h.from) || Array.IndexOf(p.relatives,h.otherParent)<0)
                    throw new ArgumentException("Invalid succession chain");
                previous=h.clock;
                expected=h.after;
                lastRegion=h.region;
                name=h.to;
            }
            if(expected!=p.leaderId || (name!=null && name!=p.leaderName)) throw new ArgumentException("Unknown leader");
            foreach(var child in heirs)
            {
                if(child.parent!=expected || child.id!=expected+1 || p.stage!=BondStage.Married ||
                   child.otherParent!=run.ResidentKey(p.companion) || !RiverScenario.NameAllowed(child.name) ||
                   child.look==null || (uint)child.cell>=ZoneSimulation.CellCount || ZoneSimulation.Plot(child.cell))
                    throw new ArgumentException("Invalid heir");
                child.look.Validate();
            }
            int[] count=new int[3];
            var owners=new HashSet<int>();
            foreach(var b in parcels)
            {
                if(b.owner<1000000000 || b.owner>=expected || !owners.Add(b.owner) || (uint)b.resource>=3 ||
                   b.x< -100 || b.x>7300 || b.z< -100 || b.z>4300) throw new ArgumentException("Invalid parcel");
                count[b.resource]++;
            }
            for(int i=0;i<3;i++)
                if(count[i]+(run.Load==i?1:0)>run.Camp.Incoming[i]) throw new ArgumentException("Unreserved cargo");
        }
    }

    [Serializable]
    public sealed class DynastyState
    {
        public FrontState active,entry;
        public FamilyState family,entryFamily;
        public RouteState road;
        public string zoneId,epochId;
        public bool showFilm;
    }

    public enum TravelStatus { Ready, NeedVictory, NeedResearch, NeedHeir, FinishDelivery, FinishWork, Capacity, Source, EndOfRoute }

    public sealed partial class Dynasty
    {
        const FactionId Own=FactionId.Player;
        readonly CampaignCatalog catalog;
        readonly ZoneRules baseRules;
        FrontState entry;
        FamilyState family,entryFamily;
        public FrontRun World {get; private set;}
        public DynastyRoad Road {get; private set;}
        public int Region=>Road.Count;
        public ZoneDefinition Location=>catalog.Zones[Region];
        public int Generation=>family.history.Length+1;
        public IReadOnlyList<Succession> History=>family.history;
        public IReadOnlyList<Parcel> Parcels=>family.parcels;
        public Successor Heir=>family.heirs.Length==1?family.heirs[0]:null;
        public bool ShowFilm {get; private set;}
        public bool CanReplay=>Region==2;
        public TransitionFilmPlaceholder Film
        {
            get
            {
                catalog.TryGetFilm(catalog.Epochs[0].transitionFilmId,out var film);
                return film;
            }
        }
        public void DismissFilm()=>ShowFilm=false;

        ZoneRules Rules(int index)=>CampaignSession.BuildRulesForZone(baseRules,catalog.Zones[index]);
        public Dynasty(CampaignCatalog catalog,ZoneRules rules,FrontRun founder)
        {
            this.catalog=catalog;
            baseRules=rules;
            if(founder.Zone.Tick!=0 || !founder.HasPeople || founder.People.version!=1) throw new ArgumentException("Invalid founder");
            Road=new DynastyRoad(catalog,rules);
            var first=founder.Snapshot();
            first.people.version=2;
            World=new FrontRun(Rules(0),first);
            family=new FamilyState();
            Enter();
        }

        void Enter()
        {
            entry=World.Snapshot();
            entryFamily=family.Copy();
        }

        public Dynasty(CampaignCatalog catalog,ZoneRules rules,DynastyState s)
        {
            this.catalog=catalog;
            baseRules=rules;
            if(s?.road==null || s.family==null || s.entryFamily==null) throw new ArgumentException("Missing campaign");
            Road=new DynastyRoad(catalog,rules,s.road);
            if(s.zoneId!=Location.id || s.epochId!=Location.epochId || s.entry?.zone?.tick!=0 ||
               s.entry.zone.outcome!=0 || s.entry.health<=0 || s.active?.people?.region!=Region ||
               s.entry.people?.region!=Region || s.active.people.profileName!=s.entry.people.profileName ||
               s.active.people.match!=s.entry.people.match || s.active.people.attempt<s.entry.people.attempt ||
               (s.showFilm && Region!=2)) throw new ArgumentException("Invalid checkpoint");
            var config=Rules(Region);
            World=new FrontRun(config,s.active);
            var start=new FrontRun(config,s.entry);
            s.family.Validate(World,Road.Clock);
            s.entryFamily.Validate(start,Road.Clock);
            family=s.family.Copy();
            entryFamily=s.entryFamily.Copy();
            entry=start.Snapshot();
            ShowFilm=s.showFilm;
        }

        public DynastyState Export()=>new DynastyState{active=World.Snapshot(),entry=new FrontRun(World.Zone.Rules,entry).Snapshot(),
            family=family.Copy(),entryFamily=entryFamily.Copy(),road=Road.Export(),
            zoneId=Location.id,epochId=Location.epochId,showFilm=ShowFilm};

        public bool HasTech(string id)=>World.Camp.Research.IsCompleted(id) || Road.HasTech(id);
        public TravelStatus Gate()
        {
            if(Region>=2) return TravelStatus.EndOfRoute;
            if(!World.Peaceful) return TravelStatus.NeedVictory;
            if(Region==1)
            {
                foreach(string id in catalog.Epochs[0].requiredZoneIds)
                    if(id!=Location.id && !Road.Won(id)) return TravelStatus.NeedVictory;
                foreach(string id in catalog.Epochs[0].requiredKeyTechIds)
                    if(!HasTech(id)) return TravelStatus.NeedResearch;
                if(Heir==null) return TravelStatus.NeedHeir;
            }
            if(World.Load>=0 || World.GatherLeft>0) return TravelStatus.FinishDelivery;
            if(!string.IsNullOrEmpty(World.Camp.Research.ActiveTechId) || World.Zone.TrainingFighterCount(Own)>0)
                return TravelStatus.FinishWork;
            return TravelStatus.Ready;
        }

        public bool Step(int x=0,int z=0)
        {
            if(World.Ended) return false;
            World.Step(x,z);
            Road.Tick(World.Zone);
            if(World.Health>0 || Heir==null || World.Zone.Outcome==ZoneOutcome.Defeat) return false;
            World.CancelGather();
            if(World.Load>=0)
            {
                Array.Resize(ref family.parcels,family.parcels.Length+1);
                family.parcels[family.parcels.Length-1]=new Parcel{owner=World.LeaderId,resource=World.Load,x=World.X,z=World.Z};
            }
            var s=World.Snapshot();
            s.load=-1;
            s.health=World.MaxHealth;
            s.cooldown=0;
            s.x=ZoneSimulation.CellX(Heir.cell)*FrontRun.Spacing;
            s.z=ZoneSimulation.CellZ(Heir.cell)*FrontRun.Spacing;
            Succeed(s.people,true);
            World=new FrontRun(World.Zone.Rules,s);
            return true;
        }

        void Succeed(PeopleState p,bool death)
        {
            var h=Heir;
            if(h==null || h.parent!=p.leaderId) throw new InvalidOperationException("No eligible heir");
            var record=new Succession{before=p.leaderId,after=h.id,from=p.leaderName,to=h.name,
                otherParent=h.otherParent,clock=Road.Clock,region=Region,died=death};
            Array.Resize(ref family.history,family.history.Length+1);
            family.history[family.history.Length-1]=record;
            Array.Resize(ref p.relatives,p.relatives.Length+1);
            p.relatives[p.relatives.Length-1]=h.otherParent;
            p.leaderId=h.id;
            p.leaderName=h.name;
            p.look=h.look.Copy();
            p.stage=BondStage.None;
            p.store=-1;
            p.companion=-1;
            family.heirs=Array.Empty<Successor>();
        }

        public bool RecoverParcel(int owner)
        {
            if(World.Ended || World.Load>=0 || World.GatherLeft>0) return false;
            int index=Array.FindIndex(family.parcels,b=>b.owner==owner);
            if(index<0) return false;
            var b=family.parcels[index];
            int x=World.X-b.x,z=World.Z-b.z;
            if(x*x+z*z>260*260) return false;
            var s=World.Snapshot();
            s.load=b.resource;
            World=new FrontRun(World.Zone.Rules,s);
            var left=new List<Parcel>(family.parcels);
            left.RemoveAt(index);
            family.parcels=left.ToArray();
            return true;
        }
    }
}
