using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Lumen.Simulation;
using Lumen.Campaign;
using Lumen.Persistence;
using static Lumen.Simulation.ZoneSimulation;

static class PC19Pass
{
    sealed class Serializer : ISaveSerializer
    {
        readonly JsonSerializerOptions options=new JsonSerializerOptions{IncludeFields=true};
        public string ToJson<T>(T value)=>JsonSerializer.Serialize(value,options);
        public T FromJson<T>(string text)=>JsonSerializer.Deserialize<T>(text,options);
    }

    static void Check(bool ok,string label)
    {
        if(!ok) throw new InvalidOperationException("PC19 "+label);
        Console.WriteLine("PC19 PASS "+label);
    }

    public static void Run(ZoneRules rules)
    {
        var json=new JsonSerializerOptions{IncludeFields=true};
        var catalog=new CampaignCatalog(JsonSerializer.Deserialize<CampaignCatalogDto>(
            File.ReadAllText("Assets/Lumen/Resources/CampaignM4.json"),json));
        var run=new FrontRun(rules,0,0,42,123456,borders:true,capture:true);
        run.CreatePeople(new PeopleState{profileName="Test",leaderName="Ari",look=new LeaderLook(),
            home=RiverScenario.Pfyn,rival=RiverScenario.Cortaillod});
        var game=new Dynasty(catalog,rules,run);
        Dynasty Load(DynastyState state)=>new Dynasty(catalog,rules,
            JsonSerializer.Deserialize<DynastyState>(JsonSerializer.Serialize(state,json),json));

        Dynasty Reach(Dynasty d,bool won,bool pass)
        {
            var s=d.Export();
            if(won)
            {
                s.active.zone.outcome=1;
                s.active.zone.outcomeTriggeredCount=1;
                s.active.zone.outcomeTick=0;
            }
            if(pass)
            {
                int cell=d.World.Zone.Valley.PassCell;
                s.active.x=CellX(cell)*300;
                s.active.z=CellZ(cell)*300;
            }
            return Load(s);
        }
        game=Reach(game,true,false);
        Check(game.PrepareTravel(game.Plan(),0,0)==null,"no remote departure");
        for(int count=0;count<=2;count++)
        {
            var valley=Reach(game,true,true);
            if(count==1)
            {
                var married=valley.Export();
                married.active.people.stage=BondStage.Married;
                married.active.people.companion=valley.World.Zone.Civilians.First(c=>c.Owner==FactionId.Player).Id;
                married.active.people.store=valley.World.Zone.PrimaryStoreOf(FactionId.Player).Id;
                valley=Load(married);
                Check(valley.WelcomeChild(valley.World.LeaderId,"Eno",false),"child in valley");
            }
            for(int i=0;i<6;i++) valley.Step(100,0);
            for(int i=0;i<6;i++) valley.Step(-100,0);
            var trip=valley.Plan();
            trip.extraWorkers=count;
            var high=valley.PrepareTravel(trip,0,0);
            high=Load(high.Export());
            Check(high.World.Zone.Valley.Highland && high.World.Zone.MapHeight==201 &&
                high.World.Zone.ActiveCivilianCount(FactionId.Player)==3+count,"highland party "+count);
            Check(Reach(high,false,true).PrepareVisit()==null,"victory required");
            high=Reach(high,true,true);
            var state=high.Export();
            state.road.settlements[0].stock[0]=rules.baseCapacity;
            high=Load(state);
            high.Road.SetExports(0,true);
            for(int i=0;i<catalog.Legacy.stepIntervalTicks;i++) high.Step();
            Check(high.Road.Pending==1,"one export on road");
            var disk=new InMemorySaveStorage();
            var save=new DynastySave("test",disk,new Serializer(),catalog,rules);
            save.Write(high,0,9,false);
            var visit=high.PrepareVisit();
            disk.NextFault=WriteFaultMode.TruncateTempWrite;
            try { save.Write(visit,0,9,false); throw new InvalidOperationException("missing write failure"); }
            catch(IOException) { }
            var restored=save.Load(out _);
            Check(!restored.Visiting && restored.Road.Pending==1,"failed transition keeps highland and shipment");
            Check(visit.Visiting && visit.ViewWorld.Zone.Valley.Key==123456 &&
                visit.ViewWorld.Zone.ExportSnapshot().trailGrid==valley.World.Zone.ExportSnapshot().trailGrid &&
                visit.ViewWorld.Zone.Buildings.Count==valley.World.Zone.Buildings.Count &&
                visit.ViewWorld.Zone.ExportSnapshot().land==valley.World.Zone.ExportSnapshot().land,"home valley");
            visit.Road.SetExports(0,false);
            visit.Step(100,0);
            save.Write(visit,0,9,false);
            var copy=save.Load(out _);
            Check(copy.Visiting && copy.ViewWorld.X==visit.ViewWorld.X && !copy.Road.Exports(0),"visit save");
            int amount=copy.Export().road.cargo[0].goods[0];
            var control=copy.Export();
            control.road.cargo=Array.Empty<TradeTransactionDto>();
            var local=Load(control);
            for(int i=1;i<catalog.Legacy.routeTravelTicks;i++) { copy.Step(); local.Step(); }
            int stock=local.World.Camp.Stock[0];
            var back=Load(copy.PrepareVisit().Export());
            Console.WriteLine($"PC19 wood {stock} + {amount}, actual {back.World.Camp.Stock[0]}, pending {back.Road.Pending}");
            if(count==1) Check(back.Heir?.name=="Eno" && back.World.Bond==BondStage.Married,"family on return");
            Check(!back.Visiting && back.Road.Pending==0 && amount>0 &&
                back.World.Camp.ExternalReceived[0]==local.World.Camp.ExternalReceived[0]+amount &&
                back.World.Camp.Stock[0]==stock+amount,"exactly once on return");
            back.Step();
            local.Step();
            Check(back.World.Camp.Stock[0]==local.World.Camp.Stock[0]+amount,"no duplicate");
        }
    }
}
