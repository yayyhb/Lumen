// Standalone domain checks against the project's compiled Unity assembly.
using System;
using System.IO;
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
            foreach(var c in zone.Civilians) if(c.Owner==side) carried+=c.Cargo(0);
            Check(talked[i] && rested[i] && home[i],"talk, rest and return home "+side);
            Check(f.Gathered[0]>0 && f.Stock[0]+f.Spent[0]+carried==rules.startStock[0]+f.Gathered[0],
                "wood conservation "+side);
        }
    }

    static void Main()
    {
        var rules=JsonSerializer.Deserialize<ZoneRules>(
            File.ReadAllText("Assets/Lumen/Resources/StoneAgeM2.json"),new JsonSerializerOptions{IncludeFields=true});
        rules.RiverCrossing=true;
        VillageDay(rules);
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
        for(int t=0;t<4000 && !idle.Ended && !idle.Peaceful;t++)
        {
            idle.Step(0,0);
            foreach(var u in idle.Zone.Fighters)
                if(u.Owner==FactionId.Enemy && ZoneSimulation.CellZ(u.Cell)<15) crossed=true;
        }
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
    }
}
