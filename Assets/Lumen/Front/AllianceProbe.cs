#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using Lumen.Networking;
using Lumen.Persistence;
using Lumen.Simulation;
using UnityEngine;

namespace Lumen
{
    public sealed partial class ValleyFront
    {
        // Opt-in packaged player test. Only a loopback lobby and a disposable test directory.
        partial void BeginAllianceProbe()
        {
            if(!Application.isBatchMode) return;
            var args=Environment.GetCommandLineArgs();
            int i=Array.IndexOf(args,"-lumenPc5Check");
            if(i<0) return;
            if(i+3>=args.Length || !Guid.TryParseExact(args[i+1],"N",out var id) ||
                !int.TryParse(args[i+2],out int seat) || !int.TryParse(args[i+3],out int count) ||
                count<2 || count>4 || seat<0 || seat>=count)
            {
                Application.Quit(2);
                return;
            }
            string folder=Path.GetFullPath(Path.Combine(Application.dataPath,"..","..","..","Logs","PC5-"+id.ToString("N")));
            StartCoroutine(RunProbe(ProbeSteps(folder,seat,count),seat));
        }

        IEnumerator RunProbe(IEnumerator steps,int seat)
        {
            double deadline=Time.realtimeSinceStartupAsDouble+150;
            while(true)
            {
                try
                {
                    if(Time.realtimeSinceStartupAsDouble>deadline) throw new TimeoutException();
                    if(!steps.MoveNext()) break;
                }
                catch(Exception e)
                {
                    Debug.LogError("PC5 PLAYER FAIL seat="+seat+" "+e);
                    Application.Quit(1);
                    yield break;
                }
                yield return null;
            }
            Debug.Log("PC5 PLAYER PASS seat="+seat+" tick="+board.tick+" sequence="+board.sequence);
            Application.Quit(0);
        }

        IEnumerator ProbeSteps(string folder,int seat,int count)
        {
            string FileAt(string name)=>Path.Combine(folder,name);
            bool Seen(string name)=>File.Exists(FileAt(name));
            void Signal(string name,string value="")
            {
                File.WriteAllText(FileAt(name+".tmp"),value);
                File.Move(FileAt(name+".tmp"),FileAt(name));
            }
            string ReadInvite(string name)
            {
                string code=File.ReadAllText(FileAt(name));
                if(!code.StartsWith("PC5/127.0.0.1/",StringComparison.Ordinal)) throw new InvalidDataException();
                return code;
            }
            void Check(bool ok,string label)
            {
                if(!ok) throw new InvalidOperationException(label);
            }
            void Identity()
            {
                Check(AllianceSeat==seat && board.leaders.Length==count && World.People.leaderName=="Ari"+seat,
                    "Unexpected seat or leader");
            }
            QualitySettings.vSyncCount=0;
            Application.targetFrameRate=20;
            partySize=count;
            joining=seat!=0;
            bool interrupt=Seen("interrupt");
            bool replacement=!joining && interrupt && Seen("checkpoint");
            if(!joining) teamSave=new AllianceSave(folder,new FileSaveStorage(),new UnityJsonSerializer(),catalog,stone);
            if(!replacement)
            {
                if(joining)
                {
                    while(!Seen("first"+seat)) yield return null;
                    invite=ReadInvite("first"+seat);
                }
                else Check(!teamSave.Exists,"Expected a fresh test directory");
                StartCreator();
                draft.leaderName="Ari"+seat;
                LaunchPeople();
                if(!joining)
                    for(int i=1;i<count;i++) Signal("first"+i,Invitation(i));
                Debug.Log("PC5 PLAYER waiting for group");
                while(!InAlliance) yield return null;
                Identity();
                if(joining)
                {
                    while(guest.ResponseMs==0) yield return null;
                    Debug.Log("PC5 PLAYER response ms="+guest.ResponseMs);
                    Issue(Intent.Trade,0,1,1);
                }
                else for(int i=1;i<count;i++) Check(Issue(Intent.Trade,i,0,1)==ZoneResult.Ok,"Host shipment");
                while(World.Camp.ExternalReceived[joining?0:1]<(joining?1:count-1)) yield return null;
                Debug.Log("PC5 PLAYER received shipment");
                if(seat==1)
                {
                    Lobby();
                    while(!Seen("reconnect")) yield return null;
                    Rejoin(lastInvite);
                    while(!InAlliance) yield return null;
                    Identity();
                    Check(board.sequence>=1,"Missing order sequence");
                    Debug.Log("PC5 PLAYER rejoined same seat");
                }
            }
            if(joining)
            {
                Signal("ready"+seat);
                while(!Seen("resume"+seat) || guest!=null) yield return null;
                Check(!InAlliance,"Old session active");
                string code=ReadInvite("resume"+seat);
                Check(code!=lastInvite,"Expected new invitation");
                Rejoin(code);
                while(!InAlliance) yield return null;
                Identity();
                int wood=interrupt && seat==1?2:1;
                while(World.Camp.ExternalReceived[0]<wood) yield return null;
                Check(World.Camp.ExternalReceived[0]==wood && board.incoming==0,"Restored delivery");
                if(interrupt && seat==1) Debug.Log("PC5 PLAYER recovered in-flight shipment once");
                Issue(Intent.Trade,0,1,1);
                while(board.sequence<2) yield return null;
                Signal("done"+seat);
                while(!Seen("finish")) yield return null;
            }
            else
            {
                if(!replacement)
                {
                    while(server.Online(1)) yield return null;
                    int offline=board.tick;
                    while(board.tick<offline+5) yield return null;
                    Signal("reconnect");
                    for(int i=1;i<count;i++) while(!Seen("ready"+i)) yield return null;
                    Check(server.Online(1),"Guest missing after reconnect");
                    if(interrupt) Check(Issue(Intent.Trade,1,0,1)==ZoneResult.Ok,"Checkpoint shipment");
                    SaveAlliance();
                    Check(!writeError,"Save failed");
                    Signal("checkpoint",board.tick.ToString());
                    // The launcher ends only this test process, without a Unity quit callback.
                    if(interrupt) while(true) yield return null;
                    Lobby();
                }
                int tick=int.Parse(File.ReadAllText(FileAt("checkpoint")));
                var saved=teamSave.Load();
                if(replacement)
                {
                    Check(saved.Export().cargo.Length==1 && saved.Board(1).incoming==1,"Missing cargo on disk");
                    Debug.Log("PC5 PLAYER recovered after host termination");
                }
                StartHost(null,saved);
                double until=Time.realtimeSinceStartupAsDouble+1;
                while(Time.realtimeSinceStartupAsDouble<until) yield return null;
                Check(server.Resuming && !InAlliance && saved.Tick==tick,"Early start");
                Debug.Log("PC5 PLAYER waiting at saved tick "+tick);
                for(int i=1;i<count;i++) Signal("resume"+i,Invitation(i));
                while(!InAlliance) yield return null;
                Identity();
                for(int i=1;i<count;i++) while(!Seen("done"+i)) yield return null;
                while(World.Camp.ExternalReceived[1]<2*(count-1)) yield return null;
                Check(World.Camp.ExternalReceived[1]==2*(count-1),"Duplicate delivery");
                for(int i=1;i<count;i++)
                {
                    Check(server.ResponseMs(i)>0,"Missing response measurement");
                    Check(server.Group.District(i).World.Camp.ExternalReceived[0]==(interrupt && i==1?2:1),
                        "Incorrect delivery count");
                }
                Signal("finish");
                for(int i=1;i<count;i++) while(!Seen("exit"+i)) yield return null;
            }
            if(joining) Signal("exit"+seat);
        }
    }
}
#endif
