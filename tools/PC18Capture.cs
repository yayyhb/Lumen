using System;
using System.Linq;
using Lumen.Simulation;
using static Lumen.Simulation.ZoneSimulation;

static class PC18Capture
{
    const FactionId Own=FactionId.Player,Rival=FactionId.Enemy;
    const int Key=123456;
    static void Check(bool ok,string label)
    {
        if(!ok) throw new InvalidOperationException("PC18 "+label);
        Console.WriteLine("PC18 PASS "+label);
    }

    static FighterDto Guard(ZoneSimulationDto data,FactionId side,int cell)
    {
        return new FighterDto{id=data.nextEntityId++,owner=(int)side,cell=cell,from=cell,anchorCell=cell,
            targetCell=cell,order=(int)UnitOrder.Defend,hp=100,maxHp=100,targetUnitId=-1,kind=(int)UnitKind.Melee};
    }

    public static void Run(ZoneRules rules)
    {
        ZoneSimulation Fresh()=>new ZoneSimulation(rules,0,0,valleyKey:Key,borders:true,capture:true);
        ZoneSimulation Load(ZoneSimulationDto data)=>RestoreFromSnapshot(rules,data);
        var zone=Fresh();
        var store=zone.Buildings.Single(b=>b.Owner==Rival && b.Kind==BuildingKind.Store);
        var huts=zone.Buildings.Where(b=>b.Owner==Rival && b.Kind==BuildingKind.Home).ToArray();
        void Advance(int ticks)
        {
            for(int i=0;i<ticks;i++) zone.Advance();
        }
        void Send(int cell)
        {
            var s=zone.ExportSnapshot();
            s.fighters=new[]{Guard(s,Own,DoorOf(cell))};
            zone=Load(s);
        }
        BuildingEntity Get(int cell)=>zone.BuildingAt(cell);
        int h=huts[0].Cell;
        Check(zone.IndividualCapture && zone.CaptureTicks(BuildingKind.Home)==50 &&
            zone.CaptureTicks(BuildingKind.CivilOutpost)==80 && zone.CaptureTicks(BuildingKind.Workshop)==80 &&
            zone.CaptureTicks(BuildingKind.Barracks)==120 && zone.CaptureTicks(BuildingKind.MilitaryOutpost)==150 &&
            zone.CaptureTicks(BuildingKind.Store)==200,"six capture times");
        Send(h);
        Advance(23);
        var state=zone.ExportSnapshot();
        state.fighters=new[]{state.fighters[0],Guard(state,Rival,h+Width)};
        zone=Load(state);
        Advance(15);
        Check(Get(h).CaptureWork==23 && Get(h).Capture==CaptureStatus.Defended,"defence holds progress");
        state=zone.ExportSnapshot();
        state.fighters=Array.Empty<FighterDto>();
        zone=Load(state);
        Advance(130);
        Check(Get(h).CaptureWork==23 && Get(h).Capture==CaptureStatus.Vacant,"withdrawal retains work");
        Send(h);
        Advance(26);
        Check(Get(h).Owner==Rival && Get(h).CaptureWork==49,"no early transfer");
        var before=Enumerable.Range(0,zone.MapCells).Select(zone.OwnerAt).ToArray();
        zone.Advance();
        Check(Get(h).Owner==Own && zone.OwnerAt(h)==Own && Get(store.Cell).Owner==Rival &&
            Get(huts[1].Cell).Owner==Rival && Enumerable.Range(0,zone.MapCells).All(i=>i==h || before[i]==zone.OwnerAt(i)),
            "only one footprint changes");
        zone=Load(zone.ExportSnapshot());
        Check(!zone.Civilians.Any(c=>c.IsActive && c.HomeId==Get(h).Id),"residents released");

        zone=Fresh();
        Send(store.Cell);
        Advance(200);
        Check(zone.EnemyBroken && zone.Outcome==ZoneOutcome.Ongoing && zone.Buildings.Count(b=>b.Owner==Rival)==2 &&
            !zone.Civilians.Any(c=>c.Owner==Rival && c.IsActive),"military victory leaves two huts");
        Send(h);
        Advance(50);
        Check(zone.Outcome==ZoneOutcome.Ongoing && zone.Buildings.Count(b=>b.Owner==Rival)==1,"one hut remains");
        var saved=zone.ExportSnapshot();
        var hash=zone.ComputeStateHash();
        zone=Load(saved);
        Check(hash==zone.ComputeStateHash() && zone.EnemyBroken,"reload between huts");
        Send(huts[1].Cell);
        Advance(49);
        Check(zone.Outcome==ZoneOutcome.Ongoing,"last tick still pending");
        Advance(5);
        Check(zone.Outcome==ZoneOutcome.Victory && zone.OutcomeTriggeredCount==1 &&
            zone.Buildings.All(b=>b.Owner==Own),"last hut triggers exactly one victory");
        zone=Load(zone.ExportSnapshot());
        Advance(5);
        Check(zone.OutcomeTriggeredCount==1,"victory stable after reload");

        zone=Fresh();
        var ownStore=zone.Buildings.Single(b=>b.Owner==Own && b.Kind==BuildingKind.Store);
        state=zone.ExportSnapshot();
        state.fighters=new[]{Guard(state,Rival,DoorOf(ownStore.Cell))};
        zone=Load(state);
        Advance(200);
        Check(zone.Outcome==ZoneOutcome.Defeat && zone.Buildings.Any(b=>b.Owner==Own),"own defeat unchanged");

        var run=new FrontRun(rules,0,0,valleyKey:Key,borders:true,capture:true);
        var front=run.Snapshot();
        front.x=CellX(h)*300;
        front.z=CellZ(DoorOf(h))*300;
        run=new FrontRun(rules,front);
        for(int i=0;i<50;i++) run.Step();
        Check(run.Zone.BuildingAt(h).Owner==Own,"leader automatically captures");

        zone=Fresh();
        int tower=Enumerable.Range(0,zone.MapCells).First(i=>zone.OwnerAt(i)==Rival &&
            zone.ValidateBuild(Rival,BuildingKind.MilitaryOutpost,i)==ZoneResult.Ok);
        var cmd=new ZoneCommand{Actor=Rival,Kind=ZoneCommandKind.Build,BuildingKind=BuildingKind.MilitaryOutpost,Cell=tower};
        Check(zone.Execute(cmd)==ZoneResult.Ok,"tower construction started");
        for(int i=0;i<500 && Get(tower).BuildWork<9;i++) zone.Advance();
        int work=Get(tower).BuildWork;
        Check(work==9,"delivered and partially built");
        state=zone.ExportSnapshot();
        // Preload all but one tick to isolate the transfer from construction finishing.
        state.buildings.Single(b=>b.cell==tower).captureWork=149;
        state.fighters=new[]{Guard(state,Own,DoorOf(tower))};
        zone=Load(state);
        zone.Advance();
        Check(Get(tower).Captured && Get(tower).BuildWork==work+1 && Get(tower).Owner==Own &&
            Get(tower).ConstructionState==ConstructionState.Supplied && Get(tower).WorkerId==-1,
            "tower keeps delivered supplies and work");
        zone=Load(zone.ExportSnapshot());
        before=Enumerable.Range(0,zone.MapCells).Select(zone.OwnerAt).ToArray();
        for(int i=0;i<1200 && Get(tower).UnderConstruction;i++) zone.Advance();
        Check(!Get(tower).UnderConstruction && Enumerable.Range(0,zone.MapCells).All(i=>before[i]==zone.OwnerAt(i)),
            "captured tower completion cannot expand");

        zone=Fresh();
        int site=Enumerable.Range(0,zone.MapCells).Where(i=>zone.ValidateBuild(Rival,BuildingKind.Workshop,i)==ZoneResult.Ok)
            .OrderByDescending(i=>Manhattan(i,store.Cell)).First();
        Check(zone.Execute(new ZoneCommand{Actor=Rival,Kind=ZoneCommandKind.Build,BuildingKind=BuildingKind.Workshop,
            Cell=site})==ZoneResult.Ok,"workshop ordered");
        for(int i=0;i<200 && Get(site).ConstructionState!=ConstructionState.InTransit;i++) zone.Advance();
        var courier=zone.CivilianById(Get(site).WorkerId);
        Check(courier!=null && courier.Task==CivilianJob.SupplySite && courier.Cargo(0)>0,"supplies in transit");
        state=zone.ExportSnapshot();
        state.buildings.Single(b=>b.cell==site).captureWork=79;
        state.fighters=new[]{Guard(state,Own,DoorOf(site))};
        zone=Load(state);
        zone.Advance();
        Check(Get(site).Owner==Own && Get(site).ConstructionState==ConstructionState.NeedsStock &&
            !zone.CivilianById(courier.Id).IsActive && zone.Faction(Rival).FledCargo[0]==courier.Cargo(0),
            "undelivered supplies leave with former carrier");
        zone=Load(zone.ExportSnapshot());
        int wood=zone.Faction(Own).Spent[0];
        for(int i=0;i<1400 && Get(site).UnderConstruction;i++) zone.Advance();
        Check(!Get(site).UnderConstruction && zone.Faction(Own).Spent[0]-wood==courier.Cargo(0),
            "new owner supplies workshop once");

        zone=Fresh();
        state=zone.ExportSnapshot();
        var affected=state.buildings.Where(b=>b.owner==(int)Rival).ToArray();
        foreach(var b in affected) b.captureWork=zone.CaptureTicks((BuildingKind)b.kind)-1;
        state.fighters=affected.Select(b=>Guard(state,Own,DoorOf(b.cell))).ToArray();
        zone=Load(state);
        zone.Advance();
        Check(zone.Outcome==ZoneOutcome.Victory && zone.OutcomeTriggeredCount==1,"simultaneous final captures");

        zone=Fresh();
        state=zone.ExportSnapshot();
        state.buildings[0].captureWork=zone.CaptureTicks((BuildingKind)state.buildings[0].kind);
        bool rejected=false;
        try { Load(state); } catch(ArgumentException) { rejected=true; }
        Check(rejected,"reject invalid capture ticks");
    }
}
