using System;

namespace Lumen.Simulation
{
    // One curated contact area. IDs denote archaeological assemblages, not political factions.
    public static class RiverScenario
    {
        public const string Id="mittelland-3800",Nile="nile-bronze",Egypt="egypt";
        public const string Pfyn="pfyn", Cortaillod="cortaillod";
        public static string Other(string id) => id==Pfyn?Cortaillod:Pfyn;
        public static bool Known(string id) => id==Pfyn || id==Cortaillod;
        public static bool Allows(string scenario,string home,string rival) =>
            scenario==Id && Known(home) && Known(rival);
        public static bool NameAllowed(string name)
        {
            if(string.IsNullOrWhiteSpace(name) || name.Length>22 || name!=name.Trim()) return false;
            bool letter=false;
            foreach(char c in name)
            {
                if(char.IsLetter(c)) letter=true;
                else if(!char.IsDigit(c) && c!=' ' && c!='-' && c!='\'' && c!='’') return false;
            }
            return letter;
        }
    }

    public enum BondStage { None, Introduced, Delivered, Built, Accepted, Married }
    public enum VillageAction { Meet, CollectTimber, HandOver, BuildBench, Propose, Confirm, Decline }

    [Serializable]
    public sealed class Traveller
    {
        public int id,key,age;
        public string partnerName;
        public string name,culture;
    }

    [Serializable]
    public sealed class PeopleState
    {
        public int version=1,match=1,attempt=1,leaderId=1000000000;
        public string profileId="local",profileName,leaderName,scenario=RiverScenario.Id,home,rival;
        public LeaderLook look;
        public int companion=-1,store=-1;
        public int region;
        public Traveller[] travellers=Array.Empty<Traveller>();
        public int[] relatives=Array.Empty<int>();
        public BondStage stage;
        public PeopleState Copy()
        {
            var copy=(PeopleState)MemberwiseClone();
            copy.look=look?.Copy();
            copy.travellers=Array.ConvertAll(travellers,t=>new Traveller{id=t.id,key=t.key,name=t.name,age=t.age,
                culture=t.culture,partnerName=t.partnerName});
            copy.relatives=(int[])relatives.Clone();
            return copy;
        }

        public void Validate()
        {
            bool nile=version==2 && region==2;
            bool allowed=nile?scenario==RiverScenario.Nile && home==RiverScenario.Egypt && rival==home:
                RiverScenario.Allows(scenario,home,rival);
            if((version!=1 && version!=2) || profileId!="local" || leaderId<1000000000 || attempt<1 || match<1 ||
               (version==1 && (leaderId!=1000000000 || region!=0)) || (uint)region>2 ||
               !RiverScenario.NameAllowed(profileName) || !RiverScenario.NameAllowed(leaderName) ||
               !allowed || look==null || (uint)stage>(uint)BondStage.Married ||
               (stage==BondStage.None?companion!=-1:companion<=0 || companion==leaderId) ||
               (store!=-1 && store<=0) || (stage>=BondStage.Built && store<=0 &&
                  !(version==2 && region==1 && stage==BondStage.Married)))
                throw new ArgumentException("Invalid profile, identity or scenario");
            look.Validate();
        }
    }

    public readonly struct Resident
    {
        public readonly int Id;
        public readonly string Name,Culture;
        public readonly int Age;
        public Resident(int id,string name,string culture,int age)
        {
            Id=id; Name=name; Culture=culture; Age=age;
        }
    }

    public sealed partial class FrontRun
    {
        PeopleState people;
        public PeopleState People => people?.Copy();
        public int Companion => people?.companion ?? -1;
        public BondStage Bond => people?.stage ?? BondStage.None;
        public int BenchStore => people?.store ?? -1;
        public int Sleeve => people?.look.cloth ?? 0;
        public int SkinTone => people?.look.skin ?? 0;
        public bool HasPeople => people!=null;
        static readonly string[] Names={"Mira","Taro","Enna","Nilo","Lina","Ivo","Sela","Arin","Maro","Yara","Keno","Runa"};

        public void CreatePeople(PeopleState initial)
        {
            if(people!=null || Zone.Tick!=0 || initial==null || initial.stage!=BondStage.None)
                throw new InvalidOperationException("Profile already active");
            RestorePeople(initial);
        }

        void RestorePeople(PeopleState data)
        {
            data.Validate();
            if(data.version==1) { data.travellers=Array.Empty<Traveller>(); data.relatives=Array.Empty<int>(); }
            if(data.travellers==null || data.relatives==null || data.travellers.Length>2 ||
               (data.region==2)!=(Zone.Rules.Metalwork!=null))
                throw new ArgumentException("Invalid regional identity");
            var keys=new System.Collections.Generic.HashSet<int>();
            var slots=new System.Collections.Generic.HashSet<int>();
            foreach(var t in data.travellers)
                if(t==null || Zone.CivilianById(t.id)?.Owner!=Player || t.age<18 || t.key<=0 ||
                   t.key>=data.region*1000000 || !keys.Add(t.key) || !slots.Add(t.id) ||
                   !RiverScenario.NameAllowed(t.name) || !RiverScenario.Known(t.culture) ||
                   (!string.IsNullOrEmpty(t.partnerName) && (!RiverScenario.NameAllowed(t.partnerName) || data.companion==t.id)))
                    throw new ArgumentException("Invalid traveller");
            var c=Zone.CivilianById(data.companion);
            if(data.companion!=-1 && (c==null || c.Owner!=Player || c.Dependent || c.PartnerId!=0 ||
               (!c.IsActive && !Ended && data.stage!=BondStage.Married)))
                throw new ArgumentException("Missing resident");
            if(data.store!=-1 && Zone.BuildingById(data.store)?.Kind!=BuildingKind.Store)
                throw new ArgumentException("Missing bench site");
            people=data.Copy();
            if(Zone.Trails!=null) Zone.LeaderFamily=id=>Companion==id || IsRelative(id);
            if(data.companion>0 && IsRelative(data.companion)) throw new ArgumentException("Related partner");
        }

        public int ResidentKey(int id)
        {
            foreach(var t in people.travellers) if(t.id==id) return t.key;
            return people.region*1000000+id;
        }

        public string PartnerName(int id)
        {
            if(people==null) return null;
            foreach(var t in people.travellers) if(t.id==id) return t.partnerName;
            var c=Zone.CivilianById(id);
            return c!=null && c.PartnerId!=0?Person(c.PartnerId).Name:null;
        }

        public bool IsRelative(int id)
        {
            if(people==null) return false;
            foreach(int relative in people.relatives)
                if(relative==ResidentKey(id) || (Zone.Trails!=null && Zone.Related(id,relative))) return true;
            return false;
        }

        // Stable spawn order includes former residents, so a departure never renames anybody.
        public Resident Person(int id)
        {
            if(people==null) return default;
            int index=0;
            foreach(var c in Zone.Civilians)
            {
                if(c.Owner!=Player) continue;
                if(c.Id==id)
                {
                    foreach(var t in people.travellers) if(t.id==id) return new Resident(id,t.name,t.culture,t.age);
                    string culture=people.region!=2 && index%3==2?RiverScenario.Other(people.home):people.home;
                    string name=Names[(index+people.region*3)%Names.Length];
                    if(index>=Names.Length) name+=" "+(index/Names.Length+1);
                    if(c.ParentA>0) culture=Person(c.ParentA).Culture;
                    return new Resident(id,name,culture,c.Dependent?0:c.ParentA>0?18:22+(index*7)%19);
                }
                index++;
            }
            return default;
        }

        public bool WithinReach(int id)
        {
            var c=Zone.CivilianById(id);
            return c!=null && c.Owner==Player && c.IsActive && Near(c.Cell,450) && Visible(c.Cell);
        }

        public ZoneResult Village(VillageAction action,int id)
        {
            if(people==null || Ended) return ZoneResult.ZoneEnded;
            if(action==VillageAction.CollectTimber || action==VillageAction.BuildBench)
            {
                var store=Zone.BuildingById(id);
                if(store==null || store.Kind!=BuildingKind.Store || store.Owner!=Player) return ZoneResult.WrongOwner;
                if(!Near(store.Cell,380) || !Visible(store.Cell)) return ZoneResult.BadSite;
                if(Load>=0 || GatherLeft>0) return ZoneResult.Occupied;
                if(action==VillageAction.CollectTimber)
                {
                    if(Bond!=BondStage.Introduced) return ZoneResult.Invalid;
                    if(Camp.Free(0)<1) return ZoneResult.Cost;
                    // Reuse a delivery slot so the same log can also be returned to storage.
                    Camp.Stock[0]--;
                    Camp.Incoming[0]++;
                    carrier.Item=0;
                    carrier.Bag[0]=1;
                    carrier.Task=CivilianJob.Deliver;
                }
                else
                {
                    if(Bond!=BondStage.Delivered) return ZoneResult.Invalid;
                    if(Camp.Free(1)<1) return ZoneResult.Cost;
                    Camp.Stock[1]--;
                    Camp.Spent[1]++;
                    people.store=id;
                    people.stage=BondStage.Built;
                }
                return ZoneResult.Ok;
            }
            if(!WithinReach(id) || Person(id).Age<18) return ZoneResult.BadSite;
            if(IsRelative(id) || !string.IsNullOrEmpty(PartnerName(id))) return ZoneResult.Invalid;
            if(action==VillageAction.Meet && Bond==BondStage.None)
            {
                people.companion=id;
                people.stage=BondStage.Introduced;
                return ZoneResult.Ok;
            }
            if(Companion!=id || Bond==BondStage.Married) return ZoneResult.Invalid;
            switch(action)
            {
                case VillageAction.HandOver when Bond==BondStage.Introduced:
                    if(Load!=0 || carrier.Bag[0]!=1 || Camp.Incoming[0]<1) return ZoneResult.Cost;
                    carrier.Item=-1;
                    carrier.Bag[0]=0;
                    carrier.Task=CivilianJob.Idle;
                    Camp.Incoming[0]--;
                    Camp.Spent[0]++;
                    people.stage=BondStage.Delivered;
                    break;
                case VillageAction.Propose when Bond==BondStage.Built:
                    // The resident expresses their decision before the player may consent.
                    people.stage=BondStage.Accepted;
                    break;
                case VillageAction.Confirm when Bond==BondStage.Accepted:
                    people.stage=BondStage.Married;
                    break;
                case VillageAction.Decline:
                    ClearBond();
                    break;
                default: return ZoneResult.Invalid;
            }
            return ZoneResult.Ok;
        }

        void ClearBond()
        {
            people.companion=-1;
            people.stage=BondStage.None;
        }
    }
}
