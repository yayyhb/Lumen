using UnityEngine;
using Lumen.Simulation;

namespace Lumen
{
    public sealed partial class ValleyFront
    {
        int visitor=-1;

        string TaskHint()
        {
            switch(World.Bond)
            {
                case BondStage.Introduced: return World.Load==0?T("Holz übergeben","Hand over wood"):T("Bauholz am Lager holen","Collect wood from store");
                case BondStage.Delivered: return T("Sitzbank am Lager bauen","Build bench at store");
                case BondStage.Built: return T("Über die Ehe sprechen","Discuss marriage");
                case BondStage.Accepted: return T("Deine Antwort","Your answer");
                case BondStage.Married: return T("Verheiratet","Married");
                default: return T("Dorf kennenlernen","Meet the villagers");
            }
        }

        void FamilyHint()
        {
            float y=World.Peaceful?118:185;
            Box(24,y,348,74,Ink);
            Text(42,y+5,315,30,"F    /    "+TaskHint(),17,Paper,true);
            var p=Zone.CivilianById(World.Companion>0?World.Companion:visitor);
            Text(42,y+35,315,31,p!=null && p.IsActive?Location(p.Id):
                T("Einwohner im eigenen Dorf","Residents of your village"),15,Mint,true);
        }

        string Location(int id)
        {
            var c=Zone.CivilianById(id);
            if(c==null || !c.IsActive) return T("Fortgezogen","Departed");
            var d=view.Point(c.Cell)-FrontView.Feet(World);
            float angle=Mathf.DeltaAngle(heading,Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg);
            string way=World.WithinReach(id)?T("In der Nähe","Nearby"):
                Mathf.Abs(angle)<19?T("Geradeaus","Ahead"):angle<0?T("Links","Left"):T("Rechts","Right");
            return World.Person(id).Name+"    ·    "+Mathf.RoundToInt(d.magnitude)+" m    /    "+way;
        }

        void VillageChoice(VillageAction action,int id)
        {
            var result=allianceMode?Issue(Networking.Intent.Village,(int)action,id):World.Village(action,id);
            if(result!=ZoneResult.Ok)
            {
                if(result==ZoneResult.BadSite) Say(T("Erst näher herangehen","Move closer first"));
                else if(result==ZoneResult.Occupied) Say(T("Zuerst die Hände frei machen","Free your hands first"));
                else Report(result);
                return;
            }
            noticeUntil=0;
            SaveGame();
        }

        void VillagePanel()
        {
            float x=W*.5f-390,y=H*.5f-298;
            var state=World.People;
            Box(x,y,780,596,Ink,15);
            Text(x+24,y+12,542,42,state.leaderName+"    /    "+Culture(state.home),24,Paper,true);
            Text(x+24,y+56,730,26,T("Profil   ","Profile   ")+state.profileName+
                T("     ·     Nachbardorf   ","     ·     Rival village   ")+Culture(state.rival),16,Mint,true);
            if(Button(x+614,y+19,140,L.languageButton)) English=!English;
            int index=0;
            int count=Zone.ActiveCivilianCount(Own)+Zone.Children(Own);
            visitorPage=Mathf.Clamp(visitorPage,0,Mathf.Max(0,(count-1)/10));
            int first=visitorPage*10;
            if(first>0 && Button(x+24,y+121,40,"<")) visitorPage--;
            if(first+10<count && Button(x+715,y+121,40,">")) visitorPage++;
            foreach(var c in Zone.Civilians)
            {
                if(c.Owner!=Own || !c.IsActive) continue;
                int slot=index++-first;
                if(slot<0 || slot>=10) continue;
                float px=x+70+slot%5*129,py=y+100+slot/5*51;
                if(Button(px,py,123,(c.Id==World.Companion?"*  ":"")+World.Person(c.Id).Name,c.Id==visitor)) visitor=c.Id;
            }
            if(visitor<1)
            {
                Text(x+24,y+224,732,42,T("Wen möchtest du kennenlernen?","Who would you like to meet?"),22,Paper);
                Text(x+24,y+274,730,38,T("Wähle eine Person und gehe zu ihr. F öffnet das Gespräch.",
                    "Choose someone and walk over. Press F to talk."),18,Mint);
                Text(x+24,y+315,730,38,T("Ehe und Herkunft sind unabhängig voneinander.",
                    "You can marry someone from either culture."),17,Paper);
            }
            else
            {
                var person=World.Person(visitor);
                bool close=World.WithinReach(visitor);
                var resident=Zone.CivilianById(visitor);
                string age=resident.Dependent?ResidentStatus(resident):person.Age+T(" Jahre"," years");
                Text(x+24,y+211,730,34,Location(visitor)+"     ·     "+age+"     ·     "+
                    Culture(person.Culture)+(person.Culture==state.home?"":T("   /   zugewandert","   /   newcomer")),18,Amber,true);
                string one="",two="",option="";
                var action=VillageAction.Meet;
                int who=visitor;
                bool canDecline=false;
                if(resident.Dependent) one=T("Eltern    ","Parents    ")+FamilyNames(resident);
                else if(!string.IsNullOrEmpty(World.PartnerName(visitor)))
                    one=T("In einer Beziehung mit ","In a relationship with ")+World.PartnerName(visitor);
                else if(World.IsRelative(visitor))
                {
                    one=T("Ihr gehört zur selben Familie.","You belong to the same family.");
                }
                else if(World.Bond==BondStage.None)
                {
                    one=T("„Ich möchte einen Platz am Lager schaffen, an dem wir uns treffen können.“",
                          "“I’d like to make a place by the store where we can meet.”");
                    two=T("Liefert zusammen Holz und baut eine Sitzbank. Eine Ehe ist freiwillig.",
                        "Bring wood together and build a bench. Marriage is optional.");
                    option=T("Gemeinsam beginnen","Work together");
                }
                else if(visitor!=World.Companion)
                    one=T("Deine Bezugsperson ist ","Your companion is ")+World.Person(World.Companion).Name+".";
                else if(World.Bond==BondStage.Married)
                {
                    one=T("Ihr seid verheiratet.","You are married.");
                    two=state.leaderName+"   +   "+person.Name;
                }
                else
                {
                    canDecline=true;
                    if(World.Bond==BondStage.Introduced && World.Load==0)
                    {
                        one=T("„Gib mir das Holz. Ich bereite die Sitzfläche vor.“","“Hand me the timber. I'll prepare the seat.”");
                        two=T("Die Übergabe verbraucht eine Einheit Holz.","Handing it over uses one unit of wood.");
                        action=VillageAction.HandOver;
                        option=T("Holz übergeben","Hand over wood");
                    }
                    else if(World.Bond==BondStage.Introduced || World.Bond==BondStage.Delivered)
                    {
                        bool timber=World.Bond==BondStage.Introduced;
                        var store=Zone.PrimaryStoreOf(Own);
                        float best=float.MaxValue;
                        foreach(var b in Zone.Buildings)
                        {
                            if(b.Owner!=Own || b.Kind!=BuildingKind.Store) continue;
                            float d=(view.Point(b.Cell)-FrontView.Feet(World)).magnitude;
                            if(d<best) { best=d; store=b; }
                        }
                        who=store?.Id ?? -1;
                        close=best<=3.8f;
                        one=timber?T("„Bring mir einen Stamm. Du kannst ihn auch selbst sammeln.“",
                            "“Bring me a log. You can also gather one yourself.”"):
                            T("„Die Sitzfläche ist fertig. Baue am Lager die Stützen aus Stein.“",
                            "“The seat is ready. Make stone supports by the store.”");
                        two=(who<0?T("Kein eigenes Lager","No store"):L.buildings[1]+"   "+Mathf.RoundToInt(best)+" m")+
                            "     /     "+(timber?L.resources[0]:L.resources[1])+"   "+World.Camp.Free(timber?0:1);
                        action=timber?VillageAction.CollectTimber:VillageAction.BuildBench;
                        option=timber?T("1 Holz aus dem Lager nehmen","Take 1 wood from the store"):T("Sitzbank bauen    /    1 Stein","Build bench    /    1 stone");
                        if(!timber && World.BenchStore>0) option=T("Sitzbank erneuern    /    1 Stein","Rebuild bench    /    1 stone");
                    }
                    else if(World.Bond==BondStage.Built)
                    {
                        one=T("„Die Bank ist fertig. Setzen wir uns zusammen?“","“The bench is ready. Shall we sit together?”");
                        two=T("Du kannst jetzt über eine gemeinsame Zukunft sprechen.","You can now discuss a future together.");
                        action=VillageAction.Propose;
                        option=T("Nach einer Ehe fragen","Ask about marriage");
                    }
                    else
                    {
                        one=T("„Ja, ich möchte dich heiraten. Möchtest du das auch?“","“Yes, I’d like to marry you. Is that what you want too?”");
                        two=T("Erst mit deiner Zustimmung seid ihr verheiratet.","Marriage requires your agreement too.");
                        action=VillageAction.Confirm;
                        option=T("Ja, ich will","Yes, I do");
                    }
                }
                Text(x+24,y+269,732,36,one,17,Paper,true,false);
                Text(x+24,y+308,732,36,two,17,Mint,true,false);
                if(option!="")
                {
                    if(close)
                    {
                        if(Button(x+24,y+366,732,option,true)) VillageChoice(action,who);
                    }
                    else Text(x+24,y+366,732,42,option+T("    ·    Näher herangehen","    ·    Move closer"),17,Amber);
                }
                if(canDecline && World.WithinReach(visitor) && Button(x+24,y+428,732,T("Nein, wir bleiben Nachbarn","No, let's stay neighbours")))
                    VillageChoice(VillageAction.Decline,visitor);
            }
            if(Button(x+24,y+527,732,T("Zurück ins Tal    /    F","Return to valley    /    F"))) Open(Page.Field);
        }
    }
}
