using System.Collections;
using Lumen.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using static Lumen.Simulation.ZoneSimulation;

namespace Lumen
{
    public sealed partial class ValleyFront
    {
        int checkedFoodLocales;
        bool fishingProbe;
        // Batch-only. Walk from the standard spawn, build a real outpost and
        // return with the catch. No changes to coordinates, resources or ownership.
        IEnumerator CheckFishingTrip(Keyboard keyboard,System.Action<string> fail)
        {
            // Advance one tick per virtual input frame, even on a busy build host.
            fishingProbe=true;
            void KeyDown(Key key)=>InputSystem.QueueStateEvent(keyboard,new KeyboardState(key));
            void ReleaseKey()=>InputSystem.QueueStateEvent(keyboard,new KeyboardState());
            IEnumerator Tap(Key key)
            {
                KeyDown(key);
                yield return null;
                ReleaseKey();
                yield return null;
            }
            IEnumerator WalkTo(Key key,System.Func<bool> more)
            {
                heading=pitch=0;
                int limit=Zone.Tick+155;
                KeyDown(key);
                while(more() && Zone.Tick<limit && !World.Ended) yield return null;
                ReleaseKey();
                yield return null;
                yield return null;
            }
            void Look(Vector3 point)
            {
                var look=Quaternion.LookRotation(point-eye.transform.position).eulerAngles;
                heading=look.y;
                pitch=look.x;
            }
            string Place()=>World.X+","+World.Z+" tick="+Zone.Tick+" aim="+aim+" target="+target;
            int fish=Id(1,13),plot=Id(5,9),store=Id(3,3);
            int sector=Zone.SectorAt(fish);
            if(KnownSource(FoodKind.Fish)!=-1 || KnownSource(FoodKind.Berries)!=Id(1,1))
            { fail("unexpected discovery at spawn"); yield break; }
            bool low=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-lumenLowDetail")>=0;
            yield return Tap(Key.F8);
            if(view.RichDetail) { fail("F8 low"); yield break; }
            if(!low) yield return Tap(Key.F8);
            if(view.RichDetail==low) { fail("F8 restore"); yield break; }
            double startTime=Time.realtimeSinceStartupAsDouble;
            int begin=Time.frameCount;
            yield return Tap(Key.I);
            if(page!=Page.Food) { fail("open food"); yield break; }
            yield return Tap(Key.L);
            if(English || page!=Page.Food) { fail("language"); yield break; }
            Debug.Log("PC14 TRIP food panel "+Screen.width+"x"+Screen.height+" repaint mask="+checkedFoodLocales);
            yield return Tap(Key.I);
            yield return WalkTo(Key.W,()=>World.Z<2500);
            Look(Point(plot));
            yield return Tap(Key.B);
            yield return Tap(Key.Digit4);
            yield return null;
            if(site!=plot || preview!=BuildingKind.CivilOutpost)
            { fail("outpost preview "+site+" "+Place()); yield break; }
            var pointer=InputSystem.AddDevice<Mouse>();
            InputSystem.QueueStateEvent(pointer,new MouseState().WithButton(MouseButton.Left));
            yield return null;
            InputSystem.QueueStateEvent(pointer,new MouseState());
            yield return null;
            InputSystem.RemoveDevice(pointer);
            var building=Zone.BuildingAt(plot);
            if(building==null || Zone.Sectors[sector].PendingOutpost!=building || Zone.Sectors[sector].Owner!=FactionId.None)
            { fail("reservation "+Place()); yield break; }
            int startTick=Zone.Tick;
            while(!Zone.BuilderPresent(building) && Zone.Tick-startTick<300 && !World.Ended) yield return null;
            KeyDown(Key.E);
            while(building.UnderConstruction && Zone.Tick-startTick<480 && !World.Ended) yield return null;
            ReleaseKey();
            yield return null;
            if(building.UnderConstruction || Zone.Sectors[sector].Owner!=Own)
            { fail("unfinished "+Place()); yield break; }
            Debug.Log("PC14 TRIP outpost opened "+Place());
            // Turn along the bank before reaching the bridge at z=43.5 m.
            yield return WalkTo(Key.W,()=>World.Z<4150);
            yield return WalkTo(Key.A,()=>World.X>340);
            Look(view.FishingPoint(fish));
            yield return null;
            yield return null;
            var source=Zone.DepositAt(fish);
            if(aim!=Aim.Deposit || target!=fish || KnownSource(FoodKind.Fish)!=fish || World.CheckCollect(fish)!=ZoneResult.Ok)
            { fail("shore "+Place()+" "+World.CheckCollect(fish)); yield break; }
            int stock=World.Camp.Food(FoodKind.Fish),sourceStock=source.Remaining;
            yield return Tap(Key.E);
            while(World.GatherLeft>0 && !World.Ended) yield return null;
            if(World.Load!=2 || World.FoodCargo!=FoodKind.Fish || World.Camp.Food(FoodKind.Fish)!=stock ||
                World.IncomingFood(FoodKind.Fish)!=1 || source.Remaining!=sourceStock-1)
            { fail("pickup "+Place()); yield break; }
            Debug.Log("PC14 TRIP landed fish "+Place());
            yield return Tap(Key.I);
            if(page!=Page.Food) { fail("food on trip"); yield break; }
            yield return Tap(Key.I);
            yield return WalkTo(Key.D,()=>World.X<1170);
            yield return WalkTo(Key.S,()=>World.Z>960);
            Look(Point(store)+Vector3.up);
            yield return null;
            yield return null;
            if(aim!=Aim.Building || target!=store)
            { fail("return "+Place()); yield break; }
            yield return Tap(Key.E);
            if(World.Load!=-1 || World.Camp.Food(FoodKind.Fish)!=stock+1 || World.IncomingFood(FoodKind.Fish)!=0)
            { fail("deposit "+Place()); yield break; }
            Debug.Log("PC15 TRIP PASS home / outpost / shore / catch / home, fish "+stock+" -> "+(stock+1)+" "+Place()+
                " rich="+view.RichDetail+" frames="+(Time.frameCount-begin)+" seconds="+(Time.realtimeSinceStartupAsDouble-startTime));
        }
    }
}
