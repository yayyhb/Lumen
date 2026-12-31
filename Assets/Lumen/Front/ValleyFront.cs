using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Lumen.Simulation;
using Lumen.Persistence;
using Lumen.Networking;
using Lumen.Campaign;
using static Lumen.FrontView;

namespace Lumen
{
    public sealed partial class ValleyFront : MonoBehaviour
    {
        const FactionId Own=FactionId.Player;
        enum Page { Start, Field, Camp, Build, Tech, Army, Result, Creator, Village, Routine, Food, Family, Travel, Film, Legacy, Tree, Lobby, Team, Pass }
        [SerializeField] bool campaignMode;
        [SerializeField] bool riverCrossing;
        public Dynasty Campaign { get; private set; }
        DynastySave dynastySave;
        CampaignCatalog catalog;
        ZoneRules stone;
        [SerializeField] bool characterMode;
        enum Aim { None, Deposit, Worker, Fighter, Building }
        Page page;
        Aim aim;
        int target,worker=-1,site=-1;
        readonly HashSet<int> selected=new HashSet<int>();
        public FrontRun World {get; private set;}
        public bool English {get; private set;}
        public bool Suspended => unfocused || background;
        public bool PanelOpen => page!=Page.Field;
        public ISaveStorage StorageOverride {get; private set;}
        ZoneSimulation Zone => World.Zone;
        ZoneRules rules;
        FrontView view;
        FrontSave save;
        Camera eye;
        Vector3 last;
        BuildingKind preview;
        DifficultyLevel level;
        AiPersonality profile;
        float heading,pitch,accumulator,noticeUntil;
        string notice;
        bool unfocused,background,loadError,writeError,started,skipFrame;
        int skipLook;

        public static ZoneRules LoadRules(bool people=false)
        {
            var data=JsonUtility.FromJson<ZoneRules>(Resources.Load<TextAsset>("StoneAgeM2").text);
            data.contentVersion+=people?"-pc3-1":"-pc2-1";
            return data;
        }

        public static ZoneRules CrossingRules()
        {
            var data=LoadRules(true);
            data.RiverCrossing=true;
            data.contentVersion+="-"+RiverMap.Version;
            return data;
        }

        void Start()
        {
            eye=Camera.main;
            eye.fieldOfView=66;
            eye.nearClipPlane=.04f;
            eye.farClipPlane=210;
            eye.clearFlags=CameraClearFlags.SolidColor;
            eye.backgroundColor=new Color32(123,196,211,255);
            rules=riverCrossing?CrossingRules():LoadRules(characterMode);
            LoadText();
            if(Application.isBatchMode) StorageOverride=new InMemorySaveStorage();
            if(allianceMode) { InitAlliance(); return; }
            save=new FrontSave(Application.persistentDataPath,StorageOverride ?? new FileSaveStorage(),new UnityJsonSerializer(),rules,characterMode);
            try
            {
                FrontSnapshot state;
                FrontRun old;
                if(campaignMode)
                {
                    stone=rules;
                    catalog=ReadCatalog();
                    dynastySave=new DynastySave(Application.persistentDataPath,StorageOverride ?? new FileSaveStorage(),
                        new UnityJsonSerializer(),catalog,stone);
                    Campaign=dynastySave.Load(out var data);
                    old=Campaign?.ViewWorld;
                    state=data==null?null:new FrontSnapshot{heading=data.heading,pitch=data.pitch,english=data.english};
                }
                else old=save.Load(out state);
                if(old!=null)
                {
                    English=state.english;
                    Present(old,state.heading,state.pitch,true);
                    return;
                }
            }
            catch(Exception e) { loadError=true; Debug.LogWarning("Valley load: "+e.Message); }
            Present(new FrontRun(rules,level,profile),32,9,false);
            if(riverCrossing && Application.isBatchMode && Array.IndexOf(Environment.GetCommandLineArgs(),"-lumenVillageCheck")>=0)
                StartCoroutine(CheckVillagePanel());
        }

        void Present(FrontRun run,float yaw,float tilt,bool live)
        {
            view?.Dispose();
            foodWaypoint=-1;
            World=run;
            rules=Zone.Rules;
            level=Zone.Difficulty;
            profile=Zone.EnemyPersonality;
            started=live;
            heading=yaw;
            pitch=tilt;
            selected.Clear();
            visitor=-1;
            site=worker=-1;
            preview=BuildingKind.None;
            last=Feet(World);
            noticeUntil=accumulator=0;
            held.Clear();
            view=new FrontView(transform,eye,World,Campaign?.Region==1);
            view.SetDetail(richDetail);
            if(Campaign!=null) ResetCampaignPanel();
            Open(!live || Zone.Outcome==ZoneOutcome.Defeat?Page.Start:Campaign?.HasPass==true && Campaign.Region==1?Page.Field:World.Ended || World.Peaceful?Page.Result:Page.Field);
            if(Campaign?.ShowFilm==true && !World.Ended) Open(Page.Film);
            Sync();
        }

        int currentSlot=1,selectedSlot=2;

        // Slot 1 retains the original directory. Never replace a running game on failed load.
        void SwitchSlot(int number)
        {
            if(!campaignMode || allianceMode || loadError || number<1 || number>99 || number==currentSlot) return;
            if(started && !Write(World,heading,pitch)) return;
            string root=Application.persistentDataPath;
            if(number!=1) root=System.IO.Path.Combine(root,"Valley-"+number);
            var target=new DynastySave(root,StorageOverride ?? new FileSaveStorage(),new UnityJsonSerializer(),catalog,stone);
            Dynasty game;
            DynastySnapshot data;
            try { game=target.Load(out data); }
            catch(Exception e)
            {
                Debug.LogWarning("Valley slot: "+e.Message);
                Say(T("Spielstand nicht lesbar.","Cannot read save."));
                return;
            }
            selectedSlot=currentSlot;
            currentSlot=number;
            dynastySave=target;
            Campaign=game;
            if(game==null)
            {
                rules=stone;
                LoadText();
                Present(new FrontRun(stone,level,profile),32,9,false);
            }
            else
            {
                English=data.english;
                Present(game.ViewWorld,data.heading,data.pitch,true);
            }
        }

        void Begin()
        {
            if(allianceMode) return;
            if(loadError || (page!=Page.Start && World.Health!=0)) return;
            if(Campaign!=null && World.Ended) { RestartZone(); return; }
            if(characterMode && World.Health!=0) { StartCreator(); return; }
            var fresh=World.Ended || World.Peaceful?World.Next(level,profile):new FrontRun(rules,level,profile);
            if(Write(fresh,32,9)) Present(fresh,32,9,true);
        }

        bool Write(FrontRun run,float yaw,float tilt)
        {
            try
            {
                if(campaignMode)
                {
                    var game=Campaign ?? new Dynasty(catalog,stone,run);
                    dynastySave.Write(game,yaw,tilt,English);
                    Campaign=game;
                }
                else save.Write(run,yaw,tilt,English);
                writeError=false;
            }
            catch(Exception e) { writeError=true; Debug.LogWarning("Valley save: "+e.Message); }
            return !writeError;
        }

        void SaveGame()
        {
            if(allianceMode) { SaveAlliance(); return; }
            if(started) Write(World,heading,pitch);
        }
        void OnApplicationQuit() => SaveGame();
        void OnDestroy() { CloseAlliance(); EndStudio(); view?.Dispose(); CursorMode(false); }
        void CursorMode(bool locked)
        {
            skipLook=2;
            if(Application.isBatchMode) return;
            Cursor.lockState=locked?CursorLockMode.Locked:CursorLockMode.None;
            Cursor.visible=!locked;
        }
        void FocusTransition(bool old)
        {
            if(view==null || old==Suspended) return;
            if(Suspended) SaveGame();
            CursorMode(!Suspended && !PanelOpen);
            skipFrame=true;
        }
        void OnApplicationFocus(bool focus) { bool old=Suspended; unfocused=!focus; FocusTransition(old); }
        void OnApplicationPause(bool paused) { bool old=Suspended; background=paused; FocusTransition(old); }

        bool roadMode;
        int RoadX=>Mathf.RoundToInt(300*Mathf.Sin(heading*Mathf.Deg2Rad));
        int RoadZ=>Mathf.RoundToInt(300*Mathf.Cos(heading*Mathf.Deg2Rad));

        void Open(Page next)
        {
            roadMode=false;
            StopNaming();
            page=next;
            preview=BuildingKind.None;
            site=-1;
            CursorMode(!Suspended && !PanelOpen);
        }

        void Say(string text) { notice=text; noticeUntil=Time.unscaledTime+2.2f; }
        bool Report(ZoneResult result)
        {
            Say(L.errors[(int)result]);
            return result==ZoneResult.Ok;
        }
        bool Send(ZoneCommand cmd) => Report(allianceMode?Submit(new AllianceOrder{kind=Intent.Order,command=cmd}):World.Command(cmd));

        void All()
        {
            selected.Clear();
            foreach(var u in Zone.Fighters)
                if(u.Owner==Own && u.State==UnitState.Active) selected.Add(u.Id);
        }

        void Order(ZoneCommandKind kind,int cell=-1,int id=-1,FormationType formation=0)
        {
            if(selected.Count==0) { Say(T("Erst Truppen auswählen","Select troops first")); return; }
            var ids=new int[selected.Count];
            selected.CopyTo(ids);
            Array.Sort(ids);
            if(Send(new ZoneCommand{Kind=kind,UnitIds=ids,Cell=cell,EntityId=id,Formation=formation}))
                view.Waypoint(cell);
        }

        void Train(UnitKind kind)
        {
            bool busy=false,building=false;
            foreach(var b in Zone.Buildings)
                if(b.Owner==Own && b.Kind==BuildingKind.Barracks)
                {
                    if(b.UnderConstruction) { building=true; continue; }
                    if(b.IsTraining) { busy=true; continue; }
                    Send(new ZoneCommand{Kind=ZoneCommandKind.TrainUnit,UnitKind=kind,EntityId=b.Id});
                    return;
                }
            Say(busy?T("Ausbildung läuft","Training underway"):
                building?T("Kaserne noch im Bau","Barracks under construction"):T("Erst eine Kaserne bauen","Build a barracks first"));
        }

        void Interact()
        {
            if(Zone.Trails!=null && World.GatherLeft>0)
            {
                World.CancelGather();
                noticeUntil=0;
                return;
            }
            if(AimedSite()!=null && World.GatherLeft==0) return;
            if(Campaign!=null && PickUpParcel()) return;
            if(World.GatherLeft>0) { if(allianceMode) Issue(Intent.Cancel); else World.CancelGather(); return; }
            if(aim==Aim.Fighter)
            {
                if(Zone.FighterById(target).Owner!=Own) return;
                if(!selected.Add(target)) selected.Remove(target);
            }
            if(aim==Aim.Worker && Zone.CivilianById(target).Owner==Own)
            {
                if(Zone.CivilianById(target).Dependent) { Open(Page.Routine); return; }
                worker=target;
                Open(Page.Camp);
            }
            if(aim==Aim.Deposit)
            {
                var result=allianceMode?Issue(Intent.Gather,target):World.Collect(target);
                if(Zone.Trails!=null && result==ZoneResult.Ok) noticeUntil=0;
                else Report(result);
            }
            if(aim==Aim.Building)
            {
                var b=Zone.BuildingAt(target);
                if(b.Owner!=Own) return;
                if(b.Kind==BuildingKind.Store && World.Load>=0) Report(allianceMode?Issue(Intent.Deliver,target):World.Deposit(target));
                else Open(b.Kind==BuildingKind.Barracks && !World.Peaceful?Page.Army:Page.Camp);
            }
        }

        Ray Sight => new Ray(eye.transform.position,eye.transform.forward);
        Vector3 Point(int cell)=>view.Point(cell);

        int Ground()
        {
            var r=Sight;
            var pos=r.GetPoint(r.direction.y<-.01f?Mathf.Min(16,-r.origin.y/r.direction.y):16);
            if(Zone.Trails!=null)
            {
                for(int n=1;n<=64;n++)
                {
                    pos=r.GetPoint(n*.25f);
                    if(pos.y<=RiverLandscape.Height(pos.x,pos.z,Zone.Valley)) break;
                }
            }
            return Zone.Lane(ZoneSimulation.Id(
                Mathf.Clamp(Mathf.RoundToInt(pos.x/3)+12,0,24),Mathf.Clamp(Mathf.RoundToInt(pos.z/3)+7+Zone.Valley.Offset,0,Zone.MapHeight-1)));
        }

        int Plot()
        {
            var r=Sight;
            float best=.88f;
            int choice=-1;
            for(int z=1;z<Zone.MapHeight;z+=2)
            for(int x=1;x<ZoneSimulation.Width;x+=2)
            {
                int cell=ZoneSimulation.Id(x,z);
                if(!Zone.IsLandPlot(cell)) continue;
                var delta=Point(cell)-Feet(World);
                if(delta.sqrMagnitude>110.25f || delta.sqrMagnitude<4.9f || !World.Visible(cell)) continue;
                float score=Vector3.Dot((Point(cell)-r.origin).normalized,r.direction);
                if(!Zone.IsPlotFree(cell)) score-=.04f;
                if(score>best) { best=score; choice=cell; }
            }
            return choice;
        }

        void AimAt()
        {
            aim=Aim.None;
            target=-1;
            var ray=Sight;
            float closest=24;
            void Hit(Aim kind,int id,Vector3 feet,float width,float height)
            {
                var box=new Bounds(feet+Vector3.up*(height*.5f),new Vector3(width,height,width));
                if(box.IntersectRay(ray,out float d) && d<closest)
                {
                    closest=d;
                    aim=kind;
                    target=id;
                }
            }
            foreach(var b in Zone.Buildings)
                if(World.Visible(b.Cell)) Hit(Aim.Building,b.Cell,Point(b.Cell),2.85f,
                    Zone.Trails!=null && b.IsOutpost?4.7f:2.7f);
            foreach(var d in Zone.Deposits)
                if((d.Remaining>0 || Zone.Trails!=null && d.ResourceIndex==2) && World.Visible(d.Cell))
                {
                    bool food=Zone.Trails!=null && d.ResourceIndex==2;
                    Hit(Aim.Deposit,d.Cell,Point(d.Cell),2.8f,food?1.86f:1.55f);
                    if(food && Zone.FoodAt(d.Cell)==FoodKind.Fish)
                        Hit(Aim.Deposit,d.Cell,view.FishingPoint(d.Cell)-Vector3.up*.29f,3.3f,.96f);
                }
            foreach(var cell in Zone.Rocks) Hit(Aim.None,-1,Point(cell),2.65f,1.27f);
            foreach(var c in Zone.Civilians)
                if(c.IsActive && World.Visible(c.Cell)) Hit(Aim.Worker,c.Id,view.ActorPoint(c.Id),.85f,
                    (Zone.ActivityOf(c)==VillageActivity.Resting?1.19f:1.78f)*(c.Dependent?.62f:1f));
            foreach(var u in Zone.Fighters)
                if(u.State==UnitState.Active && World.Visible(u.Cell)) Hit(Aim.Fighter,u.Id,view.ActorPoint(u.Id),.9f,1.9f);
        }

        void Sync()
        {
            float t=accumulator/rules.TickDuration;
            eye.transform.SetPositionAndRotation(Vector3.Lerp(last,Feet(World),t)+Vector3.up*1.63f,Quaternion.Euler(pitch,heading,0));
            site=preview==BuildingKind.None?-1:Plot();
            view.Sync(t,preview,site,site>=0 && World.CheckSite(preview,site)==ZoneResult.Ok,selected,worker);
            if(Zone.Trails!=null) view.RoadPreview(roadMode,RoadX,RoadZ);
            if(Campaign!=null) view.SyncFamily(Campaign);
            if(Campaign?.HasPass==true && !allianceMode) view.SyncPass();
            AimAt();
        }

        bool richDetail=true;
        readonly HashSet<Key> held=new HashSet<Key>();
        bool downLeft,downRight;
        static bool Edge(UnityEngine.InputSystem.Controls.ButtonControl button,ref bool down)
        {
            bool tap=button!=null && !down && (button.isPressed || button.wasPressedThisFrame);
            down=button!=null && button.isPressed;
            return tap;
        }
        void Update()
        {
            if(allianceMode) PumpAlliance(Time.unscaledDeltaTime);
            InputFrame(fishingProbe?rules.TickDuration:Time.unscaledDeltaTime);
        }
        void InputFrame(float dt)
        {
            if(view==null || Suspended) return;
            var k=Keyboard.current;
            var mouse=Mouse.current;
            bool Press(Key key)
            {
                bool was=held.Contains(key);
                bool hit=Edge(k?[key],ref was);
                if(was) held.Add(key); else held.Remove(key);
                return hit;
            }
            bool left=Edge(mouse?.leftButton,ref downLeft),right=Edge(mouse?.rightButton,ref downRight);
            if(skipFrame) { skipFrame=false; return; }
            if(page==Page.Creator)
            {
                studio.Position();
                if(Press(Key.Escape)) BackFromCreator();
                else if(Press(Key.Enter)) LaunchPeople();
                else if(Press(Key.Backspace)) Erase();
                else if(Press(Key.Tab)) SelectSection((section+1)%3);
                return;
            }
            bool naming=editing==3;
            if(naming)
            {
                if(Press(Key.Backspace)) Erase();
                if(Press(Key.Enter) | Press(Key.Escape)) StopNaming();
            }
            if(!naming && Press(Key.L)) { English=!English; noticeUntil=0; }
            if(page==Page.Field && Zone.Trails!=null && Press(Key.F8))
            {
                richDetail=!richDetail;
                view.SetDetail(richDetail);
                Say(richDetail?T("Naturdetails hoch","High foliage detail"):T("Naturdetails niedrig","Low foliage detail"));
            }
            if(allianceMode)
            {
                if(page==Page.Lobby || board==null || board.failed>=0) return;
                if(!naming && page!=Page.Film && Press(Key.V)) Open(page==Page.Team?Page.Field:Page.Team);
            }
            if(page==Page.Start) { if(Press(Key.Enter)) Begin(); return; }
            if(World.Ended) return;
            bool won=World.Peaceful;
            bool visiting=Campaign?.Visiting==true;
            int clock=Campaign?.Road.Clock??0;
            if(visiting)
            {
                if(Press(Key.Tab) | Press(Key.J) | Press(Key.Escape)) Open(PanelOpen?Page.Field:Page.Legacy);
            }
            else
            {
            if(!naming && page==Page.Field && Campaign?.CanReplay==true && Press(Key.C)) { ReplayChronicle(); return; }
            if(!naming && Campaign!=null && Press(Key.J) && page!=Page.Film) Open(page==Page.Family?Page.Field:Page.Family);
            if(!naming && Campaign!=null && Press(Key.K) && page!=Page.Film)
            {
                if(page==Page.Tree) Open(Page.Field);
                else ShowTree();
            }
            if(page==Page.Film)
            {
                if(Press(Key.Escape) || Press(Key.Enter)) EndFilm();
            }
            else if(!naming && page!=Page.Result)
            {
                if(Press(Key.Tab) | Press(Key.Escape)) Open(PanelOpen || roadMode || preview!=BuildingKind.None?Page.Field:Page.Camp);
                else if(Press(Key.B)) Open(page==Page.Build?Page.Field:Page.Build);
                else if(Zone.Trails!=null && Press(Key.N)) Open(page==Page.Routine?Page.Field:Page.Routine);
                else if(Zone.Trails!=null && Press(Key.I)) Open(page==Page.Food?Page.Field:Page.Food);
                else if(Press(Key.T)) Open(page==Page.Tech?Page.Field:Page.Tech);
                else if(Press(Key.G)) Open(World.Peaceful?Page.Result:page==Page.Army?Page.Field:Page.Army);
                else if(characterMode && Press(Key.F))
                {
                    if(page==Page.Village) Open(Page.Field);
                    else
                    {
                        if(aim==Aim.Worker && World.Person(target).Id>0) visitor=target;
                        else if(World.Companion>0) visitor=World.Companion;
                        Open(Page.Village);
                    }
                }
            }
            }
            int digit=-1;
            for(int i=0;i<5;i++) if(Press(Key.Digit1+i)) digit=i;
            if(page==Page.Build && digit>=0) Choose(digit);
            int x=0,z=0;
            if(!PanelOpen && skipLook==0)
            {
                Vector2 delta=mouse?.delta.ReadValue() ?? Vector2.zero;
                heading=Mathf.Repeat(heading+delta.x*.115f,360);
                pitch=Mathf.Clamp(pitch-delta.y*.115f,-80,80);
                int Axis(Key a,Key b) => (k?[a].isPressed==true?1:0)-(k?[b].isPressed==true?1:0);
                Vector3 move=Quaternion.Euler(0,heading,0)*new Vector3(Axis(Key.D,Key.A),0,Axis(Key.W,Key.S)).normalized;
                x=Mathf.RoundToInt(move.x*100);
                z=Mathf.RoundToInt(move.z*100);
            }
            if(skipLook>0) { skipLook--; left=right=false; }
            int before=Zone.Tick,hp=World.Health,previousItem=World.GatherItem;
            int firstEvent=Zone.Events.Count;
            int assist=!visiting && !PanelOpen && skipLook==0 && !roadMode && preview==BuildingKind.None &&
                k?.eKey.isPressed==true && !left && !right?(World.CanHelpPioneer?-2:AimedSite()?.Id ?? -1):-1;
            if(allianceMode) MoveAlliance(x,z);
            else accumulator+=dt;
            while(!allianceMode && accumulator>=rules.TickDuration && !World.Ended)
            {
                last=Feet(World);
                if(Campaign==null) World.Step(x,z,assist);
                else if(Campaign.Step(x,z,assist))
                {
                    Present(Campaign.World,0,9,true);
                    SaveGame();
                    var handover=Campaign.History[Campaign.History.Count-1];
                    Say(handover.timeJump?World.People.leaderName+T(" ist nun erwachsen und übernimmt."," is now an adult and takes over."):
                        T("Die Führung übernimmt ","Now leading   ")+World.People.leaderName);
                    return;
                }
                accumulator-=rules.TickDuration;
            }
            if(before!=Zone.Tick)
            {
                if(Zone.Trails!=null && previousItem>=0 && World.GatherLeft==0)
                {
                    if(World.Load==previousItem)
                        Say("1 "+CargoLabel(previousItem)+T(" aufgenommen   ·   Am Lager mit E abliefern",
                            " picked up   ·   Press E at the store to deliver"));
                    else if(!World.Ended) Say(T("Arbeit abgebrochen. Vorkommen freigegeben.",
                        "Work interrupted. Resource released."));
                }
                if(Zone.Trails!=null)
                    for(int i=firstEvent;i<Zone.Events.Count;i++)
                    {
                        var e=Zone.Events[i];
                        if(e.Kind=="BuildingCaptured")
                            Say(L.buildings[(int)Zone.BuildingById(e.Value).Kind]+(e.Faction==Own?
                                T(" eingenommen"," captured"):T(" verloren"," lost")));
                        if(e.Kind=="MilitaryVictory" && !World.Peaceful)
                            Say(T("Gegner militärisch besiegt. Übrige Gebäude einnehmen.",
                                "Enemy forces defeated. Capture the remaining buildings."));
                        if(e.Kind=="SectorClaimed" && e.Faction==Own && Zone.Sectors[e.Value].Owner==Own)
                            Say(T("Sektor ","Sector ")+(e.Value+1)+T(" erschlossen. Bau und Abbau möglich.",
                                " opened. Building and gathering available."));
                    }
                if(World.Health<hp) Say(T("Unter Angriff    /    Leben   ","Under attack    /    Health   ")+World.Health);
                selected.RemoveWhere(id=>Zone.FighterById(id)?.State!=UnitState.Active);
                if(Zone.CivilianById(worker)?.IsActive!=true) worker=-1;
                if(characterMode && visitor>0 && Zone.CivilianById(visitor)?.IsActive!=true) visitor=-1;
            }
            bool resolved=World.Ended || (!won && World.Peaceful);
            if(resolved)
            {
                selected.Clear();
                noticeUntil=0;
                Open(Zone.Outcome==ZoneOutcome.Defeat?Page.Start:Page.Result);
            }
            Sync();
            if(resolved || visiting && clock/150!=Campaign.Road.Clock/150 || before/150!=Zone.Tick/150) SaveGame();
            bool use=Press(Key.E),all=Press(Key.Q),defend=Press(Key.H),retreat=Press(Key.R),gather=Press(Key.Space);
            if(PanelOpen || skipLook>0) return;
            if(use && !allianceMode && Campaign?.AtPass==true && preview==BuildingKind.None && !roadMode)
            {
                Open(Page.Pass);
                return;
            }
            if(visiting) return;
            if(Zone.Borders)
            {
                if(Press(Key.U)) view.HighlightBorders=!view.HighlightBorders;
                view.MarkedCell=World.FirstNeutral(FrontierDirection);
                if(view.HighlightBorders && preview==BuildingKind.None && !roadMode)
                {
                    bool single=Press(Key.X);
                    if(single || Press(Key.Y))
                    {
                        if(Report(Zone.SendPioneer(Own,view.MarkedCell,FrontierDirection,single?1:6))) SaveGame();
                        return;
                    }
                }
                if(use && World.CanHelpPioneer) return;
            }
            if(Zone.Trails!=null && Press(Key.P))
            {
                preview=BuildingKind.None;
                roadMode=!roadMode;
                return;
            }
            if(roadMode)
            {
                if(right) roadMode=false;
                else if(left)
                {
                    if(World.BuildRoad(RoadX,RoadZ)==ZoneResult.Ok)
                    {
                        Say(T("3 m Erdweg befestigt","3 m of dirt road completed"));
                        SaveGame();
                    }
                    else Say(RoadHint());
                }
                return;
            }
            if(preview!=BuildingKind.None)
            {
                if(right) Open(Page.Field);
                else if(left && Send(new ZoneCommand{Kind=ZoneCommandKind.Build,Cell=site,BuildingKind=preview}))
                {
                    if(Zone.Trails!=null && Zone.BuildingAt(site)?.UnderConstruction==true)
                    {
                        var area=Zone.Sectors[Zone.SectorAt(site)];
                        Say(area.PendingOutpost!=null?
                            T("Sektor ","Sector ")+(area.Id+1)+T(" und Material reserviert."," and supplies reserved."):
                            T("Baustelle gesetzt. Material im Lager reserviert.","Site marked. Supplies reserved at the store."));
                        SaveGame();
                    }
                    Open(Page.Field);
                }
                return;
            }
            if(use) { Interact(); return; }
            if(World.Peaceful) return;
            if(all) All();
            if(digit>=0 && digit<4) Order(ZoneCommandKind.SetFormation,formation:(FormationType)digit);
            if(defend) Order(ZoneCommandKind.DefendPosition,Ground());
            if(retreat) Order(ZoneCommandKind.RetreatUnits);
            if(gather) Order(ZoneCommandKind.MoveUnits,Zone.Lane(World.Cell));
            bool enemy=aim==Aim.Fighter && Zone.FighterById(target).Owner!=Own;
            if(left && enemy)
            {
                var result=allianceMode?Issue(Intent.Strike,target):World.Strike(target);
                if(result==ZoneResult.BadSite) Say(T("Für den Nahkampf näher herangehen","Move closer for melee"));
                else if(result==ZoneResult.Occupied)
                {
                    if(World.Load>=0) Say(T("Zuerst die Ladung abliefern","Deliver your load first"));
                    else if(World.GatherLeft>0) Say(T("Mit E das Sammeln abbrechen","Press E to stop gathering"));
                }
                else if(result!=ZoneResult.Ok) Report(result);
                else noticeUntil=0;
            }
            if(right)
            {
                if(enemy) Order(ZoneCommandKind.AttackUnit,id:target);
                else if(Zone.IndividualCapture && aim==Aim.Building && Zone.BuildingAt(target).Owner!=Own)
                    Order(ZoneCommandKind.MoveUnits,ZoneSimulation.DoorOf(target));
                else if(aim==Aim.Worker && Zone.CivilianById(target).Owner!=Own) Report(ZoneResult.CivilianProtected);
                else Order(ZoneCommandKind.MoveUnits,Ground());
            }
        }
    }
}
