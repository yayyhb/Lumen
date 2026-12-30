using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;
using Lumen.Simulation;
using Lumen.Campaign;
using Lumen.Networking;
using Lumen.Persistence;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static Lumen.Editor.RiverDynastyTests;

namespace Lumen.Editor
{
    [InitializeOnLoad]
    public static class RiverAllianceTests
    {
        const string Scene="Assets/Scenes/RiverAlliancePC5.unity",Key="Lumen.PC5.Test";
        static ZoneRules rules;
        static CampaignCatalog catalog;
        static void Check(bool ok,string label)
        {
            if(!ok) throw new InvalidOperationException("PC5 FAIL "+label);
        }
        static AllianceOrder Do(Alliance g,int seat,Intent kind,int a=0,int b=0,int c=0)
        {
            var v=g.Board(seat);
            return new AllianceOrder{seat=seat,revision=v.revision,person=g.District(seat).World.LeaderId,
                sequence=v.sequence+1,tick=g.Tick,kind=kind,a=a,b=b,c=c};
        }
        static void Steps(Alliance a,int count) { for(int i=0;i<count;i++) a.Advance(); }
        static Alliance Pair(Dynasty a,Dynasty b)
        {
            var group=new Alliance(a,b);
            group.Connect(1,true);
            return group;
        }

        static AllianceSave Store(InMemorySaveStorage disk)=>
            new AllianceSave("test",disk,new UnityJsonSerializer(),catalog,rules);

        static void CheckTrade()
        {
            var a=new Alliance(Start(),Start(),Start(),Start());
            for(int i=1;i<4;i++) a.Connect(i,true);
            var first=a.District(0).World;
            var fourth=a.District(3).World;
            var recipient=a.District(1).World;
            int n=first.Camp.Stock[0];
            Check(first.People.home==fourth.People.home,"same culture");
            var move=Do(a,3,Intent.Move,100);
            Check(a.Apply(2,move)==ZoneResult.Invalid && a.Apply(3,move)==ZoneResult.Ok,"seat check");
            a.Advance();
            Check(first.X!=fourth.X,"independent walking");
            var order=Do(a,3,Intent.Order);
            order.command=new ZoneCommand{Kind=ZoneCommandKind.StartResearch,TechId="fire"};
            Check(a.Apply(3,order)==ZoneResult.Ok && fourth.Camp.Research.ActiveTechId=="fire" &&
                first.Camp.Free(0)==n,"separate research");
            order=Do(a,0,Intent.Order);
            order.command=new ZoneCommand{Kind=ZoneCommandKind.Build,Actor=FactionId.Enemy};
            Check(a.Apply(0,order)!=ZoneResult.Ok,"wrong army");
            Check(a.Apply(0,Do(a,0,(Intent)CoopAction.Rewind))!=ZoneResult.Ok,"no old Flux");
            var trade=Do(a,0,Intent.Trade,1,0,2);
            Check(a.Apply(0,trade)==ZoneResult.Ok && a.Apply(0,trade)!=ZoneResult.Ok,"duplicate shipment");
            Check(first.Camp.Stock[0]==n-2 && recipient.Camp.Incoming[0]>=2 && recipient.Camp.Stock[0]==n,"reserve");
            Check(a.Apply(0,Do(a,0,Intent.Trade,1,0,int.MaxValue))!=ZoneResult.Ok,"no overdraft");
            var disk=new InMemorySaveStorage();
            string legacy=Path.Combine("test","lumen_pc4.1");
            disk.SetRaw(legacy,"keep");
            var store=Store(disk);
            store.Write(a);
            var b=store.Load();
            Check(!b.Connected(3) && b.District(3).World.X==fourth.X && b.Board(3).sequence==2,"host recovery");
            // A rejoin clears transient movement in both the live and restored sessions.
            a.Connect(3,false);
            a.Connect(3,true);
            b.Connect(3,true);
            Steps(b,19);
            Check(b.Board(1).incoming==2,"not early");
            b.Advance();
            Check(b.Board(1).incoming==0 && b.District(1).World.Camp.ExternalReceived[0]==2,"one delivery");
            Steps(a,20);
            Check(JsonUtility.ToJson(a.Export())==JsonUtility.ToJson(b.Export()),"same state after rejoin");
            var delayed=Do(a,0,Intent.Trade,1,0,1);
            Steps(a,21);
            Check(a.Apply(0,delayed)!=ZoneResult.Ok && a.District(1).World.Camp.ExternalReceived[0]==2,"stale shipment");
            store.Write(b);
            disk.SetRaw(Path.Combine("test","lumen_pc5.0"),"{}");
            Check(store.Load().Tick==1 && disk.ReadAllText(legacy)=="keep","separate backup");
            var packet=AllianceView.For(a,0);
            Check(packet.district.active.zone.factions[1].stock.All(q=>q==0) &&
                packet.district.active.zone.civilians.All(q=>q.owner==0 || first.Visible(q.cell)),"visibility");
            Debug.Log("PC5 PASS 4 seats, ownership, movement, research, single shipment, recovery, visibility, stale and Flux denied");
        }

        static void CheckSuccession()
        {
            var a=Pair(Start(),Encounter(WithHeir(Married())));
            var old=Do(a,1,Intent.Move,100);
            var before=a.District(0).World;
            a.Advance();
            Check(a.District(1).World.People.leaderName=="Eno" && before==a.District(0).World &&
                a.Apply(1,old)!=ZoneResult.Ok && a.Revision==1,"only the affected seat inherits");
            var first=Won(WithHeir(Married()));
            var other=Won(Married());
            var high=first.PrepareTravel(first.Plan(),0,0);
            var high2=other.PrepareTravel(other.Plan(),0,0);
            Steps(Pair(high,high2),12);
            var team=Pair(high,Encounter(high2));
            Check(team.Apply(0,Do(team,0,Intent.Trade,1,0,1))==ZoneResult.Ok,"pending before death");
            team.Advance();
            Check(team.Lost==1 && team.Failed<0,"without heir");
            var prior=JsonUtility.ToJson(team.District(0).Road.Export());
            var stale=Do(team,0,Intent.Gather);
            var disk=new InMemorySaveStorage();
            var store=Store(disk);
            store.Write(team);
            for(int i=0;i<2;i++)
            {
                var confirm=Do(team,i,Intent.Restart);
                confirm.name=RiverScenario.Cortaillod;
                Check(team.Apply(i,confirm)==ZoneResult.Ok,"confirm retry");
            }
            disk.NextFault=WriteFaultMode.FailDuringReplace;
            try { team.Transition(store.Write); Check(false,"retry during failure"); } catch(IOException) { }
            Check(team.Revision==1 && store.Load().Lost==1,"atomic group");
            Check(team.Transition(store.Write) && !team.Transition(store.Write) &&
                  team.Apply(0,stale)!=ZoneResult.Ok,"retry exactly once");
            var back=store.Load();
            Check(back.Revision==2 && back.Tick==team.Tick && back.Board(1).incoming==0 &&
                JsonUtility.ToJson(back.District(0).Road.Export())==prior &&
                back.Export().districts.All(d=>d.active.people.attempt==2 && d.active.zone.tick==0 &&
                    d.active.people.home==RiverScenario.Cortaillod && d.road.settlements.Length==1),"restart both and preserve earlier district");
            Debug.Log("PC5 PASS personal succession, old leader rejected, group restart, interrupted commit and legacy retained");
        }

        static void CheckTravel()
        {
            var a=Pair(Won(WithHeir(Married())),Won(WithHeir(Married())));
            var save=Store(new InMemorySaveStorage());
            for(int region=0;region<2;region++)
            {
                if(region==1) a=Pair(Won(a.District(0)),Won(a.District(1)));
                for(int seat=0;seat<2;seat++)
                {
                    var order=Do(a,seat,Intent.Depart);
                    order.trip=a.District(seat).Plan();
                    order.trip.goods[0]=seat+1;
                    Check(a.Apply(seat,order)==ZoneResult.Ok,"individual manifest");
                    if(seat==0) Check(!a.Transition(save.Write),"no early departure");
                }
                Check(a.Transition(save.Write),"cross together");
                for(int seat=0;seat<2;seat++)
                {
                    var district=a.District(seat);
                    Check(district.Region==region+1 && district.World.Camp.ExternalReceived[0]==seat+1,"separate cargo");
                    var guest=JsonUtility.FromJson<AllianceView>(JsonUtility.ToJson(AllianceView.For(a,seat)));
                    Check(guest.district.active.zone.factions[1].stock.Length==(region==0?4:6) &&
                        guest.district.active.zone.factions[1].stock.All(n=>n==0),"masked inventory by epoch");
                    var read=new Dynasty(catalog,rules,guest.district);
                    Check(read.Region==region+1 && read.Generation==region+1,"filtered arrival snapshot");
                }
            }
            Check(save.Load().District(1).World.People.leaderName=="Eno","heir in Nile");
            Check(a.Apply(1,Do(a,1,Intent.Film))==ZoneResult.Ok && a.District(0).ShowFilm &&
                !a.District(1).ShowFilm && a.Apply(1,Do(a,1,Intent.Film))==ZoneResult.Invalid,
                "transition is personal and dismissed once");
            var copper=Do(a,1,Intent.Trade,0,4,2);
            Check(a.Apply(1,copper)==ZoneResult.Ok && a.Apply(1,copper)==ZoneResult.Invalid &&
                a.Apply(0,Do(a,0,Intent.Trade,1,5,1))==ZoneResult.Ok &&
                a.Apply(1,Do(a,1,Intent.Trade,0,6,1))==ZoneResult.Invalid,"metal exchange");
            Steps(a,9);
            save.Write(a);
            var back=save.Load();
            Check(back.District(0).ShowFilm && !back.District(1).ShowFilm &&
                back.District(1).CanReplay && back.Board(0).incoming==2 && back.Board(1).incoming==1,
                "individual chronicle and reserved cargo on reload");
            Steps(back,11);
            var host=back.District(0).World.Camp;
            var guestCamp=back.District(1).World.Camp;
            Check(host.ExternalReceived[4]==2 && guestCamp.ExternalReceived[5]==1 &&
                back.Board(0).incoming==0 && back.Board(1).incoming==0,"metals delivered once while offline");
            var filtered=JsonUtility.FromJson<AllianceView>(JsonUtility.ToJson(AllianceView.For(back,1)));
            Check(new Dynasty(catalog,rules,filtered.district).World.Camp.ExternalReceived[5]==1,
                "guest restores six resource counters");
            Check(a.Apply(1,Do(a,1,Intent.Order))==ZoneResult.Invalid,"missing command");
            Debug.Log("M6 PC PASS independent chronicle, metal trade, reload, offline delivery and guest view");
            Debug.Log("PC5 PASS joint departure, individual manifests, Nile, visible seat snapshot");
        }

        static void CheckLan()
        {
            string version=Store(new InMemorySaveStorage()).Version;
            using(var host=new AllianceServer(IPAddress.Loopback,0,version,catalog,rules,Start(),2))
            {
                var timer=System.Diagnostics.Stopwatch.StartNew();
                double Now()=>timer.Elapsed.TotalSeconds;
                AllianceClient Guest(string key)=>new AllianceClient(IPAddress.Loopback,host.Port,version,key,
                    new PeopleState{leaderName="Tala",home=RiverScenario.Pfyn,rival=RiverScenario.Pfyn,look=new LeaderLook()},Now());
                void Until(Func<bool> done)
                {
                    double deadline=Now()+5;
                    do { host.Pump(Now()); if(done()) return; Thread.Sleep(3); } while(Now()<deadline);
                    Check(false,"TCP timeout");
                }
                using(var bad=Guest("invalid"))
                {
                    bool refused=false;
                    try { Until(()=>bad.Pump(Now())!=null); } catch(Exception e) when(e is IOException || e is System.Net.Sockets.SocketException) { refused=true; }
                    Check(refused && host.Group==null,"invalid invite");
                }
                string code=host.Key(1);
                using(var client=Guest(code))
                {
                    AllianceView frame=null;
                    Until(()=>(frame=client.Pump(Now()))!=null);
                    Check(frame.board.seat==1 && frame.district.active.people.leaderName=="Tala","identity");
                    Until(()=>{ client.Pump(Now()); return client.ResponseMs>0; });
                    Check(host.ResponseMs(1)>0,"response measured on both ends");
                    client.Submit(Do(host.Group,1,Intent.Trade,0,1,2));
                    Until(()=>client.Pump(Now())?.board.sequence==1);
                }
                Until(()=>!host.Group.Connected(1));
                Steps(host.Group,30);
                using(var resumed=Guest(code))
                {
                    AllianceView frame=null;
                    Until(()=>(frame=resumed.Pump(Now()))!=null);
                    Check(host.Group.District(0).World.Camp.ExternalReceived[1]==2 && frame.board.sequence==1 &&
                        frame.district.active.zone.tick==30 && frame.district.active.people.leaderName=="Tala","TCP rejoin");
                }
            }
            Debug.Log("PC5 PASS loopback TCP, invalid invite, shipment, disconnect, autonomous ticks and same person on rejoin");
            var save=Store(new InMemorySaveStorage());
            var group=new Alliance(Start(),Start(),Start());
            Steps(group,16);
            save.Write(group);
            var loaded=save.Load();
            using(var host=new AllianceServer(IPAddress.Loopback,0,version,catalog,rules,null,3,loaded))
            using(var first=new AllianceClient(IPAddress.Loopback,host.Port,version,host.Key(1),null,0))
            {
                var clock=System.Diagnostics.Stopwatch.StartNew();
                double Now()=>clock.Elapsed.TotalSeconds;
                Check(host.Resuming && host.Group==null && host.Leader(1)==loaded.Board(1).leaders[1],"resume lobby");
                while(first.Total==0 && Now()<3) { first.Pump(Now()); host.Pump(Now()); Thread.Sleep(3); }
                Check(host.Online(1) && host.Group==null && first.Pump(Now())==null && first.Connected==2 &&
                    first.Total==3 && first.WaitingSeat==1,"wait for last seat");
                using(var last=new AllianceClient(IPAddress.Loopback,host.Port,version,host.Key(2),null,Now()))
                {
                    while(host.Group==null && Now()<6)
                    {
                        first.Pump(Now()); last.Pump(Now()); host.Pump(Now()); Thread.Sleep(3);
                    }
                    Check(host.Group==loaded && loaded.Tick==16 && loaded.Connected(1) && loaded.Connected(2) &&
                        !host.Resuming,"all seats resume together");
                    host.Pump(Now()+5);
                    Check(!host.Online(1) && !loaded.Connected(1) && !loaded.Connected(2) &&
                        host.ResponseMs(1)==0,"inactive peers released after timeout");
                    bool timeout=false;
                    try { first.Pump(Now()+7); } catch(IOException) { timeout=true; }
                    Check(timeout,"client timeout");
                }
            }
            Debug.Log("PC5 PASS three-seat lobby, response measurement and simulated timeouts");
        }
        [MenuItem("LUMEN/Test PC-5 Alliance")]
        public static void CheckAll()
        {
            rules=ValleyFront.LoadRules(true);
            catalog=ValleyFront.ReadCatalog();
            CheckTrade();
            CheckSuccession();
            CheckTravel();
            CheckLan();
        }

        static AllianceClient client;
        static int phase;
        static double start;
        static bool errors;
        static RiverAllianceTests()
        {
            EditorApplication.playModeStateChanged+=state=>
            {
                if(!SessionState.GetBool(Key,false)) return;
                if(state==PlayModeStateChange.EnteredPlayMode)
                {
                    errors=false; phase=0; start=EditorApplication.timeSinceStartup;
                    Application.logMessageReceived+=Log;
                    EditorApplication.update+=Play;
                }
                if(state==PlayModeStateChange.EnteredEditMode)
                {
                    SessionState.EraseBool(Key);
                    EditorApplication.Exit(SessionState.GetBool(Key+"ok",false)?0:1);
                }
            };
        }

        static void Log(string message,string trace,LogType kind)
        {
            if(kind==LogType.Exception || kind==LogType.Error || kind==LogType.Assert) errors=true;
        }

        static void Play()
        {
            try
            {
                double now=EditorApplication.timeSinceStartup;
                Check(!errors && now-start<90,"PlayMode phase "+phase);
                var p=UnityEngine.Object.FindAnyObjectByType<ValleyFront>();
                if(p==null || p.World==null) return;
                if(phase==0)
                {
                    p.SendMessage("OnApplicationPause",false);
                    p.SendMessage("OnApplicationFocus",true);
                    Check(p.PanelOpen && !p.InAlliance,"opt in");
                    p.SendMessage("StartCreator");
                    p.SendMessage("LaunchPeople");
                    var host=(AllianceServer)typeof(ValleyFront).GetField("server",
                        System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(p);
                    rules=ValleyFront.LoadRules(true); catalog=ValleyFront.ReadCatalog();
                    client=new AllianceClient(IPAddress.Loopback,host.Port,Store(new InMemorySaveStorage()).Version,
                        host.Key(1),new PeopleState{leaderName="Tala",home=RiverScenario.Pfyn,rival=RiverScenario.Pfyn,look=new LeaderLook()},now);
                    phase++;
                    return;
                }
                var v=client.Pump(now);
                if(v==null || !p.InAlliance) return;
                if(phase==1)
                {
                    Check(p.AllianceSeat==0 && v.board.seat==1 && !p.PanelOpen && Camera.allCamerasCount==1,"one camera");
                    p.SendMessage("OnApplicationFocus",false);
                    client.Submit(new AllianceOrder{seat=1,revision=v.board.revision,tick=v.board.tick,sequence=v.board.sequence+1,
                        person=v.district.active.people.leaderId,kind=Intent.Trade,a=0,b=0,c=1});
                    phase++;
                    return;
                }
                if(p.World.Camp.ExternalReceived[0]==0) return;
                Check(p.Suspended && p.World.Zone.Tick>=20 && p.World.Camp.ExternalReceived[0]==1,"host continues in background");
                p.SendMessage("OnApplicationFocus",true);
                p.SendMessage("SaveGame");
                var read=new AllianceSave(Application.persistentDataPath,p.StorageOverride,new UnityJsonSerializer(),catalog,rules);
                Check(read.Load().District(1).World.People.leaderName=="Tala","saved both");
                Debug.Log("PC5 PASS PlayMode lobby, host, guest, ego, trade during focus loss, saved group");
                SessionState.SetBool(Key+"ok",true);
            }
            catch(Exception e) { Debug.LogException(e); }
            client?.Dispose();
            Application.logMessageReceived-=Log;
            EditorApplication.update-=Play;
            EditorApplication.ExitPlaymode();
        }

        public static void RunAll()=>Run(false);
        public static void RunAndBuild()=>Run(true);
        static void Run(bool build)
        {
            try
            {
                CheckAll();
                if(build) BuildWindows();
                EditorSceneManager.OpenScene(Scene);
                SessionState.SetBool(Key+"ok",false);
                SessionState.SetBool(Key,true);
                EditorApplication.delayCall+=EditorApplication.EnterPlaymode;
            }
            catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        [MenuItem("LUMEN/Build PC-5 Windows x64")]
        public static void BuildWindows()=>BuildPlayerAt("Builds/Windows-PC5/LUMEN.exe");
        internal static void BuildPlayerAt(string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                scenes=new[]{Scene},target=BuildTarget.StandaloneWindows64,locationPathName=path});
            Check(report.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded && File.Exists(path),"build");
            Debug.Log("LUMEN Win PC5 "+path);
        }
    }
}
