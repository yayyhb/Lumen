using System;
using System.Net;
using UnityEngine;
using Lumen.Simulation;
using Lumen.Networking;

namespace Lumen
{
    public sealed partial class ValleyFront
    {
        bool confirmNew;

        void TeamHint()
        {
            Box(W*.5f-216,22,419,62,Ink);
            Text(W*.5f-210,27,408,25,T("V    Gruppe und Handel","V    Party and trade")+"    /    "+
                Array.FindAll(board.online,b=>b).Length+" / "+board.online.Length,17,Mint);
            Text(W*.5f-210,52,408,26,board.won?T("Gemeinsamer Sieg","Team victory"):
                T("Gesicherte Gebiete   ","Districts secured   ")+Array.FindAll(board.victories,b=>b).Length+
                " / "+board.online.Length,15,Paper);
        }

        void AlliancePanel()
        {
            float x=W*.5f-420,y=H*.5f-320;
            Box(x,y,840,640,Ink,14);
            Text(x+28,y+14,624,45,"L U M E N     /     "+T("Gemeinsam im Flusstal","River Valley Co-op"),23,Paper,true);
            if(Button(x+680,y+17,132,L.languageButton)) English=!English;
            if(page==Page.Lobby)
            {
                if(server!=null || guest!=null)
                {
                    Text(x+28,y+93,780,40,T("Warten auf die Gruppe","Waiting for the party"),22,Amber,true);
                    if(server!=null)
                    {
                        Paragraph(x+28,y+146,764,86,server.Resuming?
                            T("Sende jedem Gast die neue Einladung für seine Figur. Sobald alle zurück sind, geht es gemeinsam am Speicherstand weiter.",
                            "Send each guest the new invitation for their leader. Play resumes from the save once everyone is back."):
                            T("Kopiere für jeden Gast eine eigene Einladung. Sie gilt auch für den Wiedereinstieg bis der Host das Spiel beendet.",
                            "Copy a separate invitation for each guest. It also lets them rejoin until the host exits."),Mint);
                        for(int i=1;i<server.Count;i++)
                        {
                            float row=y+230+68*i;
                            Text(x+28,row,330,42,(i+1)+"    "+(server.Leader(i)??T("Freier Platz","Open seat")),17,Paper,true);
                            Text(x+365,row,120,42,LinkStatus(i,server.Online(i)),16,Mint,true);
                            InviteButton(x+490,row,i);
                        }
                        Text(x+28,y+238,764,36,address=="127.0.0.1"?
                            T("Nur dieser PC. Für zwei PCs vor dem Start eine LAN-Adresse wählen.",
                              "This PC only. For two PCs, select a LAN address before hosting."):
                            "LAN    /    "+address+"    /    Port "+server.Port,17,Amber,true);
                    }
                    else if(guest.Total>0)
                    {
                        Text(x+28,y+152,764,42,T("Dein Platz   ","Your seat   ")+(guest.WaitingSeat+1)+
                            T("      Verbunden   ","      Connected   ")+guest.Connected+" / "+guest.Total,20,Paper,true);
                        if(guest.ResponseMs>0) Text(x+28,y+206,764,38,
                            T("Antwortzeit   ","Response time   ")+guest.ResponseMs+" ms",17,Mint,true);
                    }
                    else Text(x+28,y+152,764,42,T("Verbinde mit dem Host …","Connecting to host …"),18,Mint,true);
                    if(Button(x+28,y+551,784,T("Zurück","Back"))) Lobby();
                    return;
                }
                LobbyOptions(x,y);
                return;
            }
            if(board==null) return;
            bool failed=board.failed>=0;
            Text(x+28,y+73,784,35,failed?
                (board.military?T("Militärische Niederlage","Military defeat"):
                    board.leaders[board.failed]+T(" ist ohne Erben gefallen."," fell without an heir.")):
                Place(Campaign.Location)+"    /    "+(board.won?T("Gemeinsamer Sieg","Team victory"):T("Verbündete","Allies")),20,Amber,true);
            for(int i=0;i<board.online.Length;i++)
            {
                float row=y+118+i*52;
                Box(x+28,row,784,46,Field);
                Text(x+38,row,281,44,(i+1)+"    "+board.leaders[i],17,i==board.seat?Amber:Paper,true);
                string status=board.ready[i]?T("Bereit","Ready"):board.victories[i]?T("Gesichert","Secured"):T("Im Tal","In valley");
                Text(x+323,row,218,44,LinkStatus(i,board.online[i])+"  /  "+status,15,Mint,true);
                if(server!=null && i>0) InviteButton(x+549,row+2,i);
                else Text(x+554,row,247,44,i==0?"Host":i==board.seat?T("Du","You"):"",16,Paper);
            }
            if(failed) RestartOptions(x,y);
            else TradeOptions(x,y);
            if(!failed && Button(x+28,y+559,389,T("Ins Spiel    /    V","Back to game    /    V"))) Open(Page.Field);
            if(Button(x+432,y+559,380,server==null?T("Gruppe verlassen","Leave party"):T("Sichern und schließen","Save and close")))
            {
                SaveAlliance();
                if(!writeError) Lobby();
            }
        }

        string LinkStatus(int seat,bool online)
        {
            if(!online) return T("Getrennt","Offline");
            int ms=server!=null?server.ResponseMs(seat):seat==0?guest.ResponseMs:0;
            return ms>0?ms+" ms":"Online";
        }
        void InviteButton(float x,float y,int i)
        {
            if(!Button(x,y,253,T("Einladung kopieren","Copy invitation"))) return;
            GUIUtility.systemCopyBuffer=Invitation(i);
            Say(T("Einladung kopiert","Invitation copied"));
        }

        void CycleAddress()
        {
            var list=new System.Collections.Generic.List<string>{"127.0.0.1"};
            try
            {
                foreach(var ip in Dns.GetHostAddresses(Dns.GetHostName()))
                    if(PrivateV4(ip) && !list.Contains(ip.ToString())) list.Add(ip.ToString());
            }
            catch(System.Net.Sockets.SocketException) { }
            address=list[(list.IndexOf(address)+1)%list.Count];
            if(list.Count==1) Say(T("Keine private LAN-Adresse gefunden.","No private LAN address found."));
        }

        void LobbyOptions(float x,float y)
        {
            Text(x+28,y+75,365,39,T("Gruppe erstellen","Host a game"),21,Amber,true);
            Text(x+440,y+75,370,39,T("Mitspielen","Join a game"),21,Amber,true);
            if(Button(x+28,y+125,377,T("Spieler   ","Players   ")+partySize)) partySize=partySize==4?2:partySize+1;
            if(Button(x+28,y+179,377,L.ui.difficulty+"    /    "+L.difficulties[(int)level])) level=(DifficultyLevel)(((int)level+1)%4);
            if(Button(x+28,y+233,377,L.personalities[(int)profile])) profile=(AiPersonality)(((int)profile+1)%4);
            if(Button(x+28,y+287,377,address=="127.0.0.1"?T("Nur dieser PC   /   ändern","This PC only   /   change"):"LAN    /    "+address)) CycleAddress();
            if(Button(x+28,y+349,377,confirmNew?T("Alte Partie ersetzen?","Replace saved game?"):T("Neue Partie","New game"),true))
            {
                if(teamSave.Exists && !confirmNew) confirmNew=true;
                else { joining=false; confirmNew=false; StartCreator(); }
            }
            if(teamSave.Exists && Button(x+28,y+406,377,T("Als Host fortsetzen","Resume as host")))
            {
                try { StartHost(null,teamSave.Load()); }
                catch(Exception) { Say(T("Spielstand oder Adresse prüfen.","Check save or address.")); }
            }
            Paragraph(x+440,y+118,365,146,T("Die Einladung des Hosts in die Zwischenablage kopieren. Für eine neue Partie zuerst deine Figur gestalten.",
                "Copy the host invitation to your clipboard. For a new game, create your leader first."),Paper);
            if(Button(x+435,y+280,377,T("Mit Einladung beitreten","Join from clipboard"),true))
            {
                invite=GUIUtility.systemCopyBuffer.Trim();
                if(invite.StartsWith("PC5/",StringComparison.Ordinal)) { joining=true; StartCreator(); }
                else Say(T("Einladung in die Zwischenablage kopieren.","Copy an invitation first."));
            }
            if(Button(x+435,y+337,377,T("Mit Einladung zurückkehren","Rejoin from clipboard")))
            {
                Rejoin(GUIUtility.systemCopyBuffer.Trim());
            }
            if(lastInvite!=null && Button(x+435,y+394,377,T("Letzten Platz erneut verbinden","Reconnect to last seat")))
                Rejoin(lastInvite);
            Paragraph(x+28,y+457,780,90,T("Nur für ein vertrautes privates Netz. Die Übertragung ist unverschlüsselt. Jede Einladung gilt für einen Platz. Für LAN links die Adresse des Hosts wählen.",
                "Trusted private networks only. Connections are unencrypted. Each invitation controls one seat. For LAN, select the host address on the left."),Mint);
            if(Button(x+28,y+557,784,T("Beenden","Quit"))) Application.Quit();
        }

        void RestartOptions(float x,float y)
        {
            Paragraph(x+28,y+338,784,76,T("Alle beginnen diese Zone gemeinsam neu. Frühere Siedlungen bleiben erhalten. Jeder Platz muss bestätigen.",
                "Everyone restarts this zone together. Earlier settlements are preserved. Each seat must confirm."),Paper);
            if(!board.ready[board.seat])
            {
                if(!board.military && Campaign.Region!=2 && Button(x+28,y+419,784,T("Kultur   /   ","Culture   /   ")+Culture(retryCulture)))
                    retryCulture=RiverScenario.Other(retryCulture);
                if(board.military && board.seat==0)
                {
                    if(Button(x+28,y+419,378,L.difficulties[(int)level])) level=(DifficultyLevel)(((int)level+1)%4);
                    if(Button(x+426,y+419,386,L.personalities[(int)profile])) profile=(AiPersonality)(((int)profile+1)%4);
                }
                if(Button(x+28,y+480,784,T("Bereit zum Neustart","Ready to restart"),true))
                    Report(Submit(new AllianceOrder{kind=Intent.Restart,name=retryCulture,a=(int)level,b=(int)profile}));
            }
            else Withdraw(x,y);
        }

        void Withdraw(float x,float y)
        {
            if(Button(x+28,y+480,784,T("Bereit    /    Zusage zurücknehmen","Ready    /    Withdraw confirmation")))
                Report(Issue(Intent.Withdraw));
        }

        void TradeOptions(float x,float y)
        {
            if(board.ready[board.seat])
            {
                Text(x+28,y+368,784,40,T("Warten auf die übrigen Expeditionen","Waiting for the other expeditions"),18,Mint);
                Withdraw(x,y);
                return;
            }
            Text(x+28,y+343,784,36,T("Waren senden     /     Zu dir unterwegs   ","Send goods     /     Incoming   ")+board.incoming,18,Mint,true);
            if(Button(x+28,y+391,249,(recipient+1)+"   "+board.leaders[recipient]))
                do { recipient=(recipient+1)%board.leaders.Length; } while(recipient==board.seat);
            if(Button(x+287,y+391,270,L.resources[item]+"   /   "+World.Camp.Free(item))) item=(item+1)%World.Camp.Stock.Length;
            if(Button(x+568,y+391,67,"−")) units=Math.Max(1,units-1);
            Text(x+638,y+391,100,42,units.ToString(),18,Amber);
            if(Button(x+745,y+391,67,"+")) units=Math.Min(Zone.CapacityOf(Own),units+1);
            if(Button(x+28,y+478,383,T("Lieferung senden","Send shipment"),true))
                Report(Issue(Intent.Trade,recipient,item,units));
            if(Button(x+426,y+478,386,T("Familie und Aufbruch","Family and departure"))) Open(Page.Family);
        }
    }
}
