using System;
using System.IO;
using Lumen.Campaign;
using Lumen.Networking;
using Lumen.Persistence;
using Lumen.Progression;
using Lumen.Simulation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Lumen.Editor
{
    [InitializeOnLoad]
    public static class ZoneM6Tests
    {
        const string PlayKey="Lumen.M6.NileCheck";
        static double started;
        static ZoneM6Tests()
        {
            EditorApplication.playModeStateChanged+=state=>
            {
                if(!SessionState.GetBool(PlayKey,false)) return;
                if(state==PlayModeStateChange.EnteredPlayMode)
                {
                    started=EditorApplication.timeSinceStartup;
                    EditorApplication.update+=CheckScene;
                }
                if(state==PlayModeStateChange.EnteredEditMode)
                {
                    SessionState.EraseBool(PlayKey);
                    EditorApplication.Exit(SessionState.GetBool(PlayKey+"OK",false)?0:1);
                }
            };
        }

        static void CheckScene()
        {
            try
            {
                Check(EditorApplication.timeSinceStartup-started<90,"play mode timeout");
                var p=UnityEngine.Object.FindAnyObjectByType<ZonePrototype>();
                if(p==null || p.Campaign==null) return;
                if(!p.ZoneStarted)
                {
                    foreach(var id in p.Campaign.Catalog.GetEpoch("epoch_stone").requiredZoneIds)
                    {
                        p.Campaign.Catalog.GetZone(id).startPackage=new[]{20,20,12,12};
                        p.StartZone(DifficultyLevel.Relaxed,AiPersonality.Defensive);
                        Check(p.Campaign.ActiveZoneId==id,"selected "+id);
                        ZoneM4Tests.WinActiveZoneQuickly(p.Campaign);
                        if(id=="stone_zone_1")
                            foreach(var tech in new[]{"fire","stone_tools"})
                            {
                                Check(p.Campaign.RequestSettlementResearch(tech)==ZoneResult.Ok,"research");
                                for(int i=0;i<70;i++) p.Campaign.AdvanceCampaignTick();
                            }
                        p.DepartToCampaignLobby();
                    }
                    Check(p.AdvanceCampaignEpoch(),"epoch button");
                    p.CloseChronicle();
                    p.StartZone(DifficultyLevel.Relaxed,AiPersonality.Defensive,306);
                    p.ToggleLanguage();
                    return;
                }
                if(p.Sim.Tick<12) return;
                Check(p.Session.ZoneId==Nile && GameObject.Find("Reed boat")!=null,"Nile 3D scene");
                p.ToggleLanguage();
                Debug.Log("M6 PASS: PlayMode campaign to 3D Nile scene, clock and locale switch");
                SessionState.SetBool(PlayKey+"OK",true);
            }
            catch(Exception e) { Debug.LogException(e); }
            EditorApplication.update-=CheckScene;
            EditorApplication.ExitPlaymode();
        }
        const string Nile="bronze_nile_1";
        static readonly UnityJsonSerializer Json=new UnityJsonSerializer();
        static T Load<T>(string asset) => Json.FromJson<T>(Resources.Load<TextAsset>(asset).text);
        static void Check(bool ok,string detail)
        {
            if(!ok) throw new InvalidOperationException("M6 FAIL "+detail);
        }

        [MenuItem("LUMEN/Test M6 Nile Valley")]
        public static void RunDomainTests()
        {
            var rules=Load<ZoneRules>("StoneAgeM2");
            var flux=Load<FluxRules>("FluxRules");
            var catalog=new CampaignCatalog(Load<CampaignCatalogDto>("CampaignM4"));
            TestCasting(CampaignSession.BuildRulesForZone(rules,catalog.GetZone(Nile)),flux);
            TestCoop(rules,flux,catalog);
            TestCampaign(rules,flux,catalog);
        }

        static void TestCasting(ZoneRules rules,FluxRules flux)
        {
            var disk=new InMemorySaveStorage();
            var saves=new SaveManager(Json);
            var session=new TimelineSession(rules,flux,saves,disk,"cast",DifficultyLevel.Relaxed,
                AiPersonality.Defensive,306,GameMode.Campaign,Nile);
            var sim=session.Sim;
            var f=sim.Faction(FactionId.Player);
            ZoneResult Research(string id) => session.ExecutePlayerCommand(new ZoneCommand {
                Actor=FactionId.Player,Kind=ZoneCommandKind.StartResearch,TechId=id });
            Check(Research("tin_bronze")==ZoneResult.TechLocked,"prerequisite");
            Check(Research("copper_work")==ZoneResult.Ok,"copper");
            for(int i=0;i<55;i++) session.AdvanceTick();
            Check(Research("tin_bronze")==ZoneResult.Ok,"tin bronze");
            for(int i=0;i<70;i++) session.AdvanceTick();
            Check(f.Research.HasAllKeyTechs(),"Nile key techs");
            Check(session.ExecutePlayerCommand(new ZoneCommand {Actor=FactionId.Player,Kind=ZoneCommandKind.Build,
                BuildingKind=BuildingKind.Workshop,Cell=ZoneSimulation.Id(5,3)})==ZoneResult.Ok,"workshop");
            for(int i=0;i<100 && f.Reserved[4]==0;i++) session.AdvanceTick();
            Check(f.Reserved[4]==2 && f.Reserved[5]==1 && session.SaveNow(),"metal reservation");
            var result=saves.Load(disk,"cast",rules);
            Check(result.Envelope!=null && result.Envelope.epochId=="epoch_bronze","Nile save "+result.Detail);
            var copy=TimelineSession.RestoreFromEnvelope(result.Envelope,rules,flux,saves,disk,"copy");
            for(int i=0;i<100;i++)
            {
                session.AdvanceTick();
                copy.AdvanceTick();
                Check(sim.ComputeStateHash()==copy.Sim.ComputeStateHash(),"mid-job restore");
                for(int r=4;r<=5;r++)
                {
                    int total=f.Stock[r]+f.Spent[r];
                    foreach(var c in sim.Civilians) if(c.Owner==f.Id) total+=c.Cargo(r);
                    Check(total==rules.Metalwork.initialMetals[r-4] && f.Free(r)>=0,"metal conservation");
                }
            }
            Check(f.ProducedTools>0 && f.Spent[4]==2*f.ProducedTools && f.Spent[5]==f.ProducedTools,"casting");
            Debug.Log("M6 PASS: Nile research, transport, metal conservation and mid-job resume");
        }

        static void TestCampaign(ZoneRules rules,FluxRules flux,CampaignCatalog catalog)
        {
            var disk=new InMemorySaveStorage();
            var manager=new SaveManager(Json,id=>CampaignSession.BuildRulesForZone(rules,catalog.GetZone(id)));
            var c=new CampaignSession(catalog,rules,flux,manager,disk,"solo");
            Check(!c.IsZoneUnlocked(Nile),"premature Nile unlock");
            foreach(string zone in catalog.GetEpoch("epoch_stone").requiredZoneIds)
            {
                catalog.GetZone(zone).startPackage=new[]{20,20,12,12};
                Check(c.StartZoneWithExpedition(zone,DifficultyLevel.Relaxed,AiPersonality.Defensive)==ExpeditionResult.Ok,zone);
                ZoneM4Tests.WinActiveZoneQuickly(c);
                if(zone=="stone_zone_1")
                {
                    foreach(var tech in new[]{"fire","stone_tools"})
                    {
                        Check(c.RequestSettlementResearch(tech)==ZoneResult.Ok,"peaceful research");
                        for(int i=0;i<65;i++) c.AdvanceCampaignTick();
                    }
                }
                Check(c.DepartActiveZoneToLegacy(),"handover");
            }
            Check(!c.IsZoneUnlocked(Nile) && c.TryAdvanceEpoch(out var film) &&
                film.historicalFactsDe.Contains("Niltal") && film.historicalFactsEn.Contains("Nile"),"transition");
            c.CompleteOrSkipPendingFilm();
            Check(c.StartZoneWithExpedition(Nile,DifficultyLevel.Relaxed,AiPersonality.Defensive)==ExpeditionResult.Ok,"Nile");
            Check(c.ActiveSession.Sim.Faction(FactionId.Player).Stock.Length==6 && c.ActiveSession.SaveNow(),"six resources");
            Check(manager.Load(disk,"solo",rules).Envelope?.zoneId==Nile,"campaign resolves Nile rules");
            for(int i=0;i<140;i++) c.AdvanceCampaignTick();
            Check(c.LegacySettlements.Count==2 && c.TradeLedger.Count>0,"legacy activity");
            Check(c.ActiveSession.SaveNow(),"save with settlements");
            CampaignSession Reload()
            {
                var data=manager.Load(disk,"solo",rules);
                Check(data.Envelope!=null,"reload "+data.Detail);
                var restored=new CampaignSession(catalog,rules,flux,manager,disk,"solo");
                restored.ResumeZone(TimelineSession.RestoreFromEnvelope(data.Envelope,
                    CampaignSession.BuildRulesForZone(rules,catalog.GetZone(Nile)),flux,manager,disk,"solo"));
                return restored;
            }
            var reloaded=Reload();
            var loss=Reload();
            loss.ActiveSession.Sim.CreditExternalDelivery(FactionId.Enemy,new int[4],0,1,0);
            var defeated=loss.ActiveSession.ExportEnvelope();
            foreach(var u in defeated.world.fighters)
                if(u.owner==(int)FactionId.Enemy) u.cell=ZoneSimulation.Id(2,2);
            loss=new CampaignSession(catalog,rules,flux,manager,disk,"loss");
            loss.ResumeZone(TimelineSession.RestoreFromEnvelope(defeated,
                CampaignSession.BuildRulesForZone(rules,catalog.GetZone(Nile)),flux,manager,disk,"loss"));
            int balance=loss.Meta.Balance;
            loss.AdvanceCampaignTick();
            Check(loss.RestartCurrentEpoch(DifficultyLevel.Normal,AiPersonality.Defensive,307)
                && loss.ActiveZoneId==Nile && loss.ActiveSession.Sim.Tick==0 && loss.LegacySettlements.Count==2
                && loss.Meta.Balance==balance && manager.Load(disk,"loss",rules).Envelope?.zoneId==Nile,"Nile defeat restart");
            Debug.Log("M6 PASS: Bronze Age restart retains Flux and earlier settlements");
            Check(reloaded.LegacySettlements.Count==2 && reloaded.TradeLedger.Count==c.TradeLedger.Count &&
                reloaded.WatchedFilmIds.Count==1,"restore settlements and chronicle");
            Check(reloaded.RewindActiveZone(100)==RewindResult.Ok,"rollback after loading");
            var replay=Reload();
            Check(replay.ActiveSession.Sim.Tick==100 && replay.LegacySettlements.Count==2,"atomic rewind saved");
            for(int i=0;i<40;i++) replay.AdvanceCampaignTick();
            Check(replay.ActiveSession.Sim.ComputeStateHash()==c.ActiveSession.Sim.ComputeStateHash() &&
                replay.TradeLedger.Count==c.TradeLedger.Count,"no duplicate legacy deliveries");
            Debug.Log("M6 PASS: solo gate, DE/EN transition, Nile, legacy and reload after rewind");
            ZoneM4Tests.WinActiveZoneQuickly(replay);
            Check(replay.IsZoneWon(Nile) && replay.ActiveSession.EpochId=="epoch_bronze","Nile victory");
            Debug.Log("M6 PASS: Nile combat victory with default Nile package and two inherited settlements");
        }

        static void TestCoop(ZoneRules rules,FluxRules flux,CampaignCatalog catalog)
        {
            var disk=new InMemorySaveStorage();
            var sim=new ZoneSimulation(rules,DifficultyLevel.Relaxed,AiPersonality.Expansionist,42,2,1);
            for(int i=0;i<2;i++)
            {
                sim.CreditExternalDelivery(sim.PlayerAt(i),new int[4],0,1,0);
                sim.Faction(sim.PlayerAt(i)).Research.RestoreState(new FactionResearchDto {
                    completedTechIds=new[]{"fire","stone_tools"} });
            }
            var dto=sim.ExportSnapshot();
            dto.fighters[0].cell=ZoneSimulation.Id(20,10);
            sim=ZoneSimulation.RestoreFromSnapshot(rules,dto,2,1);
            var host=new CoopHost(sim,flux,Json,disk,"coop",catalog);
            host.Connect(1,true);
            host.Advance();
            Check(host.CanTravel,"first win");
            CoopOrder Plan(int seat,int wood)
            {
                var view=CoopView.Read(host,seat);
                var o=view.NewOrder(CoopAction.Depart);
                o.destination=view.destination;
                o.cargo=new[]{wood,0,0,0,1,1,0};
                o.difficulty=DifficultyLevel.Relaxed;
                return o;
            }
            Check(!host.Submit(0,Plan(0,int.MaxValue)),"overdraw");
            Check(host.Submit(0,Plan(0,2)),"first vote");
            host.Connect(1,false);
            Check(host.ReadyMask==0 && !host.Submit(0,Plan(0,1)),"disconnect");
            host.Connect(1,true);
            Check(host.Submit(0,Plan(0,2)),"first revote");
            disk.NextFault=WriteFaultMode.FailDuringReplace;
            try { host.Submit(1,Plan(1,1)); Check(false,"write fault"); } catch(IOException) { }
            Check(host.Sim==sim && host.ReadyMask==0 && host.CaptureSettlements().Length==0,"atomic failure");
            Check(host.Submit(0,Plan(0,2)) && host.Submit(1,Plan(1,1)),"team departure");
            host=CoopHost.Resume(rules,flux,Json,disk,"coop",catalog);
            host.Connect(1,true);
            Check(host.CampaignZone=="stone_zone_2" && host.Balance==flux.victoryRewardFlux,"restore zone 2");
            var old=host.CaptureSettlements();
            for(int i=0;i<2;i++)
            {
                var id=sim.PlayerAt(i);
                Check(old[i].state.stock[0]+host.Sim.Faction(id).Stock[0]==sim.Faction(id).Stock[0]+6,"goods");
                Check(old[i].state.activeWorkers==2 && old[i].melee==0 && host.Sim.ActiveFighterCount(id)==1,"people");
                var v=CoopView.Read(host,i);
                var order=v.NewOrder(CoopAction.Command);
                order.command=new ZoneCommand{Actor=id,Kind=ZoneCommandKind.MoveUnits,Cell=ZoneSimulation.Id(20,10),UnitIds=v.army};
                Check(host.Submit(i,order),"march");
            }
            for(int i=0;i<300 && host.Sim.Outcome==ZoneOutcome.Ongoing;i++) host.Advance();
            Check(host.CanTravel && host.NextZone.id==Nile,"second victory");
            var first=Plan(0,0);
            var second=Plan(1,0);
            first.cargo=second.cargo=new int[7];
            Check(host.Submit(0,first) && host.Submit(1,second) && !host.Submit(1,second),"Nile departure once");
            host=CoopHost.Resume(rules,flux,Json,disk,"coop",catalog);
            Check(host.CampaignZone==Nile && host.Sim.Rules.Metalwork!=null && host.Sim.Tick==0 &&
                host.CaptureSettlements().Length==4 && host.Balance==2*flux.victoryRewardFlux,"Nile resume");
            Debug.Log("M6 PASS: individual expeditions, disconnect, atomic failure, two victories, Nile rejoin");
        }

        public static void RunAll()
        {
            try
            {
                RunDomainTests();
                ZoneM5Tests.RunDomainTests();
                ZoneM2Tests.RunDomainTests();
                ZoneM3Tests.RunDomainTests();
                ZoneM4Tests.RunDomainTests();
                Debug.Log("M6 PASS: M2-M5 regressions");
                EditorSceneManager.OpenScene("Assets/Scenes/StoneAgeZoneM2.unity");
                SessionState.SetBool(PlayKey+"OK",false);
                SessionState.SetBool(PlayKey,true);
                EditorApplication.delayCall+=EditorApplication.EnterPlaymode;
            }
            catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }
    }
}
