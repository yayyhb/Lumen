using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using Lumen.Networking;
using Lumen.Campaign;
using Lumen.Persistence;
using Lumen.Simulation;
using UnityEngine;

namespace Lumen
{
    public sealed partial class ZonePrototype
    {
        const int CoopPort=43752;
        bool coopMenu, launched, saveFailed;
        CoopHost authority;
        CoopLan server;
        CoopGuest guest;
        CoopOrder pending;
        CoopView summary;
        int players=2, opponents=4, recipient, item, slot=1;
        readonly int[] cargo=new int[7];
        int planRevision=-1;
        DifficultyLevel travelDifficulty;
        string address="", invitation="", status="";
        float accumulator;
        double nextPoll;
        string CoopPath => savePath+".coop"+slot;
        string TextFor(string deText,string enText) => english?enText:deText;

        void SaveCoop()
        {
            if(authority==null || !launched) return;
            try { authority.Save(); saveFailed=false; }
            catch(Exception e) when(e is IOException || e is UnauthorizedAccessException) { saveFailed=true; }
        }

        void CloseCoop()
        {
            SaveCoop();
            server?.Dispose();
            guest?.Dispose();
            server=null;
            guest=null;
            authority=null;
            pending=null;
            summary=null;
            planRevision=-1;
            launched=coopMenu=false;
            accumulator=0;
            nextPoll=0;
            status="";
        }

        void UpdateCoop()
        {
            double now=Time.realtimeSinceStartupAsDouble;
            try
            {
                if(server!=null)
                {
                    server.Poll(now);
                    if(!launched && authority.EveryoneOnline) { launched=true; SaveCoop(); }
                    if(launched)
                    {
                        accumulator+=Mathf.Min(Time.unscaledDeltaTime,0.25f);
                        while(accumulator>=rules.TickDuration)
                        {
                            accumulator-=rules.TickDuration;
                            int previousTick=authority.Sim.Tick;
                            authority.Advance();
                            if(previousTick==authority.Sim.Tick) break;
                            if(authority.Sim.Tick%(rules.tickHz*15)==0) SaveCoop();
                        }
                    }
                    summary=CoopView.Read(authority,0);
                }
                if(guest!=null)
                {
                    guest.Poll();
                    summary=guest.View;
                    if(pending!=null && summary!=null && (summary.sequence>=pending.sequence ||
                        summary.revision!=pending.revision || summary.tick-pending.tick>2*rules.tickHz))
                    {
                        Result(summary.accepted && summary.sequence==pending.sequence);
                        pending=null;
                    }
                    if(now>=nextPoll) { guest.Send(pending); nextPoll=now+0.25; }
                }
            }
            catch(SocketException) { status=TextFor("Verbindung prüfen","Check connection"); }
            catch(Exception e) when(e is IOException || e is UnauthorizedAccessException) { saveFailed=true; }
        }

        void Result(bool ok) => status=ok?TextFor("Bestätigt","Accepted"):TextFor("Abgelehnt","Rejected");

        void Issue(CoopOrder o)
        {
            if(authority!=null)
            {
                try { Result(authority.Submit(0,o)); }
                catch(Exception e) when(e is IOException || e is UnauthorizedAccessException) { saveFailed=true; }
            }
            else if(pending==null) { pending=o; nextPoll=0; status="…"; }
        }

        void DrawCoop()
        {
            float x=(W-944)/2;
            bool Button(int col,int row,string label,bool active=false) =>
                DrawButton(new Rect(x+col*236,8+row*52,228,44),label,active,14);
            void Label(int col,int row,string label,int span=1) =>
                DrawPanel(new Rect(x+col*236,8+row*52,236*span-8,44),label,false,14);
            var current=string.IsNullOrEmpty(summary?.zone)?null:campaignCatalog.GetZone(summary.zone);
            Label(0,0,current==null?TextFor("Koop LAN","Co-op LAN"):(english?current.nameEn:current.nameDe));
            Label(1,0,saveFailed?TextFor("Speichern fehlgeschlagen","Save failed"):status,2);
            if(Button(3,0,L.ui.back)) { CloseCoop(); return; }
            if(server==null && guest==null)
            {
                Label(0,1,TextFor("Nur in vertrauenswürdigen Netzen · unverschlüsselt · UDP 43752",
                    "Trusted networks only · unencrypted · UDP 43752"),4);
                if(Button(0,2,TextFor("Spieler ","Players ")+players)) players=players==4?2:players+1;
                if(Button(1,2,TextFor("Gegner ","Enemies ")+opponents)) opponents=opponents%4+1;
                if(Button(2,2,L.difficulties[(int)SelectedDifficulty])) SelectedDifficulty=(DifficultyLevel)(((int)SelectedDifficulty+1)%4);
                if(Button(3,2,TextFor("Speicherplatz ","Save slot ")+slot)) slot=slot%9+1;
                bool resume=storage.Exists(CoopPath+".0") || storage.Exists(CoopPath+".1");
                if(Button(0,3,resume?TextFor("Host fortsetzen","Resume host"):TextFor("Host starten","Start host"),true))
                {
                    try
                    {
                        var json=new UnityJsonSerializer();
                        var h=resume?CoopHost.Resume(rules,fluxRules,json,storage,CoopPath,campaignCatalog):
                            new CoopHost(new ZoneSimulation(rules,SelectedDifficulty,AiPersonality.Expansionist,42,players,opponents),
                                fluxRules,json,storage,CoopPath,campaignCatalog);
                        server=new CoopLan(h,IPAddress.Any,CoopPort);
                        authority=h;
                        recipient=1;
                        saveFailed=false;
                        status="";
                    }
                    catch(Exception e) when(e is SocketException || e is IOException || e is ArgumentException)
                    { status=TextFor("Host konnte nicht starten","Could not start host"); }
                }
                Label(1,3,TextFor("Der Host wartet auf alle Gäste.","The host waits for all guests."),3);
                Label(0,5,"Host IPv4");
                address=GUI.TextField(new Rect(x+236,268,464,44),address,15);
                Label(0,6,TextFor("Einladung","Invitation"));
                invitation=GUI.TextField(new Rect(x+236,320,464,44),invitation,32);
                if(Button(0,7,TextFor("Beitreten","Join"),true))
                {
                    if(IPAddress.TryParse(address,out var ip) && ip.AddressFamily==AddressFamily.InterNetwork && invitation.Length==32)
                    {
                        try { guest=new CoopGuest(ip,CoopPort,invitation); recipient=0; status=""; saveFailed=false; }
                        catch(SocketException) { status=TextFor("Adresse prüfen","Check address"); }
                    }
                    else status=TextFor("Adresse und Einladung prüfen","Check address and invitation");
                }
                return;
            }
            if(server!=null && !launched)
            {
                Label(0,1,TextFor("Warte auf Gäste · Einladung antippen zum Kopieren",
                    "Waiting for guests · tap an invitation to copy"),4);
                for(int i=1;i<authority.Sim.PlayerCount;i++)
                    if(DrawButton(new Rect(x,8+(i+1)*52,700,44),"P"+(i+1)+"   "+server.Invite(i)))
                        GUIUtility.systemCopyBuffer=server.Invite(i);
                return;
            }
            var v=summary;
            if(v==null) { Label(0,1,TextFor("Verbinde …","Connecting …"),4); return; }
            Label(0,1,$"P{v.seat+1} · {v.players} vs {v.livingEnemies} · Tick {v.tick}");
            Label(1,1,L.ui.army+" "+v.army.Length);
            Label(2,1,"Flux "+v.flux);
            Label(3,1,v.departed?TextFor("Aufbruch bestätigt","Departure confirmed"):
                v.outcome==ZoneOutcome.Victory?L.ui.victory:v.outcome==ZoneOutcome.Defeat?L.ui.defeat:
                v.connected?TextFor("Alle verbunden","All connected"):TextFor("Gast fehlt","Guest missing"));
            for(int i=0;i<4;i++) if(Button(i,2,L.resources[i]+" "+v.stock[i],item==i)) item=i;
            void Command(ZoneCommand c)
            {
                var o=v.NewOrder(CoopAction.Command);
                c.Actor=v.actor;
                o.command=c;
                Issue(o);
            }
            if(Button(0,3,"→ P"+(recipient+1)))
                do { recipient=(recipient+1)%v.players; } while(recipient==v.seat);
            if(Button(1,3,TextFor("Senden · 1 ","Send · 1 ")+L.resources[item]))
            {
                var o=v.NewOrder(CoopAction.SendGoods);
                o.recipient=recipient;
                o.resource=item;
                o.amount=1;
                Issue(o);
            }
            if(Button(2,3,v.cost>0?L.ui.rewind+" "+v.target+" · "+v.cost+" Flux":L.ui.noRewindPoints,v.votes!=0) && v.cost>0)
                Issue(v.NewOrder(CoopAction.Rewind));
            if(server!=null && !v.connected)
                for(int i=1;i<v.players;i++)
                    if(Button(i-1,9,TextFor("Einladung kopieren P","Copy invite P")+(i+1)))
                        GUIUtility.systemCopyBuffer=server.Invite(i);
            if(v.outcome==ZoneOutcome.Victory && !string.IsNullOrEmpty(v.destination))
            {
                var target=campaignCatalog.GetZone(v.destination);
                if(planRevision!=v.revision)
                {
                    planRevision=v.revision;
                    Array.Clear(cargo,0,cargo.Length);
                    travelDifficulty=v.difficulty;
                }
                if(v.readyMask!=0) travelDifficulty=v.difficulty;
                if(!v.canTravel)
                {
                    Label(0,4,TextFor("Jede Zivilisation benötigt Feuer und Steinwerkzeuge.",
                        "Each civilization needs Fire and Stone Tools."),4);
                    for(int i=0;i<2;i++)
                        if(Button(i,5,L.techNames[i],v.research==L.techIds[i]))
                            Command(new ZoneCommand{Kind=ZoneCommandKind.StartResearch,TechId=L.techIds[i]});
                    return;
                }
                bool ready=(v.readyMask & (1<<v.seat))!=0;
                Label(0,4,"→ "+(english?target.nameEn:target.nameDe));
                if(Button(1,4,L.difficulties[(int)travelDifficulty]) && v.readyMask==0)
                    travelDifficulty=(DifficultyLevel)(((int)travelDifficulty+1)%4);
                int count=0;
                for(int i=0;i<v.players;i++) if((v.readyMask & (1<<i))!=0) count++;
                Label(2,4,TextFor("Bereit ","Ready ")+count+"/"+v.players);
                if(Button(3,4,ready?TextFor("Zurückziehen","Withdraw"):TextFor("Aufbruch bestätigen","Confirm departure"),ready))
                {
                    var plan=v.NewOrder(ready?CoopAction.WithdrawDeparture:CoopAction.Depart);
                    plan.destination=target.id;
                    plan.cargo=(int[])cargo.Clone();
                    plan.difficulty=travelDifficulty;
                    Issue(plan);
                }
                for(int i=0;i<7;i++)
                {
                    int remaining=i<4?target.expeditionCapGoods-cargo[0]-cargo[1]-cargo[2]-cargo[3]:
                        i==4?target.expeditionCapPeople-cargo[4]:target.expeditionCapFighters-cargo[5]-cargo[6];
                    int max=Math.Min(v.available[i],cargo[i]+remaining);
                    if(i<4) max=Math.Min(max,rules.baseCapacity-target.startPackage[i]);
                    string name=i<4?L.resources[i]:i==4?L.ui.people:L.units[i-5];
                    if(Button(i%4,5+i/4,name+" "+cargo[i]+"/"+max,cargo[i]>0) && !ready && pending==null)
                        cargo[i]=cargo[i]>=max?0:cargo[i]+1;
                }
                Label(0,7,TextFor("Antippen erhöht die Menge. Nach dem Maximum folgt null.",
                    "Tap to increase the amount. Tap again at the limit to reset."),4);
                if(target.epochId!=current.epochId && campaignCatalog.TryGetFilm(campaignCatalog.GetEpoch(current.epochId).transitionFilmId,out var film))
                    Label(0,8,english?film.titleEn:film.titleDe,4);
                return;
            }
            if(v.outcome==ZoneOutcome.Victory && !v.departed && Button(3,3,TextFor("Gemeinsam aufbrechen","Depart together")))
                Issue(v.NewOrder(CoopAction.Depart));
            if(v.outcome!=ZoneOutcome.Ongoing) return;
            for(int i=0;i<3;i++)
            {
                var k=i==0?BuildingKind.Workshop:i==1?BuildingKind.Home:BuildingKind.Barracks;
                if(Button(i,4,L.buildings[(int)k])) Command(new ZoneCommand{Kind=ZoneCommandKind.Build,BuildingKind=k,Cell=v.buildCell});
            }
            if(Button(3,4,L.ui.trainMelee)) Command(new ZoneCommand{Kind=ZoneCommandKind.TrainUnit,EntityId=v.barracks});
            var metal=current?.metalwork;
            if(metal!=null && v.stock.Length==6)
                Label(3,3,TextFor("Kupfer ","Copper ")+v.stock[4]+TextFor(" · Zinn "," · Tin ")+v.stock[5]);
            for(int i=0;i<4;i++)
            {
                string tech=metal==null?L.techIds[i]:metal.techs[i].id;
                if(Button(i,5,TechName(metal,i),v.research==tech))
                    Command(new ZoneCommand{Kind=ZoneCommandKind.StartResearch,TechId=tech});
            }
            Label(0,6,TextFor("Armee ins gewählte Gebiet schicken","Send army to the selected sector"),4);
            for(int i=0;i<8;i++)
                if(Button(i/2,8-i%2,TextFor("Gebiet ","Sector ")+(i+1)))
                    Command(new ZoneCommand{Kind=ZoneCommandKind.MoveUnits,UnitIds=v.army,Cell=ZoneSimulation.Id(6*(i/2)+2,8*(i%2)+2)});
        }
    }
}
