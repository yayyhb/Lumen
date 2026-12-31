using System;
using System.Collections.Generic;
using Lumen.Simulation;
using Lumen.Progression;

namespace Lumen.Campaign
{
    [Serializable]
    public sealed class Successor
    {
        public int id,parent,otherParent,cell,born;
        public string name;
        public LeaderLook look;
        public Successor Copy()=>new Successor{id=id,parent=parent,otherParent=otherParent,cell=cell,born=born,name=name,look=look.Copy()};
    }

    [Serializable]
    public sealed class Succession
    {
        public int before,after,otherParent,clock,region;
        public string from,to,partner;
        public Successor[] children=Array.Empty<Successor>();
        public bool died,timeJump;
        public LeaderLook appearance;
        public int homeCell=-1;
    }

    [Serializable]
    public sealed class Parcel
    {
        public int owner,resource,x,z,foodCargo;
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
                clock=h.clock,region=h.region,from=h.from,to=h.to,partner=h.partner,died=h.died,timeJump=h.timeJump,
                children=Array.ConvertAll(h.children,c=>c.Copy()),appearance=h.appearance?.Copy(),homeCell=h.homeCell}),
            parcels=Array.ConvertAll(parcels,p=>new Parcel{owner=p.owner,resource=p.resource,foodCargo=p.foodCargo,x=p.x,z=p.z})
        };

        // The first PC-4 format recorded just one successor and omitted past spouses' names.
        public void UpgradeSingleChild(PeopleState current)
        {
            for(int i=0;i<history.Length;i++)
            {
                var h=history[i];
                var look=i+1<history.Length?history[i+1].appearance:current.look;
                h.children=new[]{new Successor{id=h.after,parent=h.before,otherParent=h.otherParent,
                    name=h.to,look=look.Copy(),born=h.clock,cell=ZoneSimulation.Id(4,2)}};
            }
        }

        public int LastChildId=>history.Length==0?1000000000:
            history[history.Length-1].children[history[history.Length-1].children.Length-1].id;

        static void ValidateChildren(Successor[] children,int leader,int partner,int earliest,int latest,ref int serial)
        {
            if(children==null) throw new ArgumentException("Missing children");
            var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach(var child in children)
            {
                if(child==null || child.parent!=leader || child.id!=++serial || child.otherParent!=partner ||
                   !RiverScenario.NameAllowed(child.name) || !names.Add(child.name) ||
                   child.born<earliest || child.born>latest || child.look==null ||
                   (uint)child.cell>=ZoneSimulation.Width*201 || ZoneSimulation.CellX(child.cell)%2==1 && ZoneSimulation.CellZ(child.cell)%2==1)
                    throw new ArgumentException("Invalid child");
                child.look.Validate();
                earliest=child.born;
            }
        }

        public void Validate(FrontRun run,int clock)
        {
            var p=run.People;
            if(heirs==null || history==null || parcels==null || p?.version!=2 ||
               p.leaderId!=run.LeaderId) throw new ArgumentException("Missing household");
            int expected=1000000000,serial=expected,previous=0,lastRegion=0;
            var fallen=new HashSet<int>();
            string name=null;
            bool travelled=false;
            foreach(var h in history)
            {
                if(h.before!=expected || h.otherParent<=0 || h.otherParent>=1000000000 ||
                   h.clock<previous || h.clock>clock || h.region<lastRegion || h.region>p.region ||
                   !RiverScenario.NameAllowed(h.from) || !RiverScenario.NameAllowed(h.to) ||
                   (name!=null && name!=h.from) || Array.IndexOf(p.relatives,h.otherParent)<0)
                    throw new ArgumentException("Invalid succession chain");
                ValidateChildren(h.children,h.before,h.otherParent,previous,h.clock,ref serial);
                if(!Array.Exists(h.children,c=>c.id==h.after && c.name==h.to) ||
                   (!string.IsNullOrEmpty(h.partner) && !RiverScenario.NameAllowed(h.partner)))
                    throw new ArgumentException("Missing successor in family tree");
                if(h.died) fallen.Add(h.before);
                if(!h.died)
                {
                    if(travelled || h.region!=1 || p.region!=2 || (uint)h.homeCell>=ZoneSimulation.CellCount ||
                       ZoneSimulation.Plot(h.homeCell) || h.appearance==null) throw new ArgumentException("Invalid travelling elder");
                    h.appearance.Validate();
                    travelled=true;
                }
                previous=h.clock;
                expected=h.after;
                lastRegion=h.region;
                name=h.to;
            }
            if(expected!=p.leaderId || (name!=null && name!=p.leaderName) || travelled!=(p.region==2))
                throw new ArgumentException("Unknown leader");
            if(heirs.Length>0 && p.stage!=BondStage.Married) throw new ArgumentException("Missing parents");
            ValidateChildren(heirs,p.leaderId,run.ResidentKey(p.companion),previous,clock,ref serial);
            foreach(var child in heirs)
                if((uint)child.cell>=run.Zone.MapCells || run.Zone.Lane(child.cell)!=child.cell) throw new ArgumentException("Invalid child location");
            int[] count=new int[run.Camp.Stock.Length];
            var owners=new HashSet<int>();
            foreach(var b in parcels)
            {
                if(!fallen.Contains(b.owner) || !owners.Add(b.owner) || !run.Zone.CanGather(b.resource) ||
                   (uint)b.foodCargo>2 || b.foodCargo!=0 && (b.resource!=2 || run.Zone.Trails==null) ||
                   b.x< -100 || b.x>7300 || b.z< -100 || b.z>(run.Zone.MapHeight-1)*FrontRun.Spacing+100)
                    throw new ArgumentException("Invalid parcel");
                count[b.resource]++;
            }
            for(int i=0;i<count.Length;i++)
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
        public bool showFilm,visiting;
        public int visitX,visitZ;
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
        public Succession Elder=>Array.Find(family.history,h=>!h.died);
        public IReadOnlyList<Parcel> Parcels=>family.parcels;
        public Successor Heir=>family.heirs.Length==0?null:family.heirs[0];
        public IReadOnlyList<Successor> Children=>family.heirs;
        public const int ChildhoodSeconds=180;
        public bool IsGrowing(Successor child)=>child!=null && Road.Clock-child.born<ChildhoodSeconds*baseRules.tickHz;
        public bool Growing=>IsGrowing(Heir);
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

        public bool WelcomeChild(int leaderId,string name,bool female)
        {
            if(World.Ended || leaderId!=World.LeaderId || World.Bond!=BondStage.Married ||
               !RiverScenario.NameAllowed(name) || World.Zone.CivilianById(World.Companion)?.IsActive!=true)
                return false;
            var p=World.People;
            if(name==p.leaderName || name==World.Person(p.companion).Name ||
               Array.Exists(family.heirs,c=>string.Equals(c.name,name,StringComparison.OrdinalIgnoreCase))) return false;
            int index=family.heirs.Length;
            var look=new LeaderLook{female=female,skin=p.look.skin,hair=p.look.hair,style=(p.look.style+2+index)%5,
                iris=(p.look.iris+3+index)%5,cloth=(p.look.cloth+1+index)%5};
            var child=new Successor{id=checked(family.LastChildId+index+1),parent=leaderId,
                otherParent=World.ResidentKey(p.companion),name=name,look=look,cell=HomeCell(index),born=Road.Clock};
            Array.Resize(ref family.heirs,index+1);
            family.heirs[index]=child;
            return true;
        }

        ZoneRules Rules(int index,bool highland=false)
        {
            var rules=CampaignSession.BuildRulesForZone(baseRules,catalog.Zones[index]);
            rules.Highland=highland && index==1;
            rules.RiverCrossing=baseRules.RiverCrossing && (index==0 || rules.Highland);
            return rules;
        }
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
            var config=Rules(Region,s.active.zone.highland);
            World=new FrontRun(config,s.active);
            var start=new FrontRun(config,s.entry);
            if(start.Zone.IndividualCapture!=World.Zone.IndividualCapture || start.Zone.Borders!=World.Zone.Borders || start.Zone.Valley.Key!=World.Zone.Valley.Key || start.Zone.Valley.Attempt!=World.Zone.Valley.Attempt)
                throw new ArgumentException("Valley checkpoint mismatch");
            s.family.Validate(World,Road.Clock);
            s.entryFamily.Validate(start,Road.Clock);
            family=s.family.Copy();
            entryFamily=s.entryFamily.Copy();
            entry=start.Snapshot();
            ShowFilm=s.showFilm;
            if(s.visiting) OpenVisit(s.visitX,s.visitZ);
        }

        public DynastyState Export()=>new DynastyState{active=World.Snapshot(),entry=new FrontRun(World.Zone.Rules,entry).Snapshot(),
            family=family.Copy(),entryFamily=entryFamily.Copy(),road=Road.Export(),
            zoneId=Location.id,epochId=Location.epochId,showFilm=ShowFilm,
            visiting=Visiting,visitX=Visit?.X??0,visitZ=Visit?.Z??0};

        public bool HasTech(string id)=>World.Camp.Research.IsCompleted(id) || Road.HasTech(id);
        public TravelStatus Gate()
        {
            if(Visiting || Region>=2) return TravelStatus.EndOfRoute;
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

        public bool Step(int x=0,int z=0,int helpSite=-1)
        {
            if(World.Ended) return false;
            if(Visiting)
            {
                Visit.WalkVisit(x,z);
                World.Step();
                Road.Tick(World.Zone);
                if(Road.Clock%catalog.Legacy.stepIntervalTicks==0) Road.RefreshVisit(Visit);
                return false;
            }
            World.Step(x,z,helpSite);
            Road.Tick(World.Zone);
            if(World.Health>0 || Heir==null || World.Zone.Outcome==ZoneOutcome.Defeat) return false;
            World.CancelGather();
            if(World.Load>=0)
            {
                Array.Resize(ref family.parcels,family.parcels.Length+1);
                family.parcels[family.parcels.Length-1]=new Parcel{owner=World.LeaderId,resource=World.Load,foodCargo=(int)World.FoodCargo,x=World.X,z=World.Z};
            }
            var s=World.Snapshot();
            s.load=-1;
            s.foodCargo=0;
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
                partner=World.Person(p.companion).Name,children=family.heirs,
                otherParent=h.otherParent,clock=Road.Clock,region=Region,died=death,timeJump=Growing,appearance=p.look.Copy()};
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
            s.foodCargo=b.foodCargo;
            World=new FrontRun(World.Zone.Rules,s);
            var left=new List<Parcel>(family.parcels);
            left.RemoveAt(index);
            family.parcels=left.ToArray();
            return true;
        }
    }
}
