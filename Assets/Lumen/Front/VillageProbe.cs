using System.Collections;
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
            InputSystem.RemoveDevice(keyboard);
            Application.logMessageReceived-=Observe;
            Debug.Log("VILLAGE PLAYER "+(failed?"FAIL":"PASS")+" N / L / N, ticks "+start+" to "+Zone.Tick+" English="+English+" page="+page);
            Application.Quit(failed?1:0);
        }
    }
}
