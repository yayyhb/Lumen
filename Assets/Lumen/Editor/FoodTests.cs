using System;
using System.Collections.Generic;
using System.Linq;
using Lumen.Campaign;
using Lumen.Persistence;
using Lumen.Simulation;
using UnityEngine;
using static Lumen.Simulation.ZoneSimulation;

namespace Lumen.Editor
{
    public static partial class RiverCrossingTests
    {
        static readonly int[] FoodCells={Id(1,1),Id(1,13),Id(9,1)};
        static Dynasty FoodSetup(int cell,int remaining,bool own=true)
        {
            var data=Start().Export();
            var d=data.active.zone.deposits.Single(a=>a.cell==cell);
            d.remaining=remaining;
            if(own) data.active.zone.sectorOwners[d.sectorId]=(int)FactionId.Player;
            data.active.x=CellX(cell)*FrontRun.Spacing;
            data.active.z=CellZ(cell)==13?4300:10;
            var game=new Dynasty(ValleyFront.ReadCatalog(),ValleyFront.CrossingRules(),data);
            foreach(var c in game.World.Zone.Civilians)
                if(c.Owner==FactionId.Player) Check(game.World.Command(Priority(c,0))==ZoneResult.Ok,"PC14 assign timber");
            return game;
        }

        static void TestFood(DynastySave save)
        {
            var rules=ValleyFront.CrossingRules();
            foreach(int cell in FoodCells)
            {
                var kind=RiverMap.FoodAt(cell);
                Check((int)kind==Array.IndexOf(FoodCells,cell) &&
                    RiverMap.FoodAt(RiverMap.Rows*Width-1-cell)==kind,"PC14 mirror");
                if(kind!=FoodKind.Berries)
                    Check(FoodSetup(cell,1,false).World.Collect(cell)==ZoneResult.WrongTerritory,"PC14 neutral");
                var game=FoodSetup(cell,1);
                var run=game.World;
                int initial=run.Camp.Food(kind);
                Check(run.Collect(cell)==ZoneResult.Ok && run.Camp.Incoming[2]==1 && run.IncomingFood(kind)==1,
                    "PC14 reserve "+kind);
                game.Step();
                run.CancelGather();
                Check(run.Camp.Incoming[2]==0 && run.IncomingFood(kind)==0 && run.Zone.DepositAt(cell).Remaining==1 &&
                    run.Zone.DepositAt(cell).LastHarvest==0,"PC14 cancel");
                Check(run.Collect(cell)==ZoneResult.Ok,"PC14 restart");
                for(int i=0;i<rules.gatherTicks/2;i++) game.Step();
                save.Write(game,0,9,false);
                var copy=save.Load(out _);
                while(run.GatherLeft>0) { game.Step(); copy.Step(); }
                var d=run.Zone.DepositAt(cell);
                Check(run.Load==2 && run.FoodCargo==kind && d.Remaining==0 && d.LastHarvest==run.Zone.Tick &&
                    run.Camp.Food(kind)==initial && copy.World.FoodCargo==kind &&
                    copy.World.Zone.ComputeStateHash()==run.Zone.ComputeStateHash(),"PC14 resumed harvest");
                save.Write(game,0,9,false);
                var carrying=save.Load(out _).World;
                Check(carrying.Load==2 && carrying.FoodCargo==kind && carrying.IncomingFood(kind)==1,"PC14 loaded cargo");
                var delivery=carrying.Snapshot();
                delivery.x=1200;
                delivery.z=900;
                var atStore=new FrontRun(rules,delivery);
                Check(atStore.Deposit(Id(3,3))==ZoneResult.Ok && atStore.Deposit(Id(3,3))!=ZoneResult.Ok &&
                    atStore.Camp.Food(kind)==initial+1 && atStore.Camp.Incoming[2]==0,"PC14 typed delivery");
                var after=new FrontRun(rules,atStore.Snapshot());
                Check(after.Camp.Food(kind)==initial+1 && after.IncomingFood(kind)==0,"PC14 persisted food");
                var full=FoodSetup(cell,2).World.Snapshot();
                full.zone.factions[0].stock[2]=rules.baseCapacity;
                full.zone.factions[0].fish=7;
                Check(new FrontRun(rules,full).Collect(cell)==ZoneResult.Limit,"PC14 combined capacity");
                var clock=carrying;
                for(int i=1;i<clock.Zone.DayTicks;i++) clock.Step();
                Check(clock.Zone.DepositAt(cell).Remaining==0,"PC14 no early recovery");
                clock.Step();
                Check(clock.Zone.DepositAt(cell).Remaining==rules.depositAmounts[2] &&
                    clock.Camp.Food(kind)==initial,"PC14 recover at source");
                Debug.Log("PC14 PASS "+kind+" order, cancel, save, delivery, capacity, recovery");
            }
            TestFoodCosts(save);
            TestFoodInheritance(save);
        }

        static void TestFoodInheritance(DynastySave save)
        {
            var data=Start().Export();
            data.active.x=900;
            data.active.z=600;
            Dynasty Resume(DynastyState state)=>new Dynasty(ValleyFront.ReadCatalog(),ValleyFront.CrossingRules(),state);
            var game=Resume(data);
            var run=game.World;
            int person=run.Zone.Civilians.First(c=>c.Owner==FactionId.Player).Id;
            int store=run.Zone.PrimaryStoreOf(FactionId.Player).Id;
            foreach(var action in new[]{VillageAction.Meet,VillageAction.CollectTimber,VillageAction.HandOver,
                VillageAction.BuildBench,VillageAction.Propose,VillageAction.Confirm})
                Check(run.Village(action,action==VillageAction.CollectTimber || action==VillageAction.BuildBench?
                    store:person)==ZoneResult.Ok,"PC14 family "+action);
            Check(game.WelcomeChild(run.LeaderId,"Eno",false),"PC14 heir");
            run.Zone.CreditExternalDelivery(FactionId.Enemy,new int[4],0,1,0);
            data=game.Export();
            var s=data.active;
            s.x=3600;
            s.z=1200;
            s.health=1;
            s.load=2;
            s.foodCargo=(int)FoodKind.Fish;
            s.zone.factions[0].incoming[2]++;
            var foe=s.zone.fighters.First(u=>u.owner==(int)FactionId.Enemy);
            foe.cell=foe.from=foe.targetCell=Id(13,4);
            foe.order=(int)UnitOrder.Defend;
            foe.attackCooldown=0;
            // The AI issues its first move on tick one. Put this defender between
            // movement steps so the leader stays within melee reach for that tick.
            foe.moveTimer=2;
            game=Resume(data);
            Check(game.Step() && game.Parcels.Count==1,"PC14 dropped food");
            save.Write(game,0,9,false);
            data=save.Load(out _).Export();
            data.active.x=s.x;
            data.active.z=s.z;
            game=Resume(data);
            Check(game.RecoverParcel(run.LeaderId) && game.World.FoodCargo==FoodKind.Fish &&
                !game.RecoverParcel(run.LeaderId),"PC14 inherited fish");
            Debug.Log("PC14 PASS saved parcel and single recovery by successor");
        }

        static void TestFoodCosts(DynastySave save)
        {
            var rules=ValleyFront.CrossingRules();
            foreach(var kind in new[]{FoodKind.Berries,FoodKind.Fish,FoodKind.Meat})
            {
                var data=Start().Export();
                var f=data.active.zone.factions[0];
                f.fish=2;
                f.meat=kind==FoodKind.Meat?3:2;
                f.stock[2]=kind==FoodKind.Fish?5:6;
                var game=new Dynasty(ValleyFront.ReadCatalog(),rules,data);
                int cell=Id(5,1);
                int before=game.World.Camp.Food(kind);
                Check(game.World.Camp.NextFood==kind,"PC14 predicted food cost");
                Check(game.World.Command(PlaceSite(cell))==ZoneResult.Ok &&
                    game.World.Camp.AvailableFood(kind)==before-1,"PC14 choice "+kind);
                save.Write(game,0,9,false);
                var resumed=save.Load(out _);
                var hut=resumed.World.Zone.BuildingAt(cell);
                Check(hut.HeldFood==kind && resumed.World.Camp.AvailableFood(kind)==before-1,"PC14 locked food");
                resumed.Step();
                resumed.Step();
                var delivery=new FrontRun(rules,resumed.World.Snapshot());
                Check(delivery.Zone.CivilianById(hut.WorkerId).FoodCargo==kind &&
                    delivery.IncomingFood(kind)==0 &&
                    delivery.Camp.Food(kind)==before-1 && delivery.Camp.Reserved[2]==0,"PC14 site supply");
            }
            var old=Start().World.Snapshot();
            old.zone.foodVersion=0;
            old.zone.tick=100;
            old.zone.deposits.First(a=>a.resourceIndex==2).remaining=0;
            var migrated=new FrontRun(rules,old);
            Check(migrated.Camp.Food(FoodKind.Berries)==4 &&
                migrated.Zone.Deposits.First(a=>a.ResourceIndex==2).LastHarvest==100,"PC14 upgrade");
            var invalid=migrated.Snapshot();
            invalid.zone.factions[0].fish=5;
            bool rejected=false;
            try { new FrontRun(rules,invalid); } catch(ArgumentException) { rejected=true; }
            Check(rejected,"PC14 split exceeds stock");
            Debug.Log("PC14 PASS food ties, construction, transport, migration, invalid split");
        }

        static void PreviewFood(ValleyFront p,Camera camera)
        {
            PreviewValleyDetail(p,camera);
            PreviewWildlife(p,camera);
            foreach(int cell in FoodCells)
            {
                var kind=RiverMap.FoodAt(cell);
                var game=FoodSetup(cell,1);
                var run=game.World;
                using(var view=new FrontView(p.transform,camera,run))
                {
                    var eye=FrontView.Feet(run)+Vector3.up*1.63f;
                    var point=kind==FoodKind.Fish?view.FishingPoint(cell):view.Point(cell)+Vector3.up*.83f;
                    camera.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(point-eye));
                    var selected=new HashSet<int>();
                    void Draw()=>view.Sync(.4f,BuildingKind.None,-1,false,selected,-1);
                    void Shot(string suffix)=>RiverDynastyTests.Preview(camera,"PC14-"+kind+"-"+suffix);
                    Draw();
                    Check(run.Collect(cell)==ZoneResult.Ok,"PC14 view");
                    Draw();
                    var hand=camera.GetComponentsInChildren<Transform>().Single(o=>o.name=="Hands");
                    var start=hand.localPosition;
                    Shot("start");
                    int ticks=kind==FoodKind.Berries?5:kind==FoodKind.Fish?7:6;
                    for(int i=0;i<ticks;i++) game.Step();
                    Draw();
                    Check((hand.localPosition-start).magnitude>.08f,"PC14 moving tool");
                    Shot("action");
                    while(run.GatherLeft>0) game.Step();
                    Draw();
                    Check(run.Load==2 && !camera.GetComponentsInChildren<Transform>().Any(o=>o.name=="Working arm" ||
                        o.name=="Hunting arrow" || o.name=="Picking basket"),"PC14 hide gear");
                    Shot("cargo");
                }
                Debug.Log("PC14 PASS PlayMode "+kind+" action and cargo");
            }
        }

        static void PreviewValleyDetail(ValleyFront p,Camera camera)
        {
            var run=Start().World;
            var selection=new HashSet<int>();
            using(var view=new FrontView(p.transform,camera,run))
            {
                void Frame(string name,Vector3 target)
                {
                    var eye=FrontView.Feet(run)+Vector3.up*1.63f;
                    camera.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(target-eye));
                    var hash=run.Zone.ComputeStateHash();
                    int low=0;
                    foreach(bool rich in new[]{false,true})
                    {
                        view.SetDetail(rich);
                        view.Sync(.35f,BuildingKind.None,-1,false,selection,-1);
                        int triangles=p.GetComponentsInChildren<MeshFilter>()
                            .Where(f=>f.sharedMesh!=null && f.GetComponent<MeshRenderer>()?.enabled==true)
                            .Sum(f=>(int)f.sharedMesh.GetIndexCount(0)/3);
                        if(!rich) low=triangles;
                        else Check(triangles>low,"PC15 geometry tiers");
                        Check(view.RichDetail==rich && hash==run.Zone.ComputeStateHash(),"PC15 visuals only");
                        RiverDynastyTests.Preview(camera,"PC15-"+name+(rich?"-high":"-low"));
                        Debug.Log("PC15 PASS "+name+" rich="+rich+" enabled triangles="+triangles);
                    }
                }
                void Walk(int z)
                {
                    for(int n=0;n<100 && run.Z<z;n++) run.Step(0,100);
                    Check(run.Z>=z,"PC15 corridor");
                }
                Walk(420);
                Frame("village",view.Point(Id(5,3))+Vector3.up*1.32f);
                Walk(2100);
                Frame("woods",view.Point(Id(3,11))+Vector3.up*1.6f);
                Walk(4110);
                Frame("shore",view.FishingPoint(Id(1,13)));
            }
        }

        static void PreviewWildlife(ValleyFront p,Camera camera)
        {
            var rules=ValleyFront.CrossingRules();
            var selection=new HashSet<int>();
            foreach(int cell in new[]{Id(9,1),Id(1,13)})
            {
                bool fish=RiverMap.FoodAt(cell)==FoodKind.Fish;
                var data=FoodSetup(cell,rules.depositAmounts[2]).World.Snapshot();
                if(!fish) data.z=1100;
                var run=new FrontRun(rules,data);
                using(var view=new FrontView(p.transform,camera,run))
                {
                    var target=fish?view.FishingPoint(cell):view.Point(cell)+Vector3.up*.83f;
                    void Draw()
                    {
                        var eye=FrontView.Feet(run)+Vector3.up*1.63f;
                        camera.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(target-eye));
                        view.Sync(.35f,BuildingKind.None,-1,false,selection,-1);
                    }
                    Draw();
                    var source=p.GetComponentsInChildren<Transform>().First(o=>o.name=="Resource" &&
                        (o.position-view.Point(cell)).sqrMagnitude<.01f);
                    var animal=source.GetChild(0);
                    var joint=animal.GetChild(0);
                    Check(source.childCount==3 && joint.name==(fish?"Tail":"Neck"),"PC14 animal parts");
                    if(fish)
                    {
                        var initial=joint.localRotation;
                        var pos=animal.position;
                        float angle=0;
                        for(int n=0;n<9;n++)
                        {
                            run.Step();
                            Draw();
                            angle=Mathf.Max(angle,Quaternion.Angle(initial,joint.localRotation));
                        }
                        Check(angle>15 && (pos-animal.position).magnitude>.08f,"PC14 swimming");
                        RiverDynastyTests.Preview(camera,"PC14-school");
                    }
                    else
                    {
                        for(int n=0;n<85 && Quaternion.Angle(joint.localRotation,Quaternion.identity)<90;n++)
                        { run.Step(); Draw(); }
                        Check(Quaternion.Angle(joint.localRotation,Quaternion.identity)>85,"PC14 grazing");
                        RiverDynastyTests.Preview(camera,"PC14-grazing");
                        var before=animal.position;
                        for(int i=0;i<11;i++) run.Step(0,-100);
                        Draw();
                        Check(Quaternion.Angle(joint.localRotation,Quaternion.identity)<35 &&
                            (before-animal.position).magnitude>.1f,"PC14 alert and sidestep");
                        RiverDynastyTests.Preview(camera,"PC14-alert");
                    }
                    Check(run.Zone.DepositAt(cell).Remaining==rules.depositAmounts[2] &&
                        run.Collect(cell)==ZoneResult.Ok,"PC14 visual motion preserves orders");
                }
            }
            Debug.Log("PC14 PASS PlayMode grazing, alert, school and unchanged sources");
        }
    }
}
