using System;
using UnityEngine;
using Lumen.Simulation;
using Lumen.Campaign;
using Lumen.Networking;

namespace Lumen
{
    public sealed partial class ValleyFront
    {
        ExpeditionManifest trip;
        string retryCulture;
        readonly string[] childNames={"Eno","Sina","Olin","Mara","Lio","Alva","Nara","Riko","Linea","Elio","Juna","Vito"};
        int childName;
        string childDraft;
        bool daughter;
        DifficultyLevel nextLevel;
        AiPersonality nextProfile;
        public static CampaignCatalog ReadCatalog()=>new CampaignCatalog(
            JsonUtility.FromJson<CampaignCatalogDto>(Resources.Load<TextAsset>("CampaignM4").text));
        string Place(ZoneDefinition zone)=>English?zone.nameEn:zone.nameDe;
        void ResetCampaignPanel()
        {
            nextLevel=Zone.Difficulty;
            nextProfile=Zone.EnemyPersonality;
            retryCulture=World.People.home;
            childName=0;
            childDraft=null;
            daughter=false;
            trip=null;
            LoadText();
            if(rules.Metalwork!=null)
            {
                de.techNames=rules.Metalwork.namesDe;
                en.techNames=rules.Metalwork.namesEn;
                Array.Resize(ref de.resources,6);
                Array.Resize(ref en.resources,6);
                de.resources[4]="Kupfer"; de.resources[5]="Zinn";
                en.resources[4]="Copper"; en.resources[5]="Tin";
            }
        }

        bool Commit(Dynasty next)
        {
            try { dynastySave.Write(next,32,9,English); writeError=false; }
            catch(Exception e) { writeError=true; Debug.LogWarning("PC-4 transfer: "+e.Message); return false; }
            Campaign=next;
            Present(next.ViewWorld,32,9,true);
            return true;
        }

        bool PickUpParcel()
        {
            if(allianceMode)
            {
                if(World.Load>=0 || World.GatherLeft>0) return false;
                foreach(var p in Campaign.Parcels)
                    if(new Vector2(World.X-p.x,World.Z-p.z).sqrMagnitude<=260*260)
                        return Report(Issue(Intent.Parcel,p.owner));
                return false;
            }
            foreach(var b in Campaign.Parcels)
                if(Campaign.RecoverParcel(b.owner))
                {
                    Present(Campaign.World,heading,pitch,true);
                    if(World.Peaceful) Open(Page.Field);
                    SaveGame();
                    return true;
                }
            return false;
        }

        void ReplayChronicle()
        {
            if(Campaign?.CanReplay==true && !World.Ended) Open(Page.Film);
        }

        void EndFilm()
        {
            if(Campaign.ShowFilm)
            {
                if(allianceMode) Issue(Intent.Film);
                else { Campaign.DismissFilm(); SaveGame(); }
            }
            Open(Page.Field);
        }

        void BeginTravel()
        {
            trip=Campaign.Plan();
            Open(Page.Travel);
        }

        void TryDeparture()
        {
            if(allianceMode)
            {
                if(Report(Submit(new AllianceOrder{kind=Intent.Depart,trip=trip,a=(int)nextLevel,b=(int)nextProfile})))
                    Open(Page.Team);
                return;
            }
            var next=Campaign.PrepareTravel(trip,nextLevel,nextProfile);
            if(next!=null) Commit(next);
        }

        string Reason(TravelStatus status)
        {
            switch(status)
            {
                case TravelStatus.NeedVictory: return T("Gewinne alle Pflichtzonen.","Win all required zones.");
                case TravelStatus.NeedResearch: return T("Erforsche Feuer und Steinwerkzeuge.","Research fire and stone tools.");
                case TravelStatus.NeedHeir: return T("Für die nächste Epoche fehlt ein Erbe.","An heir is required for the next epoch.");
                case TravelStatus.FinishDelivery: return T("Ladung abliefern oder Sammeln beenden.","Deliver your cargo or finish gathering.");
                case TravelStatus.FinishWork: return T("Forschung oder Ausbildung läuft noch.","Research or training is still underway.");
                case TravelStatus.Capacity: return T("Transport oder Ziellager zu klein.","Transport or storage capacity exceeded.");
                case TravelStatus.Source: return T("Bestand oder Truppen fehlen. Ein Bewohner muss bleiben.",
                    "Insufficient supplies or troops. Leave at least one resident.");
                case TravelStatus.EndOfRoute: return T("Letzte Zone im Versuch","Last zone in the prototype");
                default:return T("Bereit zum Aufbruch","Ready to depart");
            }
        }

        void CampaignHint()
        {
            var p=Campaign;
            string title=Place(p.Location)+"    /    "+T("Generation ","Generation ")+p.Generation;
            Box(W-542,118,518,62,Ink);
            Text(W-526,121,488,26,title,16,Amber,true);
            string who=p.Heir==null?T("Noch kein Erbe","No heir yet"):T("Erbe   ","Heir   ")+p.Heir.name;
            Text(W-526,148,488,26,"J   "+T("Familie und Reise","Family and journey")+"     /     "+who,16,Paper,true);
            if(rules.Metalwork!=null)
            {
                Box(W-542,190,518,40,Ink);
                Text(W-526,194,488,32,L.resources[4]+"   "+World.Camp.Free(4)+
                    "       "+L.resources[5]+"   "+World.Camp.Free(5)+T("        C   Chronik","        C   Chronicle"),17,Mint,true);
            }
        }

        void CampaignPanel()
        {
            float x=W*.5f-407,y=H*.5f-322;
            Box(x,y,814,644,Ink,14);
            Text(x+23,y+12,610,44,Place(Campaign.Location)+"     /     "+T("Generation ","Generation ")+Campaign.Generation,22,Paper,true);
            if(Button(x+674,y+14,117,L.languageButton)) English=!English;
            if(page==Page.Film)
            {
                var film=Campaign.Film;
                var crossing=Campaign.Elder;
                Text(x+26,y+68,762,42,English?film.titleEn:film.titleDe,24,Amber,true);
                Box(x+23,y+120,768,102,Field);
                Text(x+42,y+126,727,32,T("Deine Familie","Your family")+
                    (crossing.timeJump?T("    /    Zeitsprung","    /    Time jump"):""),17,Mint,true);
                Paragraph(x+42,y+156,727,59,crossing.to+T(" übernahm die Führung von "," took over from ")+crossing.from+
                    T(". Die Familie reiste gemeinsam ins Niltal.",". The family travelled to the Nile Valley together."),Paper);
                Paragraph(x+28,y+228,754,138,English?film.historicalFactsEn:film.historicalFactsDe,Paper);
                Paragraph(x+28,y+363,754,80,English?film.editorialNoteEn:film.editorialNoteDe,Amber);
                Box(x+23,y+452,768,99,Field);
                Paragraph(x+42,y+457,727,88,English?film.expandersFictionEn:film.expandersFictionDe,Mint);
                if(Button(x+23,y+575,768,Campaign.ShowFilm?T("Weiter    /    Enter","Continue    /    Enter"):
                    T("Chronik schließen    /    Esc","Close chronicle    /    Esc"),true)) EndFilm();
                return;
            }
            if(page==Page.Tree) FamilyTree(x,y);
            else if(page==Page.Family) FamilyPanel(x,y);
            else if(page==Page.Travel) TravelPanel(x,y);
            else LegacyPanel(x,y);
            if(Button(x+23,y+575,374,T("Zurück ins Spiel","Back to game"))) Open(Page.Field);
            if(Button(x+410,y+575,381,page==Page.Family?T("Vermächtnis und Chronik","Legacy and chronicle"):T("Familie","Family")))
                Open(page==Page.Family?Page.Legacy:Page.Family);
        }

        void Paragraph(float x,float y,float width,float height,string value,Color color)
        {
            textStyle.wordWrap=true;
            Text(x,y,width,height,value,18,color,true,false);
            textStyle.wordWrap=false;
        }

        void LegacyPanel(float x,float y)
        {
            Text(x+23,y+76,766,38,T("Altsiedlungen     /     Lieferungen unterwegs   ","Legacy settlements     /     In transit   ")+Campaign.Road.Pending,20,Mint,true);
            for(int i=0;i<Campaign.Region;i++)
            {
                float row=y+127+i*101;
                var road=Campaign.Road;
                Text(x+23,row,520,36,Place(catalog.Zones[i])+"    /    "+road.Workers(i)+T(" Bewohner    ·    Reserve "," residents    ·    Reserve ")+road.Reserve(i),17,Paper,true);
                string goods="";
                for(int r=0;r<4;r++) goods+=L.resources[r]+" "+road.Stock(i,r)+"     ";
                Text(x+23,row+36,560,35,goods,15,Mint,true);
                if(Button(x+605,row+10,186,road.Exports(i)?T("Export an","Exports on"):T("Export aus","Exports off"),road.Exports(i)))
                {
                    if(allianceMode) Issue(Intent.Exports,i,road.Exports(i)?0:1);
                    else { road.SetExports(i,!road.Exports(i)); SaveGame(); }
                }
            }
            if(Campaign.Visiting) return;
            if(Campaign.Region==0) Paragraph(x+23,y+129,740,100,T("Beim Aufbruch wird deine gewonnene Zone zur Altsiedlung. Sie versorgt sich und liefert nur Überschüsse.",
                "When you depart, the conquered zone becomes a legacy settlement. It meets local needs before exporting surplus."),Paper);
            Text(x+23,y+327,757,32,T("Letzte Übergaben","Recent successions"),18,Amber,true);
            var events=Campaign.History;
            for(int j=0;j<Math.Min(3,events.Count);j++)
            {
                var e=events[events.Count-1-j];
                Text(x+23,y+365+j*36,760,34,e.from+"   >   "+e.to+"    /    "+(e.died?T("Tod","Death"):T("Epochenwechsel","New epoch"))+
                    (e.timeJump?T("    ·    Zeitsprung","    ·    Time jump"):""),16,Paper,true);
            }
            if(Campaign.CanReplay && Button(x+23,y+498,768,T("Übergang ins Niltal ansehen","Replay the Nile transition"))) ReplayChronicle();
        }

        void TravelPanel(float x,float y)
        {
            if(trip==null) return;
            int total=0;
            int Adjust(int value,string label,int row,int limit,int min=0)
            {
                float top=y+134+row*51;
                Text(x+26,top,221,41,label,16,Paper,true);
                if(Button(x+240,top,48,"−")) value=Math.Max(min,value-1);
                Text(x+292,top,61,41,value.ToString(),18,Amber);
                if(Button(x+358,top,48,"+")) value=Math.Min(limit,value+1);
                return value;
            }
            var to=catalog.GetZone(trip.targetZoneId);
            Text(x+24,y+65,764,36,T("Expedition nach ","Expedition to ")+Place(to),21,Amber,true);
            for(int i=0;i<4;i++)
            {
                trip.goods[i]=Adjust(trip.goods[i],L.resources[i]+"   /   "+World.Camp.Free(i),i,to.expeditionCapGoods);
                total+=trip.goods[i];
            }
            trip.extraWorkers=Adjust(trip.extraWorkers,Campaign.PartnerTravels?T("Mit Ehepartner","Includes spouse"):L.ui.people,4,to.expeditionCapPeople,Campaign.PartnerTravels?1:0);
            trip.meleeFighters=Adjust(trip.meleeFighters,L.units[0],5,to.expeditionCapFighters);
            trip.rangedFighters=Adjust(trip.rangedFighters,L.units[1],6,to.expeditionCapFighters);
            Text(x+24,y+99,760,28,T("Waren ","Goods ")+total+" / "+to.expeditionCapGoods+
                T("     ·     Bewohner bis ","     ·     Residents up to ")+to.expeditionCapPeople+
                T("     ·     Truppen bis ","     ·     Troops up to ")+to.expeditionCapFighters,15,Mint,true);
            if(allianceMode && board.seat!=0)
                Paragraph(x+435,y+167,350,128,T("Der Host legt Schwierigkeit und KI für alle fest.","The host sets difficulty and AI for everyone."),Paper);
            else
            {
            Text(x+435,y+141,350,34,L.ui.difficulty,16,Paper);
            if(Button(x+435,y+182,350,L.difficulties[(int)nextLevel])) nextLevel=(DifficultyLevel)(((int)nextLevel+1)%4);
            Text(x+435,y+241,350,34,L.ui.personality,16,Paper);
            if(Button(x+435,y+282,350,L.personalities[(int)nextProfile])) nextProfile=(AiPersonality)(((int)nextProfile+1)%4);
            }
            Paragraph(x+435,y+344,350,126,Campaign.Region==0?
                T("Die bisherige Führung zieht weiter. Die Siedlung bleibt erhalten.","Your leader continues. The settlement remains active."):
                T("Dein Erbe führt die Reise in die Bronzezeit an. Du reist als Familienmitglied mit.","Your heir leads the journey into the Bronze Age. You travel with them as family."),Mint);
            var status=Campaign.CheckTravel(trip);
            if(status==TravelStatus.Ready)
            {
                if(Button(x+24,y+508,765,T("Verbindlich aufbrechen","Confirm departure"),true)) TryDeparture();
            }
            else Text(x+24,y+498,765,60,Reason(status),18,Amber);
        }

        void FamilyPanel(float x,float y)
        {
            var p=World.People;
            Text(x+23,y+68,760,36,p.leaderName+"    /    "+Culture(p.home)+"    /    "+T("Versuch ","Attempt ")+p.attempt,21,Mint,true);
            string partner=p.stage==BondStage.Married?World.Person(p.companion).Name:T("Noch keine Ehe","Not married");
            Text(x+23,y+114,506,30,T("Ehepartner    /    ","Spouse    /    ")+partner,18,Paper,true);
            if(Button(x+536,y+109,255,T("Stammbaum    /    K","Family tree    /    K"))) { ShowTree(); return; }
            if(p.stage!=BondStage.Married)
            {
                Paragraph(x+23,y+161,757,98,T("Für ein Kind brauchst du eine Ehe. Sprich im Dorf mit einer erwachsenen Person und erfüllt zusammen die Aufgaben.",
                    "Marriage is required before starting a family. Meet an adult resident and complete your shared tasks."),Paper);
                if(Button(x+23,y+272,768,T("Dorf öffnen    /    F","Open village    /    F"))) { visitor=World.Companion; Open(Page.Village); }
            }
            else FamilyChoice(x,y);
            string mark(bool yes)=>yes?"[+]  ":"[ ]  ";
            var tech=catalog.GetEpoch(Campaign.Location.epochId).requiredKeyTechIds;
            string research=mark(Campaign.HasTech(tech[0]))+L.techNames[0]+"     "+mark(Campaign.HasTech(tech[1]))+L.techNames[1];
            Text(x+23,y+341,760,35,mark(World.Peaceful)+L.ui.victory+"      "+research,17,Mint,true);
            if(Campaign.Parcels.Count>0)
            {
                var b=Campaign.Parcels[0];
                var dist=new Vector2(b.x-World.X,b.z-World.Z);
                float diff=Mathf.DeltaAngle(heading,Mathf.Atan2(dist.x,dist.y)*Mathf.Rad2Deg);
                Text(x+23,y+384,750,31,T("Zurückgelassene Ladung    /    ","Dropped cargo    /    ")+
                    Mathf.RoundToInt(dist.magnitude*.01f)+" m   "+(Mathf.Abs(diff)<18?T("voraus","ahead"):diff<0?T("links","left"):T("rechts","right"))+
                    T("    ·    E zum Aufheben","    ·    E to retrieve"),17,Paper,true);
            }
            var status=Campaign.Gate();
            if(Campaign.Elder!=null)
                Text(x+23,y+483,768,38,T("Als Familienmitglied im Dorf    /    ","Living in the village as family    /    ")+Campaign.Elder.from,18,Mint,true);
            Text(x+23,y+427,768,40,Reason(status),18,Amber);
            if(allianceMode && !board.won && status==TravelStatus.Ready)
                Text(x+23,y+485,768,38,T("Auf den gemeinsamen Sieg warten   /   V","Waiting for team victory   /   V"),17,Mint);
            else if(!allianceMode && Campaign.HasPass && Campaign.Region==0 && status==TravelStatus.Ready)
                Text(x+23,y+485,768,38,T("Am Pass mit E aufbrechen","Press E at the pass to depart"),18,Mint);
            else if(status==TravelStatus.Ready && Button(x+23,y+485,768,T("Expedition vorbereiten","Prepare expedition"),true)) BeginTravel();
        }

        void FamilyChoice(float x,float y)
        {
            var children=Campaign.Children;
            string info=Campaign.Heir==null?T("Euer Kind wächst im Dorf auf.","Your child will grow up in the village."):
                T("Kinder   ","Children   ")+children.Count+T("     /     Nachfolge   ","     /     Heir   ")+Campaign.Heir.name+
                (Campaign.Growing?T("    ·    Kind","    ·    Child"):T("    ·    Erwachsen","    ·    Adult"));
            Text(x+23,y+165,758,36,info,18,Amber,true);
            if(Button(x+23,y+216,180,daughter?T("Tochter","Daughter"):T("Sohn","Son"))) daughter=!daughter;
            if(childDraft==null) SuggestChildName();
            if(Button(x+213,y+216,388,(editing==3?"":T("Name    /    ","Name    /    "))+childDraft+(editing==3?"|":""),editing==3))
                EditChildName();
            if(Button(x+611,y+216,180,T("Vorschlag","Suggest")))
            {
                StopNaming();
                childName=(childName+1)%childNames.Length;
                SuggestChildName();
            }
            if(!Button(x+23,y+278,768,children.Count==0?T("Gemeinsam für ein Kind entscheiden","Decide together to have a child"):
                T("Gemeinsam für ein weiteres Kind entscheiden","Decide together to have another child"),true)) return;
            ConfirmChild();
        }

        void EditChildName()
        {
            if(page!=Page.Family || World.Bond!=BondStage.Married) return;
            if(editing==3) { StopNaming(); return; }
            if(childDraft==null) SuggestChildName();
            typing=UnityEngine.InputSystem.Keyboard.current;
            if(typing!=null) { typing.onTextInput+=TypeName; EditName(3); }
        }

        void ConfirmChild()
        {
            if(page!=Page.Family || childDraft==null) return;
            StopNaming();
            if(allianceMode?Submit(new AllianceOrder{kind=Intent.Child,name=childDraft.Trim(),a=daughter?1:0})==ZoneResult.Ok:
                Campaign.WelcomeChild(World.LeaderId,childDraft.Trim(),daughter))
            {
                SaveGame();
                Say(childDraft.Trim()+T(" wächst jetzt im Dorf auf."," is growing up in the village."));
                childDraft=null;
            }
            else Say(T("Wähle einen anderen Namen oder prüfe die Ehe.","Choose another name or check your marriage."));
        }

        void SuggestChildName()
        {
            for(int i=0;i<childNames.Length;i++)
            {
                childDraft=childNames[childName];
                bool used=childDraft==World.People.leaderName || childDraft==World.Person(World.Companion).Name;
                foreach(var c in Campaign.Children) used|=string.Equals(childDraft,c.name,StringComparison.OrdinalIgnoreCase);
                if(!used) return;
                childName=(childName+1)%childNames.Length;
            }
            childDraft=childNames[childName]+" "+(Campaign.Children.Count+1);
        }

        void StopNaming()
        {
            if(editing!=3) return;
            if(typing!=null) typing.onTextInput-=TypeName;
            typing=null;
            editing=0;
        }

        void ChooseRetryCulture(float x,float y)
        {
            Text(x,y+273,720,32,T("Kultur für den neuen Versuch","Culture for this attempt"),17,Mint);
            if(Campaign.Region==2)
                Text(x,y+312,720,42,T("Niltal    /    Ägypten","Nile Valley    /    Egypt"),18,Paper);
            else
            {
                if(Button(x+16,y+312,337,"Pfyn",retryCulture==RiverScenario.Pfyn)) retryCulture=RiverScenario.Pfyn;
                if(Button(x+368,y+312,336,"Cortaillod",retryCulture==RiverScenario.Cortaillod)) retryCulture=RiverScenario.Cortaillod;
            }
        }

        void RestartZone()
        {
            var next=Campaign.PrepareRetry(Zone.Outcome==ZoneOutcome.Defeat?World.People.home:retryCulture,level,profile);
            if(next!=null) Commit(next);
        }
    }
}
