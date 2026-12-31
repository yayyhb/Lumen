using Lumen.Simulation;
using UnityEngine;

namespace Lumen
{
    public sealed partial class ValleyFront
    {
        ZonePrototype.LocaleData de,en;
        ZonePrototype.LocaleData L => English?en:de;
        void LoadText()
        {
            de=JsonUtility.FromJson<ZonePrototype.LocaleData>(Resources.Load<TextAsset>("StoneAgeM2-de").text);
            en=JsonUtility.FromJson<ZonePrototype.LocaleData>(Resources.Load<TextAsset>("StoneAgeM2-en").text);
        }

        string T(string german,string english) => English?english:german;
        GUIStyle textStyle;
        static readonly Color32 Ink=new Color32(23,43,41,240), Paper=new Color32(255,244,215,255),
            Amber=new Color32(255,196,98,255), Mint=new Color32(142,222,193,255),
            Field=new Color32(47,76,69,250);

        float Scale => Mathf.Min(Screen.width/1280f,Screen.height/720f);
        float W => Screen.width/Scale;
        float H => Screen.height/Scale;
        static void Box(float x,float y,float w,float h,Color color,float radius=8) =>
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,0,radius);

        void Text(float x,float y,float w,float h,string title,int size,Color color,bool left=false,bool bold=true)
        {
            textStyle.fontSize=size;
            textStyle.normal.textColor=color;
            textStyle.alignment=left?TextAnchor.MiddleLeft:TextAnchor.MiddleCenter;
            textStyle.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
            if(Application.isBatchMode && page==Page.Food && Event.current.type==EventType.Repaint)
            {
                var required=textStyle.CalcSize(new GUIContent(title));
                if(required.x>w+1 || required.y>h+1) Debug.LogError("PC14 clipped food label "+title);
            }
            GUI.Label(new Rect(x,y,w,h),title,textStyle);
        }

        bool Button(float x,float y,float w,string label,bool highlight=false)
        {
            var r=new Rect(x,y,w,42);
            Box(x,y,w,42,r.Contains(Event.current.mousePosition)?Mint:highlight?Amber:Field);
            Text(x,y,w,42,label,17,highlight || r.Contains(Event.current.mousePosition)?Ink:Paper);
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }


        static readonly BuildingKind[] plans={BuildingKind.Workshop,BuildingKind.Home,BuildingKind.Barracks,
            BuildingKind.CivilOutpost,BuildingKind.MilitaryOutpost};
        void Choose(int index)
        {
            Open(Page.Field);
            preview=plans[index];
        }

        string Cost(int[] costs)
        {
            string label="";
            for(int i=0;i<4;i++) if(costs[i]>0) label+="   "+costs[i]+" "+L.resources[i];
            return label;
        }

        string Prompt()
        {
            if(preview!=BuildingKind.None)
            {
                if(site<0) return T("Freies Feld in 2–10 m Entfernung anvisieren","Aim at a plot 2–10 m away");
                var check=World.CheckSite(preview,site);
                var area=Zone.Sectors[Zone.SectorAt(site)];
                if(area.PendingOutpost?.Owner==Own)
                    return T("Sektor ","Sector ")+(area.Id+1)+T(" ist reserviert. Zuerst den Außenposten fertigstellen.",
                        " is reserved. Finish the outpost first.");
                if(!Zone.Borders && Zone.Trails!=null && check==ZoneResult.Ok && area.Owner==FactionId.None)
                    return L.buildings[(int)preview]+T("   /   Linksklick reserviert Sektor ","   /   Click to reserve sector ")+
                        (area.Id+1)+T("   ·   Rechts abbrechen","   ·   Right click to cancel");
                return L.buildings[(int)preview]+"    /    "+(check==ZoneResult.Ok?
                    T("Linksklick zum Bauen","Left click to build"):L.errors[(int)check])+T("    ·    Rechts abbrechen","    ·    Right click to cancel");
            }
            if(WorkingMaterial) return HarvestTool()+
                T("    ·    E   Abbrechen","    ·    E   Cancel");
            if(World.GatherLeft>0) return T("Sammeln","Gathering")+"   "+(World.GatherLeft*rules.TickDuration).ToString("0.0")+" s    ·    E   "+L.ui.cancel;
            if(AimedSite() is BuildingEntity construction) return SitePrompt(construction);
            if(aim==Aim.Deposit)
            {
                var d=Zone.DepositAt(target);
                if(Zone.Sectors[d.SectorId].PendingOutpost?.Owner==Own)
                    return (d.ResourceIndex==2?FoodName(d.Cell):L.resources[d.ResourceIndex])+T("   /   Verfügbar, sobald der Außenposten steht",
                        "   /   Available when the outpost is complete");
                if(Zone.Trails!=null) return HarvestHint(d);
                string action=d.ReservedByWorkerId>=0?T("Reserviert","Reserved"):
                    (view.Point(target)-FrontView.Feet(World)).sqrMagnitude>3.8f*3.8f?
                    T("Näher herangehen","Move closer"):T("E   Sammeln","E   Gather");
                string amount=d.Unlimited?T("Unerschöpflich","Unlimited"):d.Remaining.ToString();
                return L.resources[d.ResourceIndex]+"   "+amount+"    /    "+(World.Load<0?action:T("Zum Lager","Go to the store"));
            }
            if(aim==Aim.Fighter)
            {
                var u=Zone.FighterById(target);
                return L.units[(int)u.Kind]+"   "+u.Hp+" / "+u.MaxHp+"    ·    "+(u.Owner==Own?
                    "E   "+(selected.Contains(target)?T("Abwählen","Deselect"):T("Auswählen","Select")):
                    T("Links   Zuschlagen    ·    Rechts   Angriff befehlen","Left   Strike    ·    Right   Order attack"));
            }
            if(characterMode && aim==Aim.Worker && World.Person(target).Id>0 && Zone.CivilianById(target).Dependent)
                return World.Person(target).Name+"   ·   "+ResidentStatus(Zone.CivilianById(target))+T("    /    N   Dorfleben","    /    N   Village life");
            if(characterMode && aim==Aim.Worker && World.Person(target).Id>0)
                return World.Person(target).Name+(Zone.Trails!=null?"   ·   "+ResidentStatus(Zone.CivilianById(target)):"")+
                    T("    /    F   Ansprechen     ·     E   Arbeitsauftrag","    /    F   Talk     ·     E   Assign work");
            if(aim==Aim.Worker) return Zone.CivilianById(target).Owner==Own?
                T("E   Arbeitsauftrag","E   Assign work")+"    /    #"+target:L.errors[(int)ZoneResult.CivilianProtected];
            if(aim==Aim.Building)
            {
                var b=Zone.BuildingAt(target);
                if(Zone.IndividualCapture && b.Owner!=Own)
                    return L.buildings[(int)b.Kind]+T("   ·   Bis auf 3,5 m nähern   /   Rechtsklick mit Truppen",
                        "   ·   Approach within 3.5 m   /   Right click with troops");
                return L.buildings[(int)b.Kind]+"    /    "+(b.Owner!=Own?T("Gegner","Enemy"):
                    b.Kind==BuildingKind.Store && World.Load>=0?T("E   Abliefern","E   Deliver"):T("E   Verwalten","E   Manage"));
            }
            if(World.Load>=0) return CargoLabel(World.Load)+"    /    "+T("Zum Lager tragen und E drücken","Carry to the store and press E");
            if(selected.Count>0) return T("Rechts   Marschieren    ·    Leertaste   Zu mir    ·    H   Halten    ·    R   Rückzug",
                "Right click   Move    ·    Space   Rally    ·    H   Hold    ·    R   Retreat");
            return T("WASD   Gehen    ·    Maus   Umsehen    ·    E   Interagieren    ·    Q   Alle Truppen",
                "WASD   Walk    ·    Mouse   Look    ·    E   Interact    ·    Q   All troops");
        }

        string Goal()
        {
            if(Zone.EnemyBroken && !World.Peaceful) return T("Übrige Gebäude einnehmen","Capture remaining buildings");
            if(World.Peaceful) return L.ui.victory+"    /    G";
            foreach(var u in Zone.Fighters)
                if(u.Owner!=Own && u.State==UnitState.Active && World.Visible(u.Cell)) return L.ui.enemySpotted;
            bool shop=false,barracks=false,shopSite=false,barracksSite=false;
            foreach(var b in Zone.Buildings)
            {
                if(b.Owner!=Own) continue;
                if(b.UnderConstruction)
                {
                    shopSite|=b.Kind==BuildingKind.Workshop;
                    barracksSite|=b.Kind==BuildingKind.Barracks;
                    continue;
                }
                shop|=b.Kind==BuildingKind.Workshop;
                barracks|=b.Kind==BuildingKind.Barracks;
            }
            if(!shop && shopSite) return T("Werkstatt im Bau","Building workshop");
            if(!shop) return T("B  +  1    Werkstatt errichten","B  +  1    Build a workshop");
            if(!barracks && barracksSite) return T("Kaserne im Bau","Building barracks");
            if(!barracks) return T("B  +  3    Kaserne errichten","B  +  3    Build a barracks");
            if(Zone.ActiveFighterCount(Own)==0) return T("G    Truppen ausbilden","G    Train troops");
            return T("Nach Nordosten vorrücken","Advance northeast");
        }

        string RoadHint()
        {
            switch(World.CheckRoad(RoadX,RoadZ))
            {
                case ZoneResult.Ok: return T("Linksklick   3 m Erdweg befestigen   ·   1 Holz und 1 Stein","Left click   Compact 3 m of dirt road   ·   1 wood and 1 stone");
                case ZoneResult.TechLocked: return T("Zuerst Feuer und Steinwerkzeuge erforschen (T)","Research fire and stone tools first (T)");
                case ZoneResult.WrongTerritory: return T("Der Abschnitt muss im eigenen Gebiet liegen","Build the entire section in your own territory");
                case ZoneResult.Occupied: return T("Hier ist der Weg schon befestigt","This section is already surfaced");
                case ZoneResult.Cost: return T("Du brauchst 1 freies Holz und 1 freien Stein","You need 1 available wood and 1 available stone");
                default: return T("Auf einen deutlichen Trampelpfad stellen und ihm entlangblicken","Stand on a well-worn trail and face along it");
            }
        }

        void FieldHud()
        {
            string[] compass={"N",T("NO","NE"),T("O","E"),T("SO","SE"),"S","SW","W","NW"};
            Box(24,22,348,86,Ink);
            var sector=Zone.Sectors[Zone.SectorAt(World.Cell)];
            string owner=sector.PendingOutpost?.Owner==Own?T("Reserviert","Reserved"):
                Zone.OwnerAt(World.Cell)==Own?T("Eigen","Own"):Zone.OwnerAt(World.Cell)==FactionId.None?"Neutral":T("Gegner","Enemy");
            Text(42,32,310,25,"L U M E N    /    "+compass[Mathf.RoundToInt(heading/45)%8]+"   "+Mathf.RoundToInt(heading)+"°     /     "+(sector.Id+1)+"   "+owner,15,Mint,true);
            Text(42,62,318,30,Goal(),18,Paper,true);
            if(characterMode) FamilyHint();
            if(Campaign!=null) CampaignHint();
            if(allianceMode) TeamHint();
            if(Zone.Rules.RiverCrossing)
            {
                int column=Mathf.Clamp(World.X/2400,0,2);
                string bridge=column==0?T("Westbrücke","West bridge"):
                    column==1?T("Mittelbrücke","Middle bridge"):T("Ostbrücke","East bridge");
                if(Zone.Valley.Highland) bridge=column==0?T("Westklamm","West gorge"):
                    column==1?T("Felsentor","Rock gate"):T("Ostklamm","East gorge");
                var towards=view.Point(ZoneSimulation.Id(Zone.Valley.Crossing(column),Zone.Valley.Middle))-FrontView.Feet(World);
                int bearing=Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(towards.x,towards.z)*Mathf.Rad2Deg,360)/45)%8;
                string bank=Zone.Valley.Highland?T("Hochland","Highland"):Zone.Valley.OnRiver(ZoneSimulation.CellZ(World.Cell))?T("Am Fluss","River"):
                    World.Z<Zone.Valley.Middle*300?T("Südufer","South bank"):T("Nordufer","North bank");
                float center=W*.5f-85;
                Box(center-171,22,342,56,Ink);
                Text(center-168,26,336,22,bank+(Zone.Valley.Key==0?"":"  ·  #"+Zone.Valley.Key),15,Mint);
                Text(center-168,48,336,24,bridge+"    /    "+compass[bearing]+"   "+Mathf.RoundToInt(towards.magnitude)+" m",16,Paper);
                int wear=Zone.Trails.At(World.X,World.Z);
                string path=wear==Footpaths.Road?T("Erdweg","Dirt road"):wear>=Footpaths.PathThreshold?
                    T("Trampelpfad","Footpath"):wear>0?T("Spuren","Tracks"):T("Wiese","Meadow");
                Box(center-171,80,342,32,Ink);
                if(Zone.Borders) BorderHint(center);
                Text(center-168,83,336,25,roadMode?T("P   Straßenbau beenden","P   Exit road mode"):
                    path+T("     P   Straßenbau","     P   Roads"),15,Amber);
                Box(24,World.Peaceful?202:269,348,36,Ink);
                Text(30,World.Peaceful?206:273,336,27,T("N   Dorfleben","N   Village life")+"     /     "+PeriodName(),16,Mint);
            }
            if(!World.Peaceful)
            {
                Box(24,118,348,57,Ink);
                Text(42,122,310,26,T("Leben   ","Health   ")+World.Health+" / "+World.MaxHealth+
                    (World.Cooldown==0?T("     Links   Nahkampf","     Left   Melee"):"     "+(World.Cooldown*rules.TickDuration).ToString("0.0")+" s"),15,Paper,true);
                Box(42,155,310,7,Field,3);
                if(World.Health>0) Box(42,155,310f*World.Health/World.MaxHealth,7,World.Health<35?Amber:Mint,3);
            }
            Box(W-542,22,518,86,Ink);
            for(int i=0;i<4;i++)
            {
                float x=W-534+i*126;
                Text(x,32,126,25,L.resources[i],15,Mint);
                Text(x,56,126,40,World.Camp.Free(i)+"   +"+World.Camp.Incoming[i],22,Paper);
            }
            if(Zone.Trails!=null)
            {
                Box(W-542,111,518,33,Ink);
                FoodBreakdown(W-535,113,168,false);
                FoodBearing(compass);
            }
            Box(W*.5f-9,H*.5f-1,18,2,Ink);
            Box(W*.5f-1,H*.5f-9,2,18,Ink);
            Box(W*.5f-3,H*.5f-3,6,6,Paper,3);
            Box(W*.5f-440,H-110,880,86,Ink);
            if(!roadMode && preview==BuildingKind.None)
            {
                if(WorkingMaterial) HarvestProgress();
                else if(!CaptureProgress() && AimedSite() is BuildingEntity siteInfo) SiteProgress(siteInfo);
            }
            Text(W*.5f-435,H-103,870,34,roadMode?RoadHint():Prompt(),18,Paper);
            Text(W*.5f-435,H-69,870,36,"Tab   "+L.ui.overview+"      B   "+L.ui.build+"      T   "+L.ui.research+
                "      G   "+(World.Peaceful?L.ui.victory:L.ui.army+"  "+selected.Count+"/"+Zone.ActiveFighterCount(Own))+"      L   "+L.languageButton,16,Amber);
        }

        bool CaptureProgress()
        {
            if(!Zone.IndividualCapture || World.Peaceful) return false;
            BuildingEntity focus=null;
            foreach(var b in Zone.Buildings)
            {
                if(!World.Visible(b.Cell)) continue;
                if(aim==Aim.Building && target==b.Cell && (b.Owner!=Own || b.CaptureWork>0))
                { focus=b; break; }
                if(b.Capture==CaptureStatus.Advancing || b.Capture==CaptureStatus.Defended)
                    if(focus==null || b.Owner==Own) focus=b;
            }
            if(focus==null) return false;
            float x=W*.5f-238,y=H-206;
            int ticks=Zone.CaptureTicks(focus.Kind);
            string status=focus.Capture==CaptureStatus.Defended?T("Gegenwehr","Contested"):
                focus.Capture==CaptureStatus.Vacant?T("Unterbrochen","Interrupted"):
                focus.Owner==Own?T("Wird angegriffen","Under attack"):T("Einnahme","Capturing");
            Box(x,y,476,83,Ink,12);
            Text(x+16,y+7,347,27,L.buildings[(int)focus.Kind]+"   /   "+status,18,Paper,true);
            Text(x+372,y+7,90,27,100*focus.CaptureWork/ticks+" %",18,Amber);
            Box(x+16,y+39,444,8,Field);
            if(focus.CaptureWork>0) Box(x+16,y+39,444f*focus.CaptureWork/ticks,8,focus.Owner==Own?Amber:Mint);
            Text(x+12,y+50,452,27,Mathf.CeilToInt((ticks-focus.CaptureWork)/(float)rules.tickHz)+
                T(" s übrig   ·   Verteidigung bis 6 m"," s left   ·   Defenders within 6 m block capture"),15,Paper);
            return true;
        }

        void Options(float x,float y)
        {
            Text(x,y+10,720,38,T("Zonenauswahl    /    ","Zone selection    /    ")+(Campaign!=null?Place(Campaign.Location):T("Flusstal","River Valley")),24,Paper);
            if(World.Defeats>0) Text(x,y+44,720,26,T("Niederlagen   ","Defeats   ")+World.Defeats+
                T("     ·     Zuletzt   ","     ·     Last   ")+L.difficulties[(int)World.LastDifficulty]+
                "   /   "+L.personalities[(int)World.LastProfile]+"   /   "+World.LastDefeatTick/rules.tickHz+" s",16,Amber);
            Text(x,y+75,720,28,L.ui.difficulty,17,Mint);
            Text(x,y+180,720,28,L.ui.personality,17,Mint);
            for(int i=0;i<4;i++)
            {
                if(Button(x+16+173*i,y+111,168,L.difficulties[i],(int)level==i)) level=(DifficultyLevel)i;
                if(Button(x+16+173*i,y+216,168,L.personalities[i],(int)profile==i)) profile=(AiPersonality)i;
            }
            Text(x,y+285,720,34,T("Baue eine Werkstatt und bilde Truppen in der Kaserne aus.",
                "Build a workshop and train troops at the barracks."),18,Paper);
            Text(x,y+319,720,34,T("Verteidige dein Lager und erobere die gegnerische Siedlung.",
                "Defend your store and capture the enemy settlement."),18,Paper);
            Text(x,y+373,720,30,T("WASD   Gehen     ·     Maus   Blick     ·     Tab   Siedlung",
                "WASD   Walk     ·     Mouse   Look     ·     Tab   Settlement"),17,Mint);
            if(!loadError && Button(x+16,y+434,688,(characterMode && Campaign==null?T("Figur gestalten","Create leader"):L.ui.startZone)+"     /     Enter",true)) Begin();
            if(Button(x+16,y+510,campaignMode && !allianceMode?245:500,T("Beenden","Exit"))) Application.Quit();
            if(loadError) Text(x,y+434,720,42,T("Spielstand nicht lesbar. Dateien bleiben erhalten.","Cannot read save. Files preserved."),17,Amber);
        }

        void Camp(float x,float y)
        {
            Text(x,y+68,720,30,T("Freier Bestand    /    Unterwegs","Available    /    In transit"),17,Mint);
            for(int i=0;i<4;i++)
                Text(x+i*180,y+104,180,35,L.resources[i]+"   "+World.Camp.Free(i)+" / "+World.Camp.Incoming[i],17,Paper);
            if(Zone.NileSources)
            {
                for(int i=4;i<6;i++)
                    Text(x+(i-4)*360,y+139,360,30,L.resources[i]+"   "+World.Camp.Free(i)+" / "+World.Camp.Incoming[i],17,Mint);
                Text(x,y+170,720,32,T("Guss    /    1 Holz + 2 Kupfer + 1 Zinn pro Werkzeug","Casting    /    1 wood + 2 copper + 1 tin per tool"),16,Amber);
            }
            else if(Zone.Trails!=null)
            {
                FoodBreakdown(x,y+135,240,true);
                Text(x,y+166,720,30,T("Werkstatt    ·    1 Holz + 1 Stein pro Werkzeug     /     Gefertigt  ",
                    "Workshop    ·    1 wood + 1 stone per tool     /     Made  ")+World.Camp.ProducedTools,17,Amber);
            }
            else Text(x,y+155,720,34,T("Werkstatt    ·    1 Holz + 1 Stein pro Werkzeug     /     Gefertigt  ",
                "Workshop    ·    1 wood + 1 stone per tool     /     Made  ")+World.Camp.ProducedTools,18,Amber);
            var c=Zone.CivilianById(worker);
            int count=Zone.ActiveCivilianCount(Own);
            Text(x,y+208,720,34,Zone.Trails!=null?Population():L.ui.people+"   "+count+" / "+rules.populationLimit+"     ·     "+L.buildings[3]+"   +"+rules.perHome+
                "     /     "+T("Sammelpriorität","Gathering priority"),17,Mint);
            int index=0;
            workPage=Mathf.Clamp(workPage,0,Mathf.Max(0,(count-1)/10));
            int first=workPage*10;
            if(first>0 && Button(x+16,y+248,40,"<")) workPage--;
            if(first+10<count && Button(x+662,y+248,40,">")) workPage++;
            foreach(var person in Zone.Civilians)
                if(person.Owner==Own && person.CanWork)
                {
                    int slot=index++-first;
                    if(slot<0 || slot>=10) continue;
                    float width=(count>10?598f:690f)/Mathf.Min(count,10);
                    if(Button(x+(count>10?62:16)+width*slot,y+248,width-4,"#"+person.Id,worker==person.Id)) worker=person.Id;
                }
            if(c!=null)
            {
                int options=Zone.NileSources?6:4;
                float step=692f/options;
                for(int i=0;i<options;i++)
                {
                    int resource=i==0?-1:ZoneSimulation.GatherResource(i-1);
                    if(Button(x+16+step*i,y+306,step-5,i==0?T("Auto","Auto"):L.resources[resource],c.PreferredResource==resource))
                        Send(new ZoneCommand{Kind=ZoneCommandKind.AssignWorker,EntityId=c.Id,ResourceIndex=resource});
                }
                string[] jobs=English?new[]{"Idle","Walking","Gathering","Delivering","Picking up","Supplying","Crafting","Returning","Fleeing","Gone"}:
                    new[]{"Bereit","Unterwegs","Sammelt","Liefert","Holt Waren","Versorgt","Fertigt","Rückweg","Flieht","Fort"};
                string detail=c.IsCasting?T("Bronzeguss","Bronze casting"):c.Item>=0?L.resources[c.Item]:"";
                string status=Zone.Trails==null?"#"+worker+"    /    "+jobs[(int)c.Task]+(detail==""?"":"    ·    "+detail):
                    World.Person(worker).Name+"    /    "+ResidentStatus(c)+T("    ·    Ladung   ","    ·    Carrying   ")+LoadName(c);
                Text(x,y+358,720,32,status,17,Paper);
            }
            else Text(x,y+306,720,42,T("Wähle einen Bewohner aus.","Choose a worker."),17,Paper);
            if(Zone.Trails!=null && Button(x+16,y+392,688,T("I    Nahrung und Fundorte","I    Food and sources")))
                Open(Page.Food);
            float saveY=y+(Zone.Trails==null?428:444);
            if(Button(x+16,saveY,337,T("Speichern","Save"))) { SaveGame(); if(!writeError) Say(T("Gespeichert","Saved")); }
            if(Button(x+365,saveY,337,T("Speichern und beenden","Save and exit"))) { SaveGame(); if(!writeError) Application.Quit(); }
        }

        void Army(float x,float y)
        {
            for(int i=0;i<2;i++)
                if(Button(x+16,y+76+i*51,688,L.units[i]+"     /  "+Cost(rules.UnitFor((UnitKind)i).cost))) Train((UnitKind)i);
            string status=T("Ausbildung","Training")+"   "+Zone.TrainingFighterCount(Own)+"     /     "+L.ui.army+"   "+selected.Count+" / "+Zone.ActiveFighterCount(Own);
            Text(x,y+184,720,32,status,17,Mint);
            if(Button(x+16,y+230,337,"Q    "+L.ui.selectAllArmy)) All();
            if(Button(x+365,y+230,337,T("Auswahl aufheben","Clear selection"))) selected.Clear();
            for(int i=0;i<4;i++)
            {
                bool active=false;
                foreach(var id in selected) if((int)Zone.FighterById(id).Formation==i) active=true;
                if(Button(x+16+i*173,y+289,168,(i+1)+"    "+L.formations[i],active)) Order(ZoneCommandKind.SetFormation,formation:(FormationType)i);
            }
            if(Button(x+16,y+350,337,"H    "+L.ui.defend)) Order(ZoneCommandKind.DefendPosition,Zone.Lane(World.Cell));
            if(Button(x+365,y+350,337,"R    "+L.ui.retreat)) Order(ZoneCommandKind.RetreatUnits);
            Text(x,y+410,720,32,T("E   Einzeln auswählen     ·     Rechtsklick   Marsch oder Angriff",
                "E   Select individually     ·     Right click   Move or attack"),17,Paper);
            if(rules.Metalwork!=null) Text(x,y+443,720,32,L.units[1]+"   /   "+L.techNames[3],16,Mint);
            else Text(x,y+443,720,32,T("Leertaste   Bei mir sammeln     ·     Wurfkämpfer brauchen Wurftaktik",
                "Space   Rally here     ·     Ranged units require spear tactics"),16,Mint);
        }

        void Panel()
        {
            float x=W*.5f-360,y=H*.5f-285;
            Box(x,y,720,570,Ink,16);
            if(page==Page.Start) Options(x,y);
            else if(page==Page.Food) FoodPanel(x,y);
            else if(page==Page.Result)
            {
                bool won=Zone.Outcome==ZoneOutcome.Victory;
                Text(x,y+98,720,68,won?(allianceMode && !board.won?T("Talabschnitt gesichert","District secured"):L.ui.victory):T("Der Anführer ist gefallen","The leader has fallen"),30,Amber);
                Text(x,y+174,720,45,won?T("Die gegnerische Siedlung ist erobert.","The enemy settlement has fallen."):
                    T("Ohne Erben beginnt nur diese Zone neu.","Without an heir, only this zone restarts."),18,Paper);
                if(!won && Campaign!=null) ChooseRetryCulture(x,y);
                else Text(x,y+252,720,40,L.resources[3]+"   "+World.Camp.ProducedTools+"    /    "+L.ui.research+"   "+World.Camp.Research.CompletedCount,19,Mint);
                if(won && Button(x+16,y+319,688,T("Hier weiterspielen","Stay here"),true)) Open(Page.Field);
                if(!won && Button(x+16,y+382,688,T("Zone neu beginnen","Restart zone"),true)) Begin();
                if(won && Campaign!=null && Button(x+16,y+382,688,T("Familie und Aufbruch","Family and departure"))) Open(Page.Family);
                if(won && Campaign==null && Button(x+16,y+382,688,T("Zur Zonenauswahl","Return to zone selection")))
                {
                    SaveGame();
                    if(!writeError) Open(Page.Start);
                }
                if(Button(x+16,y+510,campaignMode && !allianceMode?245:500,T("Beenden","Exit"))) Application.Quit();
            }
            else
            {
                string[] titles={L.ui.overview,L.ui.build,L.ui.research,World.Peaceful?L.ui.victory:L.ui.military};
                for(int i=0;i<4;i++)
                {
                    Page tab=Page.Camp+i;
                    if(Button(x+16+173*i,y+16,168,titles[i],tab==page)) Open(World.Peaceful && tab==Page.Army?Page.Result:tab);
                }
                if(page==Page.Camp) Camp(x,y);
                else if(page==Page.Army) Army(x,y);
                else
                {
                    string stock="";
                    for(int i=0;i<4;i++) stock+="    "+L.resources[i]+"   "+World.Camp.Free(i);
                    Text(x,y+72,720,35,stock,17,Mint);
                    if(page==Page.Build)
                    {
                        for(int i=0;i<plans.Length;i++)
                        {
                            var kind=plans[i];
                            string label=(i+1)+"    "+L.buildings[(int)kind]+"    /  "+Cost(rules.BuildingCost(kind));
                            if(Button(x+16,y+122+i*55,688,label)) Choose(i);
                        }
                        Text(x,y+407,720,31,T("Bauplatz anvisieren. Grün bedeutet baubar.",
                            "Aim at a plot. Green means you can build."),17,Paper);
                        Text(x,y+438,720,31,Zone.Trails!=null?
                            T("Linksklick zum Setzen. Vor Ort E zum Mitbauen halten.","Left click to place. Hold E on site to help build."):
                            T("Mit Linksklick bauen, mit Rechtsklick abbrechen.","Left click to build, right click to cancel."),17,Mint);
                    }
                    else
                    {
                        var r=World.Camp.Research;
                        for(int i=0;i<rules.techs.Length;i++)
                        {
                            var tech=rules.techs[i];
                            bool done=r.IsCompleted(tech.id),active=r.ActiveTechId==tech.id;
                            string state=done?L.ui.done:active?r.ActiveProgressTicks+" / "+r.ActiveRequiredTicks:Cost(tech.cost);
                            string label=L.techNames[i]+(tech.isKeyTech?" *":"")+"    /    "+state;
                            if(Button(x+16,y+126+i*63,688,label,active) && !done && !active)
                                Send(new ZoneCommand{Kind=ZoneCommandKind.StartResearch,TechId=tech.id});
                        }
                        if(rules.Metalwork!=null) Paragraph(x+22,y+374,676,105,English?rules.Metalwork.hintEn:rules.Metalwork.hintDe,Mint);
                        else
                        {
                            Text(x,y+391,720,31,"*   "+L.ui.keyTech+"     ·     "+L.techNames[0]+"   >   "+L.techNames[1]+"   >   "+L.techNames[3],17,Mint);
                            Text(x,y+426,720,31,L.techNames[0]+"   >   "+L.techNames[2],17,Paper);
                        }
                    }
                }
                if(Button(x+16,y+510,campaignMode && !allianceMode?245:500,T("Zurück ins Tal","Return to valley")+"     /     Tab")) Open(Page.Field);
            }
            if(campaignMode && !allianceMode && !loadError)
            {
                if(Button(x+268,y+510,39,"−")) selectedSlot=selectedSlot==1?99:selectedSlot-1;
                if(Button(x+313,y+510,157,selectedSlot==currentSlot?
                    T("Aktiv ","Active ")+currentSlot:T("Lade Platz ","Load slot ")+selectedSlot)) SwitchSlot(selectedSlot);
                if(Button(x+476,y+510,40,"+")) selectedSlot=selectedSlot%99+1;
            }
            if(Button(x+528,y+510,176,"L    "+L.languageButton)) { English=!English; noticeUntil=0; }
        }

        void OnGUI()
        {
            if(view==null || Suspended) return;
            if(textStyle==null) textStyle=new GUIStyle(GUI.skin.label){padding=new RectOffset(),clipping=TextClipping.Clip};
            var old=GUI.matrix;
            GUI.matrix=Matrix4x4.Scale(new Vector3(Scale,Scale,1));
            if(page==Page.Pass || Campaign?.Visiting==true) PassPanel();
            else if(page==Page.Lobby || page==Page.Team) AlliancePanel();
            else if(page==Page.Creator) CreatorPanel();
            else if(page==Page.Village) VillagePanel();
            else if(page==Page.Routine) RoutinePanel();
            else if(page>=Page.Family) CampaignPanel();
            else if(PanelOpen) Panel(); else FieldHud();
            if(page==Page.Field && !allianceMode && Campaign?.HasPass==true) PassHint();
            if(writeError || Time.unscaledTime<noticeUntil)
            {
                float y=PanelOpen?H*.5f+299:H-164;
                Box(W*.5f-290,y,580,40,Ink);
                Text(W*.5f-290,y,580,40,writeError?T("Speichern fehlgeschlagen","Save failed"):notice,18,Amber);
            }
            GUI.matrix=old;
        }
    }
}
