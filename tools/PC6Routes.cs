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

    static void Main()
    {
        var rules=JsonSerializer.Deserialize<ZoneRules>(
            File.ReadAllText("Assets/Lumen/Resources/StoneAgeM2.json"),new JsonSerializerOptions{IncludeFields=true});
        rules.RiverCrossing=true;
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
