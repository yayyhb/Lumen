using System;
using System.Linq;
using Lumen.Simulation;
using Lumen.Persistence;
using UnityEngine;
using static Lumen.Simulation.ZoneSimulation;

namespace Lumen.Editor
{
    public static partial class RiverCrossingTests
    {
        static ZoneCommand PlaceHut(int cell)=>new ZoneCommand{Kind=ZoneCommandKind.Build,
            BuildingKind=BuildingKind.Home,Cell=cell,Actor=FactionId.Player};

        static void TestConstruction(DynastySave save)
        {
            var game=Start();
            var run=game.World;
            var z=run.Zone;
            int cell=Id(5,1);
            var cost=z.Rules.homeCost;
            var stock=(int[])run.Camp.Stock.Clone();
            var prior=z.ExportSnapshot();
            prior.constructionVersion=0;
            Check(RestoreFromSnapshot(z.Rules,prior).AdultCapacity(FactionId.Player)==4,"PC10 old homes");
            Check(run.Command(PlaceHut(cell))==ZoneResult.Ok && run.Command(PlaceHut(cell))==ZoneResult.Occupied,
                "PC10 one site");
            var hut=z.BuildingAt(cell);
            Check(run.Camp.Stock.SequenceEqual(stock) && run.Camp.Reserved.SequenceEqual(cost) &&
                hut.HutState==HutState.Reserved && hut.NextResidentTick==0 &&
                z.AdultCapacity(FactionId.Player)==4,"PC10 reservation before work");
            Check(run.Command(PlaceHut(Id(3,1)))==ZoneResult.Cost,"PC10 cannot spend reserved tool");
            void RoundTrip()
            {
                save.Write(game,0,9,false);
                var loaded=save.Load(out _);
                Check(loaded.World.Zone.ComputeStateHash()==z.ComputeStateHash(),"PC10 load "+hut.HutState);
            }
            RoundTrip();
            game.Step();
            Check(z.CivilianById(hut.WorkerId)?.Task==CivilianJob.FetchHut,"PC10 adult assigned");
            RoundTrip();
            game.Step();
            var worker=z.CivilianById(hut.WorkerId);
            Check(hut.HutState==HutState.InTransit && worker.Task==CivilianJob.SupplyHut &&
                run.Camp.Reserved.All(r=>r==0) && Enumerable.Range(0,4).All(i=>
                    worker.Cargo(i)==cost[i] && run.Camp.Stock[i]==stock[i]-cost[i]),"PC10 single pickup");
            RoundTrip();
            var bad=z.ExportSnapshot();
            bad.civilians.Single(c=>c.id==worker.Id).bag[0]++;
            bool rejected=false;
            try { RestoreFromSnapshot(z.Rules,bad); } catch(ArgumentException) { rejected=true; }
            Check(rejected,"PC10 invalid shipment");
            for(int i=0;i<100 && !z.BuilderPresent(hut);i++) game.Step(0,0,hut.Id);
            Check(z.BuilderPresent(hut) && hut.HutWork==0 && run.Camp.Spent.SequenceEqual(cost) &&
                Enumerable.Range(0,4).All(i=>worker.Cargo(i)==0),"PC10 delivered once");
            save.Write(game,0,9,false);
            var solo=save.Load(out _);
            int workStart=z.Tick;
            for(int i=0;i<10;i++) game.Step(0,0,hut.Id);
            Check(hut.HutWork==20 && run.HelpingHut==hut.Id,"PC10 double speed");
            game.Step();
            Check(hut.HutWork==21 && run.HelpingHut==-1,"PC10 release");
            var away=solo.World.Snapshot();
            away.x=600;
            var far=new FrontRun(z.Rules,away);
            far.Step(0,0,hut.Id);
            Check(far.HelpingHut==-1 && far.Zone.BuildingAt(cell).HutWork==1,"PC10 range");
            RoundTrip();
            var copy=save.Load(out _);
            Check(copy.World.HelpingHut==-1,"PC10 no held key after load");
            while(hut.UnderConstruction && z.Tick-workStart<=z.HutWorkTicks)
            {
                game.Step(0,0,hut.Id);
                copy.Step(0,0,hut.Id);
            }
            Check(z.Tick-workStart==z.HutWorkTicks/2+1 && z.ComputeStateHash()==copy.World.Zone.ComputeStateHash() &&
                hut.NextResidentTick>z.Tick && z.AdultCapacity(FactionId.Player)==6 && hut.WorkerId==-1,
                "PC10 help, save, beds");
            for(int i=0;i<z.HutWorkTicks-1;i++) solo.Step();
            Check(solo.World.Zone.AdultCapacity(FactionId.Player)==4,"PC10 no early beds");
            solo.Step();
            Check(solo.World.Zone.AdultCapacity(FactionId.Player)==6 && solo.World.Camp.Spent.SequenceEqual(cost),
                "PC10 autonomous completion");
            Debug.Log("PC10 PASS reservation, transport, 120 ticks alone, 61 with one release, save and valid housing");
            foreach(var state in new[]{HutState.Reserved,HutState.InTransit,HutState.Supplied})
                TestHutCapture(state);
            TestLastSector();
        }

        static void TestLastSector()
        {
            var rules=ValleyFront.CrossingRules();
            var data=Start().World.Zone.ExportSnapshot();
            FighterDto At(int owner,int tile)=>new FighterDto{id=data.nextEntityId++,owner=owner,cell=tile,
                from=tile,anchorCell=tile,targetCell=tile,hp=10,maxHp=10,targetUnitId=-1,groupId=owner+1};
            data.fighters=new[]{At(0,Id(4,12)),At(1,Id(4,2))};
            var zone=RestoreFromSnapshot(rules,data);
            zone.Advance();
            var side=FactionId.Player;
            Check(zone.Outcome==ZoneOutcome.Ongoing && zone.GetAiObservation(side).OwnedSectors.Count==0,
                "PC10 last sector lost with survivor");
            new Lumen.AI.ZoneAiController(side,AiPersonality.Economic).Step(zone);
            Check(zone.Faction(side).CommandsExecuted>0,"PC10 survivors use visible targets");
            Debug.Log("PC10 PASS AI with troops but no territory");
        }

        static void TestHutCapture(HutState state)
        {
            var rules=ValleyFront.CrossingRules();
            var data=Start().World.Zone.ExportSnapshot();
            int cell=Id(3,9),door=DoorOf(cell);
            data.sectorOwners[1]=(int)FactionId.Player;
            var z=RestoreFromSnapshot(rules,data);
            Check(z.Execute(PlaceHut(cell))==ZoneResult.Ok,"PC10 frontier site");
            var hut=z.BuildingAt(cell);
            for(int i=0;i<120 && hut.HutState!=state;i++) z.Advance();
            Check(hut.HutState==state,"PC10 capture setup");
            if(state==HutState.Supplied) for(int i=0;i<25;i++) z.Advance();
            data=z.ExportSnapshot();
            data.fighters=new[]{new FighterDto{id=data.nextEntityId++,owner=1,cell=door,from=door,anchorCell=door,
                targetCell=door,hp=10,maxHp=10,targetUnitId=-1,groupId=1}};
            z=RestoreFromSnapshot(rules,data);
            z.Advance();
            z=RestoreFromSnapshot(rules,z.ExportSnapshot());
            hut=z.BuildingAt(cell);
            var old=z.Faction(FactionId.Player);
            Check(hut.Owner==FactionId.Enemy && hut.WorkerId==-1 && old.Reserved.All(n=>n==0) &&
                (state==HutState.Supplied?hut.HutState==HutState.Supplied && hut.HutWork==26:
                    hut.HutState==HutState.NeedsStock),"PC10 capture transfer "+state);
            if(state==HutState.InTransit) Check(old.FledCargo.SequenceEqual(rules.homeCost),"PC10 lost cargo");
            for(int i=0;i<650 && hut.UnderConstruction;i++) z.Advance();
            Check(!hut.UnderConstruction && z.Faction(FactionId.Enemy).Spent[3]==(state==HutState.Supplied?0:1),
                "PC10 new owner completes "+state);
            Debug.Log("PC10 PASS capture and resupply "+state);
        }

        static void PreviewConstruction(ValleyFront p,Camera camera)
        {
            var game=Start();
            int cell=Id(5,1);
            Check(game.World.Command(PlaceHut(cell))==ZoneResult.Ok,"PC10 preview site");
            var zone=game.World.Zone;
            var hut=zone.BuildingAt(cell);
            using(var view=new FrontView(p.transform,camera,game.World))
            {
                int next=0;
                for(int i=0;i<220 && next<5;i++)
                {
                    if(zone.HutStage(hut)==next && (next!=1 || hut.HutWork>5))
                    {
                        view.Sync(0,BuildingKind.None,-1,false,new System.Collections.Generic.HashSet<int>(),-1);
                        var eye=FrontView.Feet(game.World)+Vector3.up*1.63f;
                        Check(camera.GetComponentsInChildren<Transform>().Count(t=>t.name=="Hands")==1,
                            "PC10 one equipped item in view");
                        camera.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(view.Point(cell)+Vector3.up*1.5f-eye));
                        RiverDynastyTests.Preview(camera,"PC10-hut-"+next);
                        next++;
                    }
                    game.Step(0,0,hut.HutWork>=4 && hut.HutWork<70?hut.Id:-1);
                }
                Check(next==5,"PC10 all views");
            }
            Debug.Log("PC10 PASS PlayMode site, foundation, frame, roof and completed hut");
        }
    }
}
