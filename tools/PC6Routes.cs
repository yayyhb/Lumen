// Standalone domain checks against the project's compiled Unity assembly.
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Lumen.Simulation;
using Lumen.AI;

static class PC6Routes
{
    static void Check(bool success,string label)
    {
        if(!success) throw new InvalidOperationException(label);
        Console.WriteLine("PC6 PASS "+label);
    }

    static void Walk(FrontRun run,int x,int z)
    {
        for(int i=0;i<8;i++) run.Step(x*71,z*71);
        run.Step(x*24,z*24);
    }

    // Let both villages compete for one wood source each. No synthetic stocks or time skips.
    static void VillageDay(ZoneRules rules)
    {
        var zone=new ZoneSimulation(rules,0,0);
        foreach(var side in new[]{FactionId.Player,FactionId.Enemy})
        {
            int plot=side==FactionId.Player?ZoneSimulation.Id(5,1):ZoneSimulation.Id(19,31);
            Check(zone.Execute(new ZoneCommand{Actor=side,Kind=ZoneCommandKind.Build,
                BuildingKind=BuildingKind.Home,Cell=plot})==ZoneResult.Ok,"hut "+side);
        }
        foreach(var c in zone.Civilians)
            if(zone.Execute(new ZoneCommand{Actor=c.Owner,Kind=ZoneCommandKind.AssignWorker,
                EntityId=c.Id,ResourceIndex=0})!=ZoneResult.Ok) throw new InvalidOperationException("priority");
        var talked=new bool[2];
        var rested=new bool[2];
        var home=new bool[2];
        ZoneSimulation copy=null;
        int day=ZoneSimulation.PeriodSeconds*4*rules.tickHz;
        for(int tick=1;tick<=day;tick++)
        {
            zone.Advance();
            if(tick==day/4+2) copy=ZoneSimulation.RestoreFromSnapshot(rules,zone.ExportSnapshot());
            else if(copy!=null) copy.Advance();
            foreach(var c in zone.Civilians)
            {
                int side=(int)c.Owner;
                var action=zone.ActivityOf(c);
                talked[side]|=action==VillageActivity.Talking;
                rested[side]|=action==VillageActivity.Resting;
                home[side]|=action==VillageActivity.AtHome;
                if(c.Task==CivilianJob.Idle && zone.Sectors[zone.SectorAt(c.Cell)].Owner!=c.Owner)
                    throw new InvalidOperationException("idle walk left the village");
            }
        }
        Check(zone.VillageDay==2 && zone.Period==VillagePeriod.Morning &&
            copy.ComputeStateHash()==zone.ComputeStateHash(),"day rollover, restored path and stock");
        foreach(var side in new[]{FactionId.Player,FactionId.Enemy})
        {
            int i=(int)side;
            var f=zone.Faction(side);
            int carried=0;
            int housed=0;
            foreach(var c in zone.Civilians)
            {
                if(c.Owner!=side) continue;
                carried+=c.Cargo(0);
                var homeBuilding=zone.HomeOf(c);
                if(homeBuilding==null) continue;
                if(homeBuilding.Owner!=side || copy.HomeOf(copy.CivilianById(c.Id))?.Id!=homeBuilding.Id)
                    throw new InvalidOperationException("home changed after load "+side);
                housed++;
            }
            Check(housed==zone.ActiveCivilianCount(side)+zone.Children(side) && housed>=4 &&
                zone.AdultCapacity(side)==6,"saved places "+side);
            Check(talked[i] && rested[i] && home[i],"talk, rest and return home "+side);
            Check(f.Gathered[0]>0 && f.Stock[0]+f.Spent[0]+carried==rules.startStock[0]+f.Gathered[0],
                "wood conservation "+side);
        }
    }

    static void Encounters(ZoneRules rules)
    {
        var sample=new ZoneSimulation(rules,0,0).ExportSnapshot();
        sample.civilians[0].from=ZoneSimulation.Id(2,2);
        sample.civilians[0].travelLeft=1;
        var third=sample.civilians[4];
        third.cell=third.from=third.target=ZoneSimulation.Id(7,2);
        int pairs=0;
        for(int seed=1;seed<=64;seed++)
        {
            sample.rngStateHex=seed.ToString("X");
            var zone=ZoneSimulation.RestoreFromSnapshot(rules,sample);
            zone.Advance();
            if(zone.Civilians[0].PartnerId!=0) pairs++;
        }
        Check(pairs==32,"32 accepted encounters across 64 controlled RNG states");
        sample.civilians[0].from=sample.civilians[0].cell;
        sample.civilians[0].travelLeft=0;
        sample.factions[0].stock[0]=rules.baseCapacity;
        foreach(var c in sample.civilians) c.preferredResource=0;
        var idle=ZoneSimulation.RestoreFromSnapshot(rules,sample);
        for(int i=0;i<80;i++) idle.Advance();
        Check(idle.Civilians[0].PartnerId!=idle.Civilians[2].Id,"no pair roll for standing together");

        var run=new FrontRun(rules,0,0);
        run.CreatePeople(new PeopleState{profileName="Test",leaderName="Ari",look=new LeaderLook(),
            home=RiverScenario.Pfyn,rival=RiverScenario.Cortaillod});
        var state=run.Snapshot();
        state.x=900;
        state.z=480;
        state.zone.civilians[0].from=ZoneSimulation.Id(2,2);
        state.zone.civilians[0].travelLeft=1;
        state.zone.rngStateHex="2A";
        run=new FrontRun(rules,state);
        Check(run.Village(VillageAction.Meet,3)==ZoneResult.Ok,"leader introduction before encounter");
        run=new FrontRun(rules,run.Snapshot());
        run.Step();
        Check(run.Companion==3 && run.Zone.CivilianById(3).PartnerId==0,"companion protected after load");
    }

    static void Households(ZoneRules rules)
    {
        const FactionId own=FactionId.Player;
        var village=new ZoneSimulation(rules,0,0);
        var stock=village.ExportSnapshot();
        stock.factions[0].stock=new[]{18,18,18,18};
        village=ZoneSimulation.RestoreFromSnapshot(rules,stock);
        foreach(int plot in new[]{ZoneSimulation.Id(5,1),ZoneSimulation.Id(3,1),ZoneSimulation.Id(7,3),ZoneSimulation.Id(3,5)})
            Check(village.Execute(new ZoneCommand{Actor=own,Kind=ZoneCommandKind.Build,
                BuildingKind=BuildingKind.Home,Cell=plot})==ZoneResult.Ok,"new place "+plot);
        Check(village.ActiveCivilianCount(own)==3 && village.AdultCapacity(own)==4,"unfinished huts grant no beds");
        ZoneSimulationDto birth=null;
        int maxChildren=0;
        for(int i=0;i<6*village.DayTicks;i++)
        {
            village.Advance();
            int n=village.Children(own);
            maxChildren=Math.Max(maxChildren,n);
            if(n>0 && birth==null) birth=village.ExportSnapshot();
            if(village.ActiveCivilianCount(own)+n>12) throw new InvalidOperationException("overflow");
            if(i%100==0) village=ZoneSimulation.RestoreFromSnapshot(rules,village.ExportSnapshot());
        }
        Check(maxChildren>0 && village.AdultCapacity(own)==12 && village.ActiveCivilianCount(own)==12 && village.Children(own)==0,
            "natural encounters, peak children "+maxChildren+", twelve working adults after growth");
        var person=birth.civilians.First(c=>c.dependent && c.owner==0);
        int cell=ZoneSimulation.Id(4,2);
        birth.fighters=new[]{new FighterDto{id=birth.nextEntityId++,owner=1,cell=cell,from=cell,
            anchorCell=cell,targetCell=cell,hp=10,maxHp=10,targetUnitId=-1,groupId=1}};
        var invasion=ZoneSimulation.RestoreFromSnapshot(rules,birth);
        invasion.Advance();
        var after=ZoneSimulation.RestoreFromSnapshot(rules,invasion.ExportSnapshot());
        Check(after.Outcome==ZoneOutcome.Defeat && after.CivilianById(person.id).Task==CivilianJob.Fleeing &&
            after.Children(own)==0 && after.ActiveCivilianCount(own)==0 &&
            after.Buildings.All(b=>b.Owner==FactionId.Enemy && (b.SectorId!=0 || b.NextResidentTick==0)),
            "capture, flight and cancelled reservations");
    }

    static void FoodOrders(ZoneRules rules)
    {
        const FactionId own=FactionId.Player;
        foreach(var cell in new[]{ZoneSimulation.Id(1,1),ZoneSimulation.Id(1,13),ZoneSimulation.Id(9,1)})
        {
            var data=new ZoneSimulation(rules,0,0).ExportSnapshot();
            var source=data.deposits.Single(d=>d.cell==cell);
            data.sectorOwners[source.sectorId]=(int)own;
            foreach(var d in data.deposits) if(d.resourceIndex==2) d.remaining=d.cell==cell?1:0;
            foreach(var c in data.civilians) c.preferredResource=2;
            var zone=ZoneSimulation.RestoreFromSnapshot(rules,data);
            var kind=RiverMap.FoodAt(cell);
            int before=zone.Faction(own).Food(kind);
            bool carried=false;
            for(int t=0;t<220 && zone.Faction(own).Food(kind)==before;t++)
            {
                zone.Advance();
                if(carried || zone.DepositAt(cell).Remaining>0) continue;
                zone=ZoneSimulation.RestoreFromSnapshot(rules,zone.ExportSnapshot());
                var worker=zone.Civilians.Single(c=>c.Owner==own && c.Task==CivilianJob.Deliver && c.Cargo(2)==1);
                carried=worker.FoodCargo==kind && zone.DepositAt(cell).LastHarvest==zone.Tick;
                var observation=new FrontRun(rules,0,0).Snapshot();
                observation.zone=zone.ExportSnapshot();
                var leader=new FrontRun(rules,observation);
                Check(leader.IncomingFood(kind)==1 && Enum.GetValues<FoodKind>().Sum(leader.IncomingFood)==1,
                    "PC14 incoming food tracks worker "+kind);
            }
            Check(carried && zone.Faction(own).Food(kind)==before+1 && zone.Faction(own).Incoming[2]==0,
                "PC14 worker pickup, load and delivery "+kind);
        }

        var state=new ZoneSimulation(rules,0,0).ExportSnapshot();
        foreach(var c in state.civilians) c.preferredResource=0;
        var stock=state.factions[0];
        stock.stock[2]=5;
        stock.fish=stock.meat=2;
        stock.stock[3]=3;
        var village=ZoneSimulation.RestoreFromSnapshot(rules,state);
        int site=ZoneSimulation.Id(5,1);
        Check(village.Execute(new ZoneCommand{Actor=own,Kind=ZoneCommandKind.Build,
            BuildingKind=BuildingKind.Barracks,Cell=site})==ZoneResult.Ok,"PC14 barracks order");
        var barracks=village.BuildingAt(site);
        for(int i=0;i<220 && barracks.UnderConstruction;i++) village.Advance();
        var f=village.Faction(own);
        Check(village.Execute(new ZoneCommand{Actor=own,Kind=ZoneCommandKind.Build,BuildingKind=BuildingKind.Home,
            Cell=ZoneSimulation.Id(3,1)})==ZoneResult.Ok && f.AvailableFood(FoodKind.Fish)==1 &&
            f.Food(FoodKind.Fish)==2,"PC14 hut locks fish");
        Check(village.Execute(new ZoneCommand{Actor=own,Kind=ZoneCommandKind.TrainUnit,
            UnitKind=UnitKind.Melee,EntityId=barracks.Id})==ZoneResult.Ok && f.Food(FoodKind.Meat)==1 &&
            f.Stock[2]==4 && f.Free(2)==3 && f.Food(FoodKind.Fish)==2,"PC14 training spends free meat");
    }

    static void ValleyFishing(ZoneRules rules)
    {
        var sides=new[]{FactionId.Player,FactionId.Enemy};
        for(int key=1;key<=5;key++)
        {
            var zone=new ZoneSimulation(rules,0,0,valleyKey:key);
            var state=zone.ExportSnapshot();
            // Exhaust berries in the fixture so assigned carriers must seek fish after expansion.
            foreach(var d in state.deposits)
                if(d.resourceIndex==2 && zone.FoodAt(d.cell)==FoodKind.Berries) d.remaining=0;
            foreach(var c in state.civilians) c.preferredResource=2;
            zone=ZoneSimulation.RestoreFromSnapshot(rules,state);
            foreach(var owner in sides)
            {
                int home=zone.Buildings.First(b=>b.Owner==owner).SectorId;
                var fish=zone.Deposits.First(d=>d.ResourceIndex==2 && zone.FoodAt(d.Cell)==FoodKind.Fish &&
                    zone.AreSectorsAdjacent(home,d.SectorId));
                int plot=Enumerable.Range(0,zone.MapCells).Where(cell=>zone.SectorAt(cell)==fish.SectorId &&
                    zone.ValidateBuild(owner,BuildingKind.CivilOutpost,cell)==ZoneResult.Ok)
                    .OrderBy(cell=>ZoneSimulation.Manhattan(cell,fish.Cell)).First();
                if(zone.Execute(new ZoneCommand{Actor=owner,Kind=ZoneCommandKind.Build,
                    BuildingKind=BuildingKind.CivilOutpost,Cell=plot})!=ZoneResult.Ok) throw new InvalidOperationException("outpost");
            }
            bool restored=false;
            for(int t=0;t<1500 && sides.Any(s=>zone.Faction(s).Food(FoodKind.Fish)==0);t++)
            {
                zone.Advance();
                if(!restored && zone.Civilians.Any(c=>c.FoodCargo==FoodKind.Fish && c.Cargo(2)==1))
                {
                    zone=ZoneSimulation.RestoreFromSnapshot(rules,zone.ExportSnapshot());
                    restored=true;
                }
            }
            Check(restored && sides.All(s=>zone.Faction(s).Food(FoodKind.Fish)>0),"PC16 outposts, fish delivery both sides "+key);
        }
    }

    static void Main()
    {
        var rules=JsonSerializer.Deserialize<ZoneRules>(
            File.ReadAllText("Assets/Lumen/Resources/StoneAgeM2.json"),new JsonSerializerOptions{IncludeFields=true});
        rules.RiverCrossing=true;
        ValleyFishing(rules);
        FoodOrders(rules);
        VillageDay(rules);
        Encounters(rules);
        Households(rules);
        var run=new FrontRun(rules,0,0);
        var zone=run.Zone;
        const FactionId own=FactionId.Player;
        int start=ZoneSimulation.Id(4,1), goal=ZoneSimulation.Id(6,1);
        Check(zone.RiverStep(own,start,goal)==ZoneSimulation.Id(5,0),"equal routes before traffic");
        for(int n=0;n<4;n++) run.Step(0,100);
        run.Step(0,51);
        for(int n=0;n<4;n++)
        {
            Walk(run,1,1);
            Walk(run,1,-1);
            Walk(run,-1,1);
            Walk(run,-1,-1);
        }
        Check(zone.RiverStep(own,start,goal)==ZoneSimulation.Id(5,2),"prefer walked diagonal");
        Check(zone.RiverStep(FactionId.Enemy,start,goal)==ZoneSimulation.Id(4,0),"unseen path gives no advantage");
        Check(ZoneSimulation.TravelTicks(start,ZoneSimulation.Id(5,2),4)==6,"diagonal duration");
        var idle=new FrontRun(rules,0,0);
        bool crossed=false;
        bool sawWorkshop=false,sawBarracks=false;
        int frontier=-1;
        bool opened=false;
        for(int t=0;t<4000 && !idle.Ended && !idle.Peaceful;t++)
        {
            idle.Step(0,0);
            foreach(var site in idle.Zone.Buildings)
            {
                if(site.Owner!=FactionId.Enemy || !site.UnderConstruction) continue;
                sawWorkshop|=site.Kind==BuildingKind.Workshop && site.BuildWork>0;
                sawBarracks|=site.Kind==BuildingKind.Barracks && site.BuildWork>0;
                if(site.IsOutpost && frontier<0) frontier=site.Id;
                if(site.IsTraining || (site.WorkerId!=-1 && !idle.Zone.CivilianById(site.WorkerId).IsBuilder))
                    throw new InvalidOperationException("AI used unfinished "+site.Kind);
            }
            if(frontier>=0)
            {
                var post=idle.Zone.BuildingById(frontier);
                var sector=idle.Zone.Sectors[post.SectorId];
                if(post.UnderConstruction && (sector.Owner!=FactionId.None || sector.PendingOutpost!=post))
                    throw new InvalidOperationException("AI gained territory before completion");
                opened|=!post.UnderConstruction && sector.Owner==FactionId.Enemy && sector.PendingOutpost==null;
            }
            foreach(var u in idle.Zone.Fighters)
                if(u.Owner==FactionId.Enemy && ZoneSimulation.CellZ(u.Cell)<15) crossed=true;
        }
        Check(sawWorkshop && sawBarracks,"AI built workshop and barracks in stages");
        Check(opened,"AI reserved, built and opened a frontier sector");
        Check(crossed,"AI crossed the river");
        Console.WriteLine("Idle player at tick "+idle.Zone.Tick+" / "+idle.Zone.Outcome);
        bool victory=false;
        foreach(AiPersonality profile in Enum.GetValues(typeof(AiPersonality)))
        {
            var battle=new FrontRun(rules,0,0);
            var controller=new ZoneAiController(own,profile);
            for(int t=0;t<4000 && !battle.Ended && !battle.Peaceful;t++)
            {
                controller.Step(battle.Zone);
                battle.Step(0,0);
            }
            Console.WriteLine("Simulated "+profile+" at tick "+battle.Zone.Tick+" / "+battle.Zone.Outcome);
            if(battle.Peaceful) victory=true;
        }
        Check(victory,"south bank victory reachable");
        bool north=false,south=false;
        foreach(AiPersonality profile in Enum.GetValues(typeof(AiPersonality)))
        {
            int key=123456+(int)profile;
            var battle=new FrontRun(rules,0,profile,valleyKey:key);
            var controller=new ZoneAiController(own,profile);
            for(int t=0;t<5000 && !battle.Ended && !battle.Peaceful;t++)
            {
                var sim=battle.Zone;
                controller.Step(sim);
                battle.Step();
                foreach(var unit in sim.Fighters)
                {
                    int z=ZoneSimulation.CellZ(unit.Cell)-sim.Valley.Middle;
                    north|=unit.Owner==own && z>1;
                    south|=unit.Owner==FactionId.Enemy && z< -1;
                }
            }
            Console.WriteLine("PC16 simulated "+profile+" map "+key+" tick "+battle.Zone.Tick+" / "+battle.Zone.Outcome);
        }
        Check(north && south,"PC16 crossings in both directions across generated battles");
    }
}
