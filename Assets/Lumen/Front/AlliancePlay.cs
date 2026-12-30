using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using UnityEngine;
using Lumen.Campaign;
using Lumen.Networking;
using Lumen.Persistence;
using Lumen.Simulation;

namespace Lumen
{
    public sealed partial class ValleyFront
    {
        [SerializeField] bool allianceMode;
        AllianceSave teamSave;
        AllianceServer server;
        AllianceClient guest;
        AllianceBoard board;
        float simTime;
        double nextMove,nextSave;
        int localSequence,moveX,moveZ;
        bool joining,backgroundWasOn;
        string address="127.0.0.1",invite,lastInvite;
        int partySize=2,recipient,item,units=1;
        public bool InAlliance=>board!=null;
        public int AllianceSeat=>board?.seat??-1;

        partial void BeginAllianceProbe();
        void InitAlliance()
        {
            backgroundWasOn=Application.runInBackground;
            Application.runInBackground=true;
            stone=rules; catalog=ReadCatalog();
            teamSave=new AllianceSave(Application.persistentDataPath,StorageOverride??new FileSaveStorage(),
                new UnityJsonSerializer(),catalog,stone);
            Lobby();
            BeginAllianceProbe();
        }

        void CloseAlliance()
        {
            guest?.Dispose(); guest=null;
            server?.Dispose(); server=null;
            if(allianceMode) Application.runInBackground=backgroundWasOn;
        }

        void Lobby()
        {
            guest?.Dispose(); guest=null;
            server?.Dispose(); server=null;
            Campaign=null; board=null; simTime=0; item=0; units=1;
            rules=stone;
            LoadText();
            Present(new FrontRun(stone,0,0),32,9,false);
            Open(Page.Lobby);
        }

        void SaveAlliance()
        {
            var team=server?.Group;
            if(team==null) return;
            try { teamSave.Write(team); writeError=false; }
            catch(Exception e) { writeError=true; Debug.LogWarning("PC5 save: "+e.Message); }
            nextSave=Time.realtimeSinceStartupAsDouble+2;
        }

        void StartHost(Dynasty founder,Alliance resume=null)
        {
            server=new AllianceServer(IPAddress.Parse(address),0,teamSave.Version,catalog,stone,founder,
                resume?.Count??partySize,resume);
            lastInvite=null;
        }

        string Invitation(int seat)=>"PC5/"+address+"/"+server.Port+"/"+server.Key(seat);

        void Rejoin(string code)
        {
            invite=code;
            try { Join(null); } catch(Exception) { NetworkError(); }
        }

        void LaunchAlliance()
        {
            var profile=draft.Copy();
            EndStudio();
            view.ShowWorld(true);
            Open(Page.Lobby);
            try
            {
                if(joining) Join(profile);
                else
                {
                    var w=new FrontRun(stone,level,this.profile);
                    w.CreatePeople(profile);
                    StartHost(new Dynasty(catalog,stone,w));
                }
            }
            catch(Exception) { NetworkError(); }
        }

        static bool PrivateV4(IPAddress ip)
        {
            if(ip.AddressFamily!=AddressFamily.InterNetwork) return false;
            var a=ip.GetAddressBytes();
            return a[0]==127 || a[0]==10 || a[0]==192 && a[1]==168 ||
                a[0]==172 && a[1]>=16 && a[1]<=31;
        }

        void Join(PeopleState founder)
        {
            string[] parts=invite.Split('/');
            if(parts.Length!=4 || parts[0]!="PC5" || !IPAddress.TryParse(parts[1],out var ip) || !PrivateV4(ip)
                || !int.TryParse(parts[2],out int port) || port<1 || port>65535 || !Guid.TryParseExact(parts[3],"N",out _))
                throw new FormatException();
            guest=new AllianceClient(ip,port,teamSave.Version,parts[3],founder,Time.realtimeSinceStartupAsDouble);
        }

        void NetworkError()
        {
            Lobby();
            Say(T("Verbindung fehlgeschlagen. Einladung und Host prüfen.","Connection failed. Check host and invitation."));
        }

        ZoneResult Issue(Intent kind,int a=0,int b=0,int c=0)=>Submit(new AllianceOrder{kind=kind,a=a,b=b,c=c});
        ZoneResult Submit(AllianceOrder order)
        {
            if(board==null) return ZoneResult.Invalid;
            order.tick=board.tick;
            order.revision=board.revision;
            order.person=World.LeaderId;
            order.seat=board.seat;
            order.sequence=++localSequence;
            if(server!=null) return server.Group.Apply(0,order);
            try { guest.Submit(order); return ZoneResult.Ok; }
            catch(IOException) { NetworkError(); return ZoneResult.Invalid; }
        }

        void MoveAlliance(int x,int z)
        {
            double now=Time.realtimeSinceStartupAsDouble;
            bool stopped=x==0 && z==0;
            if(stopped && moveX==0 && moveZ==0 || !stopped && now<nextMove) return;
            moveX=x; moveZ=z;
            nextMove=now+.08;
            Issue(Intent.Move,x,z);
        }

        void ShowDistrict(Dynasty next,AllianceBoard info)
        {
            bool first=board==null;
            bool transition=first || board.revision!=info.revision;
            bool inherited=!transition && World.LeaderId!=next.World.LeaderId;
            bool victory=!first && !World.Peaceful && next.World.Peaceful;
            bool finished=info.failed>=0 && (first || board.failed<0);
            bool groupWon=info.won && !first && !board.won;
            bool parcel=Campaign!=null && (Campaign.Parcels.Count!=next.Parcels.Count ||
                server!=null && !ReferenceEquals(World,next.World));
            if(first && guest!=null) lastInvite=invite;
            localSequence=transition?info.sequence:Math.Max(info.sequence,localSequence);
            board=info;
            Campaign=next;
            if(transition || inherited || finished || parcel)
            {
                moveX=moveZ=0;
                recipient=(info.seat+1)%info.leaders.Length;
                Present(next.World,transition?32:heading,transition?9:pitch,true);
                if(finished) Open(Page.Team);
                if(inherited) Say(T("Neue Führung   ","New leader   ")+World.People.leaderName);
                return;
            }
            if(!ReferenceEquals(World,next.World))
            {
                last=FrontView.Feet(World);
                World=next.World;
                view.Follow(World);
                accumulator=0;
            }
            selected.RemoveWhere(id=>Zone.FighterById(id)?.State!=UnitState.Active);
            if(Zone.CivilianById(worker)?.IsActive!=true) worker=-1;
            if(visitor>0 && Zone.CivilianById(visitor)?.IsActive!=true) visitor=-1;
            if(victory || groupWon) Open(Page.Result);
            Sync();
        }

        void PumpAlliance(float dt)
        {
            double now=Time.realtimeSinceStartupAsDouble;
            if(guest!=null)
            {
                try
                {
                    var v=guest.Pump(now);
                    if(v!=null)
                    {
                        ShowDistrict(new Dynasty(catalog,stone,v.district),v.board);
                        if(v.error>0) Report((ZoneResult)v.error);
                    }
                    else accumulator=Math.Min(accumulator+dt,stone.TickDuration);
                }
                catch(Exception e) { Debug.LogWarning("PC5 guest: "+e.GetType().Name); NetworkError(); }
                return;
            }
            if(server==null) return;
            try { server.Pump(now); }
            catch(SocketException) { SaveAlliance(); NetworkError(); return; }
            var team=server.Group;
            if(team==null) return;
            if(board==null)
            {
                ShowDistrict(team.District(0),team.Board(0));
                SaveAlliance();
                return;
            }
            if(Suspended && board.failed<0) MoveAlliance(0,0);
            simTime+=dt;
            bool changed=false;
            while(simTime>=stone.TickDuration)
            {
                simTime-=stone.TickDuration;
                if(team.Lost>=0) { simTime=0; break; }
                last=FrontView.Feet(World);
                team.Advance();
                changed=true;
            }
            accumulator=simTime;
            if(!writeError || now>=nextSave)
            {
                try
                {
                    if(team.Transition(teamSave.Write)) { writeError=false; changed=true; }
                }
                catch(Exception e)
                {
                    writeError=true; nextSave=now+2;
                    Debug.LogWarning("PC5 transition: "+e.Message);
                }
            }
            if(changed || team.Lost>=0)
            {
                bool wasWon=board.victories[0];
                int revision=board.revision;
                ShowDistrict(team.District(0),team.Board(0));
                if(!wasWon && World.Peaceful && revision==board.revision && board.failed<0) Open(Page.Result);
            }
            if((team.Dirty && (!writeError || now>=nextSave)) || changed && team.Tick%150==0) SaveAlliance();
        }
    }
}
