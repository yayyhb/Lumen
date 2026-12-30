using System;
using System.IO;
using System.Net;
using Lumen.Networking;
using Lumen.Persistence;
using Lumen.Progression;
using Lumen.Simulation;
using UnityEditor;
using UnityEngine;

namespace Lumen.Editor
{
    public static class ZoneM5Tests
    {
        static void Check(bool ok,string detail)
        {
            if(!ok) throw new InvalidOperationException("M5 FAIL "+detail);
        }

        static CoopOrder Order(CoopHost h,int seat,CoopAction action) => new CoopOrder {
            sequence=h.Sequence(seat)+1,tick=h.Sim.Tick,revision=h.Revision,action=action };

        [MenuItem("LUMEN/Test M5 Coop")]
        public static void RunDomainTests()
        {
            var rules=JsonUtility.FromJson<ZoneRules>(Resources.Load<TextAsset>("StoneAgeM2").text);
            var flux=JsonUtility.FromJson<FluxRules>(Resources.Load<TextAsset>("FluxRules").text);
            var json=new UnityJsonSerializer();
            var disk=new InMemorySaveStorage();
            const string m4="Logs/M4-emulator.json";
            if(File.Exists(m4))
            {
                disk.SetRaw("legacy",File.ReadAllText(m4));
                var legacy=new SaveManager(json).Load(disk,"legacy",rules);
                Check(legacy.Envelope!=null,"M4 import "+legacy.Detail);
                Debug.Log("M5 PASS: previous M4 emulator save loaded");
            }
            var sim=new ZoneSimulation(rules,DifficultyLevel.Normal,AiPersonality.Expansionist,42,4,4);
            var h=new CoopHost(sim,flux,json,disk,"coop");
            for(int i=0;i<4;i++)
            {
                h.Connect(i,true);
                var a=sim.PlayerAt(i);
                Check(sim.Sectors[2*i].Owner==a && sim.Sectors[7-2*i].Owner==sim.EnemyAt(i),"ownership");
                Check(sim.ValidateBuild(a,BuildingKind.MilitaryOutpost,ZoneSimulation.Id(6*((i+1)%4)+1,3))==ZoneResult.WrongTerritory,"allied outpost");
                var build=Order(h,i,CoopAction.Command);
                build.command=new ZoneCommand {Actor=a,Kind=ZoneCommandKind.Build,BuildingKind=BuildingKind.Workshop,Cell=ZoneSimulation.Id(6*i+5,3)};
                Check(h.Submit(i,build),"build "+i);
            }
            var spoof=Order(h,1,CoopAction.Command);
            spoof.command=new ZoneCommand {Actor=FactionId.Player,Kind=ZoneCommandKind.StartResearch,TechId="fire"};
            Check(!h.Submit(1,spoof),"spoof");
            var trade=Order(h,0,CoopAction.SendGoods);
            trade.recipient=1;
            trade.amount=2;
            int before=sim.Faction(FactionId.Player).Stock[0];
            Check(h.Submit(0,trade) && !h.Submit(0,trade) && sim.Faction(FactionId.Player).Stock[0]==before-2,"duplicate");
            trade.sequence++;
            trade.amount=int.MaxValue;
            Check(!h.Submit(0,trade),"overflow");
            h.Connect(1,false);
            for(int t=0;t<5;t++) h.Advance();
            h.Save();
            var restored=CoopHost.Resume(rules,flux,json,disk,"coop");
            Check(!restored.EveryoneOnline && restored.Sim.ComputeStateHash()==sim.ComputeStateHash(),"resume");
            restored.Connect(1,true);
            Check(!restored.Submit(1,spoof),"old revision");
            for(int t=0;t<95;t++) { h.Advance(); restored.Advance(); }
            Check(sim.Faction(sim.PlayerAt(1)).ExternalReceived[0]==2 && restored.Sim.ComputeStateHash()==sim.ComputeStateHash(),"delivery and sync");
            for(int i=0;i<4;i++) Check(sim.GetAiObservation(sim.EnemyAt(i)).OwnBuildings.Count>1,"AI "+i);
            Debug.Log("M5 PASS: 4v4, permissions, trade, reconnect, AI, sync");
            TestTeamLoss(rules);

            sim=new ZoneSimulation(rules,DifficultyLevel.Normal,AiPersonality.Expansionist,42,2,1);
            sim.CreditExternalDelivery(FactionId.Player,new int[4],0,1,0);
            var dto=sim.ExportSnapshot();
            dto.fighters[0].cell=ZoneSimulation.Id(20,10);
            sim=ZoneSimulation.RestoreFromSnapshot(rules,dto,2,1);
            h=new CoopHost(sim,flux,json,disk,"final");
            h.Advance();
            Check(sim.Outcome==ZoneOutcome.Victory && h.Balance==flux.victoryRewardFlux,"victory");
            int cost=h.Quote(0);
            bool Vote(int seat)
            {
                var o=Order(h,seat,CoopAction.Rewind);
                o.cost=cost;
                return h.Submit(seat,o);
            }
            Check(!Vote(0),"offline vote");
            h.Connect(1,true);
            Check(Vote(0) && h.Revision==0,"one vote");
            disk.NextFault=WriteFaultMode.FailDuringReplace;
            try { Vote(1); Check(false,"write fault"); } catch(IOException) { }
            Check(h.Revision==0 && h.Balance==flux.victoryRewardFlux,"atomic failure");
            Check(Vote(1) && Vote(0) && h.Revision==1 && h.Sim.Tick==0,"unanimous");
            h=CoopHost.Resume(rules,flux,json,disk,"final");
            h.Advance();
            Check(h.Sim.Outcome==ZoneOutcome.Victory && h.Balance==flux.victoryRewardFlux-cost,"single reward");
            h.Connect(1,true);
            Check(h.Submit(0,Order(h,0,CoopAction.Depart)) && !h.Departed &&
                h.Submit(1,Order(h,1,CoopAction.Depart)) && h.Departed,"departure");
            Debug.Log("M5 PASS: shared victory, atomic rewind, reward, departure");
            TestLan(rules,flux);
        }

        static void TestTeamLoss(ZoneRules rules)
        {
            for(int n=1;n<=4;n++)
            {
                var s=new ZoneSimulation(rules,DifficultyLevel.Normal,AiPersonality.Expansionist,42,4,4);
                s.CreditExternalDelivery(FactionId.Enemy,new int[4],0,n,0);
                var dto=s.ExportSnapshot();
                for(int i=0;i<n;i++) dto.fighters[i].cell=ZoneSimulation.Id(6*i+2,2);
                s=ZoneSimulation.RestoreFromSnapshot(rules,dto,4,4);
                s.Advance();
                Check(s.Eliminated(FactionId.Player) && s.Outcome==(n==4?ZoneOutcome.Defeat:ZoneOutcome.Ongoing),"team loss "+n);
            }
            Debug.Log("M5 PASS: 1-3 allied losses continue, fourth ends zone");
        }

        static void TestLan(ZoneRules rules,FluxRules flux)
        {
            var sim=new ZoneSimulation(rules,DifficultyLevel.Normal,AiPersonality.Expansionist,42,3,2);
            var h=new CoopHost(sim,flux,new UnityJsonSerializer(),new InMemorySaveStorage(),"lan");
            var ip=IPAddress.Loopback;
            using(var lan=new CoopLan(h,ip,0))
            using(var a=new CoopGuest(ip,lan.Port,lan.Invite(1)))
            using(var b=new CoopGuest(ip,lan.Port,lan.Invite(2)))
            using(var bad=new CoopGuest(ip,lan.Port,"wrong"))
            {
                void Pump(CoopGuest guest,double now,Func<bool> ready)
                {
                    for(int i=0;i<200 && !ready();i++)
                    {
                        lan.Poll(now);
                        guest.Poll();
                        System.Threading.Thread.Sleep(1);
                    }
                    Check(ready(),"UDP timeout");
                }
                bad.Send();
                a.Send();
                b.Send();
                Pump(a,1,()=>a.View!=null);
                Pump(b,1,()=>b.View!=null);
                bad.Poll();
                Check(bad.View==null && h.EveryoneOnline && a.View.actor!=b.View.actor,"seat binding");
                var gift=a.View.NewOrder(CoopAction.SendGoods);
                gift.recipient=2;
                gift.amount=1;
                a.Send(gift);
                a.Send(gift);
                Pump(a,2,()=>a.View.sequence==1);
                var order=b.View.NewOrder(CoopAction.Command);
                order.command=new ZoneCommand {Actor=b.View.actor,Kind=ZoneCommandKind.StartResearch,TechId="fire"};
                b.Send(order);
                Pump(b,2,()=>b.View.sequence==1);
                Check(b.View.research=="fire" && a.View.research!="fire","separate research");
                lan.Poll(7);
                Check(!h.EveryoneOnline,"disconnect");
                for(int i=0;i<30;i++) h.Advance();
                using(var back=new CoopGuest(ip,lan.Port,lan.Invite(2)))
                {
                    back.Send();
                    Pump(back,8,()=>back.View!=null);
                    var state=sim.Faction(sim.PlayerAt(2));
                    Check(back.View.tick==30 && back.View.sequence==1 && back.View.stock[0]==state.Stock[0] &&
                        state.ExternalReceived[0]==1,"guest snapshot");
                }
            }
            Debug.Log("M5 PASS: UDP loopback, two clients, invalid invitation, duplicate, research and rejoin");
        }

        public static void VerifyAndBuild()
        {
            RunDomainTests();
            ZoneM2Tests.RunDomainTests();
            ZoneM3Tests.RunDomainTests();
            ZoneM4Tests.RunDomainTests();
            Debug.Log("M5 PASS: regressions M2-M4");
            AndroidProjectCheck.BuildM5TestApk();
        }

        public static void RunAll()
        {
            try
            {
                RunDomainTests();
                ZoneM2Tests.RunDomainTests();
                ZoneM3Tests.RunDomainTests();
                ZoneM4Tests.RunDomainTests();
                Debug.Log("M5 PASS: regressions M2-M4");
                EditorApplication.Exit(0);
            }
            catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }
    }
}
