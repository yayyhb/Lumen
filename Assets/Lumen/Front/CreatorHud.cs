using UnityEngine;
using UnityEngine.InputSystem;
using Lumen.Simulation;

namespace Lumen
{
    public sealed partial class ValleyFront
    {
        LeaderStudio studio;
        PeopleState draft;
        Keyboard typing;
        int section,editing;
        string mapNumber;
        void UseClassicValley()=>mapNumber=null;
        bool replaceName;
        public bool Creating => page==Page.Creator;
        public bool Talking => page==Page.Village;

        void StartCreator()
        {
            mapNumber=rules.RiverCrossing && !allianceMode?
                (1+System.BitConverter.ToUInt32(System.Guid.NewGuid().ToByteArray(),0)%999999999).ToString():null;
            var old=World.People;
            draft=new PeopleState
            {
                profileName=old?.profileName ?? T("Reisende","Traveler"),
                leaderName="Ari",home=old?.home ?? RiverScenario.Cortaillod,rival=old?.rival ?? RiverScenario.Pfyn,
                look=new LeaderLook(),match=(old?.match ?? 0)+1
            };
            section=editing=0;
            typing=Keyboard.current;
            if(typing!=null) typing.onTextInput+=TypeName;
            Open(Page.Creator);
            view.ShowWorld(false);
            studio=new LeaderStudio(eye);
            studio.Sculpt(draft.look);
        }

        string EditedName
        {
            get => editing==4?mapNumber:editing==3?childDraft:editing==1?draft.profileName:draft.leaderName;
            set { if(editing==4) mapNumber=value; else if(editing==3) childDraft=value; else if(editing==1) draft.profileName=value; else draft.leaderName=value; }
        }

        void TypeName(char c)
        {
            if(Suspended || editing==0 || !(Creating || (editing==3 && page==Page.Family))) return;
            if(!char.IsLetterOrDigit(c) && c!=' ' && c!='-' && c!='\'' && c!='’') return;
            if(editing==4 && (c<'0' || c>'9')) return;
            if(replaceName) EditedName="";
            replaceName=false;
            if(EditedName.Length<(editing==4?9:22)) EditedName+=c;
        }
        void Erase()
        {
            if(editing==0 || EditedName.Length==0) return;
            EditedName=replaceName?"":EditedName.Substring(0,EditedName.Length-1);
            replaceName=false;
        }

        void EndStudio()
        {
            editing=0;
            if(typing!=null) typing.onTextInput-=TypeName;
            typing=null;
            studio?.Dispose();
            studio=null;
            draft=null;
        }

        void SelectSection(int tab)
        {
            section=tab;
            editing=0;
            studio.Portrait=tab==1;
            studio.Position();
        }

        void EditName(int id)
        {
            editing=id;
            replaceName=true;
        }

        void BackFromCreator()
        {
            EndStudio();
            view.ShowWorld(true);
            Open(allianceMode?Page.Lobby:Page.Start);
            Sync();
        }

        void LaunchPeople()
        {
            draft.profileName=draft.profileName.Trim();
            draft.leaderName=draft.leaderName.Trim();
            if(!RiverScenario.NameAllowed(draft.profileName) || !RiverScenario.NameAllowed(draft.leaderName))
            {
                Say(T("Beide Namen brauchen mindestens einen Buchstaben.","Both names need at least one letter."));
                return;
            }
            if(!RiverScenario.Allows(draft.scenario,draft.home,draft.rival))
            {
                Say(T("Keine belegte Begegnung in dieser Region und Zeit.","No documented contact for this place and period."));
                return;
            }
            if(allianceMode) { LaunchAlliance(); return; }
            // Draw once at campaign creation. Checkpoints and saves retain the whole schedule.
            ulong seed=rules.RiverCrossing?System.BitConverter.ToUInt64(System.Guid.NewGuid().ToByteArray(),0):42UL;
            int key=0;
            if(mapNumber!=null && (!int.TryParse(mapNumber,out key) || key<=0))
            {
                Say(T("Kartenwert von 1 bis 999999999 eingeben.","Enter a map number from 1 to 999999999."));
                return;
            }
            var run=World.Ended || World.Peaceful?World.Next(level,profile,seed,key,borders:key!=0,capture:key!=0):new FrontRun(rules,level,profile,seed,key,borders:key!=0,capture:key!=0);
            run.CreatePeople(draft);
            float yaw=rules.RiverCrossing?0:32;
            if(!Write(run,yaw,9)) return;
            EndStudio();
            Present(Campaign?.World ?? run,yaw,9,true);
        }

        string Culture(string id)=>id==RiverScenario.Egypt?T("Ägypten","Egypt"):id==RiverScenario.Pfyn?"Pfyn":"Cortaillod";

        void CreatorPanel()
        {
            float x=W-590,y=(H-680)*.5f,c=(W-602)*.5f;
            Box(x,y,568,680,Ink,15);
            Text(x+22,y+12,425,42,T("Deine Führungsperson","Your leader"),24,Paper,true);
            if(Button(x+458,y+13,88,L.languageButton)) English=!English;
            string[] tabs={T("Identität","Identity"),T("Gesicht","Face"),T("Körper","Body")};
            for(int i=0;i<3;i++) if(Button(x+22+177*i,y+70,170,tabs[i],section==i)) SelectSection(i);
            bool dirty=false;
            var a=draft.look;
            int Slider(int value,string label,float top)
            {
                Text(x+24,y+top,188,32,label,16,Paper,true);
                int n=Mathf.RoundToInt(GUI.HorizontalSlider(new Rect(x+216,y+top+10,286,23),value,0,10));
                Text(x+510,y+top,38,32,n.ToString(),16,Amber);
                dirty|=n!=value;
                return n;
            }
            int Palette(int value,string label,int[] colors,float top)
            {
                Text(x+24,y+top,179,42,label,16,Paper,true);
                for(int i=0;i<colors.Length;i++)
                {
                    float xx=x+214+47*i;
                    int rgb=colors[i];
                    Box(xx,y+top,40,40,i==value?Amber:Field,20);
                    Box(xx+4,y+top+4,32,32,new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255),16);
                    if(GUI.Button(new Rect(xx,y+top,40,40),GUIContent.none,GUIStyle.none)) { dirty=true; return i; }
                }
                return value;
            }
            void NameField(int id,string label,string value,float top)
            {
                Text(x+24,y+top,177,42,label,16,Paper,true);
                if(Button(x+208,y+top,338,value+(editing==id?" |":""),editing==id))
                    EditName(id);
            }
            string ChooseCulture(string label,string current,float top)
            {
                Text(x+24,y+top,175,42,label,16,Paper,true);
                for(int i=0;i<2;i++)
                {
                    string option=i==0?RiverScenario.Cortaillod:RiverScenario.Pfyn;
                    if(Button(x+208+i*172,y+top,166,Culture(option),current==option)) { editing=0; return option; }
                }
                return current;
            }
            if(section==0)
            {
                NameField(1,T("Lokales Profil","Local profile"),draft.profileName,136);
                NameField(2,T("Figurenname","Leader name"),draft.leaderName,188);
                Text(x+24,y+240,508,28,T("Zum Ändern einen Namen anklicken und tippen.","Click a name and type to replace it."),15,Mint,true,false);
                if(Button(x+22,y+281,258,T("Männlich","Male"),!a.female)) { a.female=false; dirty=true; editing=0; }
                if(Button(x+288,y+281,258,T("Weiblich","Female"),a.female)) { a.female=true; dirty=true; editing=0; }
                Text(x+24,y+345,520,30,T("Schweizer Mittelland    /    um 3800 v. Chr.","Swiss Plateau    /    around 3800 BCE"),18,Amber,true);
                draft.home=ChooseCulture(T("Eigenes Dorf","Your village"),draft.home,390);
                draft.rival=ChooseCulture(T("Gegnerisches Dorf","Rival village"),draft.rival,441);
                Text(x+24,y+496,530,28,T("Archäologische Kulturen. Dörfer und Personen sind erfunden.",
                    "Archaeological cultures. Villages and people are fictional."),15,Mint,true,false);
                Text(x+24,y+525,520,26,T("Gleiche Herkunft ist möglich. Beide Dörfer wirtschaften getrennt.",
                    "Villages may share a culture. Each has its own economy."),15,Paper,true,false);
            }
            if(section==1)
            {
                a.cheeks=Slider(a.cheeks,T("Gesichtsbreite","Face width"),136);
                a.jaw=Slider(a.jaw,T("Kiefer","Jaw"),184);
                a.eyes=Slider(a.eyes,T("Augenabstand","Eye spacing"),232);
                a.brows=Slider(a.brows,T("Augenbrauen","Eyebrows"),280);
                a.nose=Slider(a.nose,T("Nase","Nose"),328);
                a.lips=Slider(a.lips,T("Mund","Mouth"),376);
                a.iris=Palette(a.iris,T("Augenfarbe","Eye colour"),LeaderStudio.Eyes,430);
                if(Button(x+24,y+499,522,T("Bart","Beard")+"   /   "+(a.beard?T("An","On"):T("Aus","Off")),a.beard))
                { a.beard=!a.beard; dirty=true; }
            }
            if(section==2)
            {
                a.height=Slider(a.height,T("Größe","Height"),136);
                a.shoulders=Slider(a.shoulders,T("Schultern","Shoulders"),185);
                a.build=Slider(a.build,T("Statur","Build"),234);
                a.skin=Palette(a.skin,T("Hautton","Skin tone"),LeaderStudio.Skin,293);
                a.hair=Palette(a.hair,T("Haarfarbe","Hair colour"),LeaderStudio.Hair,354);
                Text(x+24,y+415,175,42,T("Frisur","Hair style"),16,Paper,true);
                for(int i=0;i<5;i++)
                    if(Button(x+214+67*i,y+415,61,(i+1).ToString(),i==a.style)) { a.style=i; dirty=true; }
                a.cloth=Palette(a.cloth,T("Kleidung","Clothing"),LeaderStudio.Cloth,481);
            }
            if(dirty) studio.Sculpt(a);
            Box(c-248,26,496,50,Ink);
            Text(c-248,26,496,50,"L U M E N     /     "+draft.leaderName,20,Paper);
            Box(c-233,H-81,466,62,Ink);
            float angle=GUI.HorizontalSlider(new Rect(c-211,H-54,258,23),studio.Yaw,0,360);
            if(!Mathf.Approximately(angle,studio.Yaw)) {studio.Yaw=angle; studio.Position();}
            if(Button(c+70,H-71,151,studio.Portrait?T("Ganzkörper","Full body"):T("Porträt","Portrait")))
            { studio.Portrait=!studio.Portrait; studio.Position(); }
            if(section==0 && mapNumber!=null) NameField(4,T("Kartenwert","Map number"),mapNumber,558);
            else Text(x+24,y+565,520,26,T("Die Figur wird beim Start für diese Partie gespeichert.",
                "Starting saves this leader for the current match."),16,Mint,true,false);
            if(Button(x+22,y+612,169,L.ui.back)) { BackFromCreator(); return; }
            if(Button(x+201,y+612,345,L.ui.startZone+"    /    Enter",true)) LaunchPeople();
        }
    }
}
