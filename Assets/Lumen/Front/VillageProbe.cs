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
            var args=System.Environment.GetCommandLineArgs();
            if(System.Array.IndexOf(args,"-lumenValleyCheck")>=0)
            {
                mapNumber="123456";
                LaunchPeople();
                yield return null;
                failed|=!Zone.IndividualCapture || !Zone.Borders || Zone.Valley.Key!=123456 || Zone.MapHeight!=201 || PanelOpen;
                Debug.Log("PC18 PLAYER "+(failed?"FAIL":"PASS")+" map "+Zone.Valley.Key);
                Application.logMessageReceived-=Observe;
                Application.Quit(failed?1:0);
                yield break;
            }
            UseClassicValley();
            LaunchPeople();
            int material=System.Array.IndexOf(args,"-lumenWoodCheck")>=0?0:
                System.Array.IndexOf(args,"-lumenStoneCheck")>=0?1:-1;
            // Have residents gather a different material during the input checks.
            bool trip=System.Array.IndexOf(args,"-lumenTripCheck")>=0;
            if(material>=0 || trip || System.Array.IndexOf(args,"-lumenFoodCheck")>=0)
                foreach(var c in Zone.Civilians)
                    if(c.Owner==Own) failed|=World.Command(new ZoneCommand{Actor=Own,Kind=ZoneCommandKind.AssignWorker,
                        EntityId=c.Id,ResourceIndex=material>=0?2:0})!=ZoneResult.Ok;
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
            if(trip)
            {
                yield return CheckFishingTrip(keyboard,reason=>{ failed=true; Debug.Log("PC14 TRIP FAIL "+reason); });
                fishingProbe=false;
            }
            if(System.Array.IndexOf(args,"-lumenFoodCheck")>=0)
            {
                // In-memory fixtures isolate each source. Aim, cancellation, pickup
                // and delivery go through the packaged player's normal E binding.
                var baseline=Campaign.Export();
                foreach(int cell in new[]{ZoneSimulation.Id(1,1),ZoneSimulation.Id(1,13),ZoneSimulation.Id(9,1)})
                {
                    var state=new Lumen.Campaign.Dynasty(catalog,stone,baseline).Export();
                    var food=Zone.FoodAt(cell);
                    state.active.x=ZoneSimulation.CellX(cell)*FrontRun.Spacing;
                    state.active.z=food==FoodKind.Fish?4300:10;
                    var sourceDto=System.Array.Find(state.active.zone.deposits,d=>d.cell==cell);
                    state.active.zone.sectorOwners[sourceDto.sectorId]=(int)Own;
                    Campaign=new Lumen.Campaign.Dynasty(catalog,stone,state);
                    Present(Campaign.World,0,9,true);
                    var point=food==FoodKind.Fish?view.FishingPoint(cell):Point(cell)+Vector3.up*.83f;
                    pitch=Quaternion.LookRotation(point-eye.transform.position).eulerAngles.x;
                    yield return null;
                    yield return null;
                    int old=World.Camp.Food(food);
                    failed|=aim!=Aim.Deposit || target!=cell || World.CheckCollect(cell)!=ZoneResult.Ok;
                    Press(Key.E);
                    yield return null;
                    Release();
                    yield return null;
                    failed|=World.GatherItem!=2;
                    Press(Key.E);
                    yield return null;
                    Release();
                    yield return null;
                    failed|=World.GatherItem!=-1 || Zone.DepositAt(cell).Remaining!=sourceDto.remaining;
                    Press(Key.E);
                    yield return null;
                    Release();
                    double deadline=Time.realtimeSinceStartupAsDouble+45;
                    while(World.GatherLeft>0 && Time.realtimeSinceStartupAsDouble<deadline) yield return null;
                    failed|=World.Load!=2 || World.FoodCargo!=food || World.Camp.Food(food)!=old;
                    var returnTrip=Campaign.Export();
                    returnTrip.active.x=1200;
                    returnTrip.active.z=900;
                    Campaign=new Lumen.Campaign.Dynasty(catalog,stone,returnTrip);
                    Present(Campaign.World,270,9,true);
                    yield return null;
                    yield return null;
                    failed|=aim!=Aim.Building || target!=ZoneSimulation.Id(3,3);
                    Press(Key.E);
                    yield return null;
                    Release();
                    yield return null;
                    failed|=World.Load!=-1 || World.Camp.Food(food)!=old+1;
                    Debug.Log("PC14 PLAYER "+(failed?"FAIL":"PASS")+" "+food+" E cancel pickup delivery "+old+" -> "+World.Camp.Food(food));
                }
            }
            if(material>=0)
            {
                var until=Time.realtimeSinceStartupAsDouble+35;
                bool InTime()=>!failed && Time.realtimeSinceStartupAsDouble<until;
                int source=ZoneSimulation.Id(material==0?1:5,5);
                int store=ZoneSimulation.Id(3,3);
                void AimAtCell(int cell)
                {
                    var look=Quaternion.LookRotation(Point(cell)+Vector3.up-eye.transform.position).eulerAngles;
                    heading=look.y;
                    pitch=look.x;
                }
                heading=pitch=0;
                Press(Key.W);
                while(InTime() && World.Z<1460) yield return null;
                Release();
                yield return null;
                if(material==0)
                {
                    Press(Key.A);
                    while(InTime() && World.X>615) yield return null;
                    Release();
                    yield return null;
                }
                AimAtCell(source);
                yield return null;
                var node=Zone.DepositAt(source);
                int stock=World.Camp.Stock[material],count=node.Remaining;
                failed|=aim!=Aim.Deposit || target!=source || World.CheckCollect(source)!=ZoneResult.Ok;
                Press(Key.E);
                yield return null;
                Release();
                yield return null;
                failed|=!WorkingMaterial || World.GatherItem!=material || node.ReservedByWorkerId!=World.LeaderId;
                Press(Key.E);
                yield return null;
                Release();
                yield return null;
                failed|=WorkingMaterial || node.Remaining!=count || node.ReservedByWorkerId!=-1;
                Press(Key.E);
                yield return null;
                Release();
                while(InTime() && World.GatherLeft>0) yield return null;
                failed|=World.Load!=material || node.Remaining!=count-1 || World.Camp.Stock[material]!=stock;
                heading=pitch=0;
                Press(Key.S);
                while(InTime() && World.Z>955) yield return null;
                Release();
                yield return null;
                AimAtCell(store);
                yield return null;
                failed|=aim!=Aim.Building || target!=store;
                Press(Key.E);
                yield return null;
                Release();
                yield return null;
                failed|=World.Load!=-1 || World.Camp.Stock[material]!=stock+1 || World.Camp.Incoming[material]!=0;
                Debug.Log("PC13 PLAYER "+(failed?"FAIL":"PASS")+" item="+material+" E / cancel / E / carry / E, stock="+
                    stock+" to "+World.Camp.Stock[material]+" at "+World.X+","+World.Z);
            }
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
