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
            void Observe(string message,string stack,LogType kind)
            {
                if(kind==LogType.Exception || kind==LogType.Error || kind==LogType.Assert) failed=true;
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
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-lumenHutCheck")>=0)
            {
                var pointer=InputSystem.AddDevice<Mouse>();
                int plot=ZoneSimulation.Id(5,1);
                var direction=Point(plot)-eye.transform.position;
                var angles=Quaternion.LookRotation(direction).eulerAngles;
                heading=angles.y;
                pitch=angles.x;
                Press(Key.B);
                yield return null;
                Release();
                yield return null;
                failed|=page!=Page.Build;
                Press(Key.Digit2);
                yield return null;
                Release();
                yield return null;
                yield return null;
                failed|=preview!=BuildingKind.Home || site!=plot;
                InputSystem.QueueStateEvent(pointer,new MouseState().WithButton(MouseButton.Left));
                yield return null;
                InputSystem.QueueStateEvent(pointer,new MouseState());
                yield return null;
                var hut=Zone.BuildingAt(plot);
                failed|=hut==null || !hut.UnderConstruction || Zone.AdultCapacity(Own)!=4;
                double deadline=Time.realtimeSinceStartupAsDouble+40;
                while(!failed && !Zone.BuilderPresent(hut) && Time.realtimeSinceStartupAsDouble<deadline) yield return null;
                failed|=hut==null || !Zone.BuilderPresent(hut);
                if(!failed)
                {
                    int before=Zone.Tick,progress=hut.HutWork;
                    Press(Key.E);
                    while(Zone.Tick-before<10 && Time.realtimeSinceStartupAsDouble<deadline) yield return null;
                    int together=hut.HutWork-progress;
                    failed|=World.HelpingHut!=hut.Id || together!=2*(Zone.Tick-before);
                    Release();
                    before=Zone.Tick;
                    progress=hut.HutWork;
                    while(Zone.Tick-before<5 && Time.realtimeSinceStartupAsDouble<deadline) yield return null;
                    int alone=hut.HutWork-progress;
                    failed|=World.HelpingHut!=-1 || alone!=Zone.Tick-before;
                    while(hut.UnderConstruction && Time.realtimeSinceStartupAsDouble<deadline) yield return null;
                    failed|=Zone.AdultCapacity(Own)!=6 || hut.NextResidentTick<=Zone.Tick;
                    Debug.Log("HUT PLAYER work together="+together+" solo="+alone+" beds="+Zone.AdultCapacity(Own));
                }
                InputSystem.RemoveDevice(pointer);
                Debug.Log("HUT PLAYER "+(failed?"FAIL":"PASS")+" B / 2 / click / hold E / release, tick="+Zone.Tick);
            }
            InputSystem.RemoveDevice(keyboard);
            Application.logMessageReceived-=Observe;
            Debug.Log("VILLAGE PLAYER "+(failed?"FAIL":"PASS")+" N / L / N, ticks "+start+" to "+Zone.Tick+" English="+English+" page="+page);
            Application.Quit(failed?1:0);
        }
    }
}
