using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using Lumen.Networking;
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
                            if(authority.Sim.Outcome!=ZoneOutcome.Ongoing) break;
                            authority.Advance();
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
            Label(0,0,english?"Co-op LAN · M5":"Koop LAN · M5");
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
                        var h=resume?CoopHost.Resume(rules,fluxRules,json,storage,CoopPath):
                            new CoopHost(new ZoneSimulation(rules,SelectedDifficulty,AiPersonality.Expansionist,42,players,opponents),
                                fluxRules,json,storage,CoopPath);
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
            if(v.outcome==ZoneOutcome.Victory && Button(3,3,TextFor("Gemeinsam aufbrechen","Depart together")))
                Issue(v.NewOrder(CoopAction.Depart));
            if(v.outcome!=ZoneOutcome.Ongoing) return;
            for(int i=0;i<3;i++)
            {
                var k=i==0?BuildingKind.Workshop:i==1?BuildingKind.Home:BuildingKind.Barracks;
                if(Button(i,4,L.buildings[(int)k])) Command(new ZoneCommand{Kind=ZoneCommandKind.Build,BuildingKind=k,Cell=v.buildCell});
            }
            if(Button(3,4,L.ui.trainMelee)) Command(new ZoneCommand{Kind=ZoneCommandKind.TrainUnit,EntityId=v.barracks});
            for(int i=0;i<L.techIds.Length && i<4;i++)
                if(Button(i,5,L.techNames[i],v.research==L.techIds[i]))
                    Command(new ZoneCommand{Kind=ZoneCommandKind.StartResearch,TechId=L.techIds[i]});
            Label(0,6,TextFor("Armee ins gewählte Gebiet schicken","Send army to the selected sector"),4);
            for(int i=0;i<8;i++)
                if(Button(i/2,8-i%2,TextFor("Gebiet ","Sector ")+(i+1)))
                    Command(new ZoneCommand{Kind=ZoneCommandKind.MoveUnits,UnitIds=v.army,Cell=ZoneSimulation.Id(6*(i/2)+2,8*(i%2)+2)});
        }
    }
}
