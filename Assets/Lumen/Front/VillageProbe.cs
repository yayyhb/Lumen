using System.Collections;
using Lumen.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Lumen
{
    public sealed partial class ValleyFront
    {
        // Opt-in packaged player check. Batch startup uses in-memory storage.
        IEnumerator CheckVillagePanel()
        {
            bool failed=false;
            void Observe(string message,string stack,LogType severity)
            {
                if(severity==LogType.Exception || severity==LogType.Error || severity==LogType.Assert) failed=true;
            }
            Application.logMessageReceived+=Observe;
            var keyboard=InputSystem.AddDevice<Keyboard>();
            void Press(Key key)=>InputSystem.QueueStateEvent(keyboard,new KeyboardState(key));
            void Release()=>InputSystem.QueueStateEvent(keyboard,new KeyboardState());
            OnApplicationPause(false);
            OnApplicationFocus(true);
            yield return null;
            StartCreator();
            LaunchPeople();
            foreach(var home in Zone.Buildings)
                if(home.NextResidentTick>0)
                    Debug.Log("VILLAGE PLAYER first place "+home.Owner+" tick="+home.NextResidentTick);
            yield return null;
            Press(Key.N);
            yield return null;
            Release();
            yield return null;
            int start=Zone.Tick;
            failed|=page!=Page.Routine || English || !started;
            Press(Key.L);
            yield return null;
            Release();
            yield return new WaitForSecondsRealtime(.8f);
            failed|=page!=Page.Routine || !English || Zone.Tick<=start;
            Press(Key.N);
            yield return null;
            Release();
            yield return null;
            SaveGame();
            failed|=page!=Page.Field || writeError;
            var args=System.Environment.GetCommandLineArgs();
            var kind=System.Array.IndexOf(args,"-lumenCivilCheck")>=0?BuildingKind.CivilOutpost:
                System.Array.IndexOf(args,"-lumenMilitaryCheck")>=0?BuildingKind.MilitaryOutpost:
                System.Array.IndexOf(args,"-lumenWorkshopCheck")>=0?BuildingKind.Workshop:
                System.Array.IndexOf(args,"-lumenBarracksCheck")>=0?BuildingKind.Barracks:
                System.Array.IndexOf(args,"-lumenHutCheck")>=0?BuildingKind.Home:BuildingKind.None;
            if(kind!=BuildingKind.None)
            {
                var pointer=InputSystem.AddDevice<Mouse>();
                bool tower=kind==BuildingKind.CivilOutpost || kind==BuildingKind.MilitaryOutpost;
                int plot=ZoneSimulation.Id(5,tower?9:1);
                if(tower)
                {
                    heading=pitch=0;
                    Press(Key.W);
                    double walkUntil=Time.realtimeSinceStartupAsDouble+15;
                    while(World.Z<2500 && Time.realtimeSinceStartupAsDouble<walkUntil) yield return null;
                    Release();
                    yield return null;
                    failed|=World.Z<2500 || Zone.Sectors[Zone.SectorAt(plot)].Owner!=FactionId.None;
                }
                var direction=Point(plot)-eye.transform.position;
                var angles=Quaternion.LookRotation(direction).eulerAngles;
                heading=angles.y;
                pitch=angles.x;
                Press(Key.B);
                yield return null;
                Release();
                yield return null;
                failed|=page!=Page.Build;
                Press(kind==BuildingKind.CivilOutpost?Key.Digit4:kind==BuildingKind.MilitaryOutpost?Key.Digit5:
                    kind==BuildingKind.Home?Key.Digit2:kind==BuildingKind.Workshop?Key.Digit1:Key.Digit3);
                yield return null;
                Release();
                yield return null;
                yield return null;
                failed|=preview!=kind || site!=plot;
                InputSystem.QueueStateEvent(pointer,new MouseState().WithButton(MouseButton.Left));
                yield return null;
                InputSystem.QueueStateEvent(pointer,new MouseState());
                yield return null;
                var construction=Zone.BuildingAt(plot);
                failed|=construction==null || construction.Kind!=kind || !construction.UnderConstruction || Zone.AdultCapacity(Own)!=4;
                var placed=dynastySave.Load(out _)?.World.Zone.BuildingAt(plot);
                failed|=writeError || placed==null || placed.Kind!=kind || placed.ConstructionState!=ConstructionState.Reserved;
                if(tower) failed|=Zone.Sectors[Zone.SectorAt(plot)].PendingOutpost!=construction ||
                    Zone.Sectors[Zone.SectorAt(plot)].Owner!=FactionId.None;
                double deadline=Time.realtimeSinceStartupAsDouble+40;
                while(!failed && !Zone.BuilderPresent(construction) && Time.realtimeSinceStartupAsDouble<deadline) yield return null;
                failed|=construction==null || !Zone.BuilderPresent(construction);
                if(!failed)
                {
                    int before=Zone.Tick,progress=construction.BuildWork;
                    Press(Key.E);
                    while(Zone.Tick-before<10 && Time.realtimeSinceStartupAsDouble<deadline) yield return null;
                    int together=construction.BuildWork-progress;
                    failed|=World.HelpingSite!=construction.Id || together!=2*(Zone.Tick-before);
                    Release();
                    before=Zone.Tick;
                    progress=construction.BuildWork;
                    while(Zone.Tick-before<5 && Time.realtimeSinceStartupAsDouble<deadline) yield return null;
                    int alone=construction.BuildWork-progress;
                    failed|=World.HelpingSite!=-1 || alone!=Zone.Tick-before;
                    while(construction.UnderConstruction && Time.realtimeSinceStartupAsDouble<deadline) yield return null;
                    failed|=construction.UnderConstruction || Zone.Sectors[construction.SectorId].Owner!=Own ||
                        Zone.AdultCapacity(Own)!=(kind==BuildingKind.Home?6:4) ||
                        (kind==BuildingKind.Home?construction.NextResidentTick<=Zone.Tick:construction.NextResidentTick!=0);
                    Debug.Log(kind+" PLAYER work together="+together+" solo="+alone+" beds="+Zone.AdultCapacity(Own));
                }
                InputSystem.RemoveDevice(pointer);
                Debug.Log(kind+" PLAYER "+(failed?"FAIL":"PASS")+" B / select / click / hold E / release, tick="+Zone.Tick);
            }
            InputSystem.RemoveDevice(keyboard);
            Application.logMessageReceived-=Observe;
            Debug.Log("VILLAGE PLAYER "+(failed?"FAIL":"PASS")+" N / L / N, ticks "+start+" to "+Zone.Tick+" English="+English+" page="+page);
            Application.Quit(failed?1:0);
        }
    }
}
