using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Lumen.Simulation;
using UnityEngine;

namespace Lumen.Networking
{
    [Serializable]
    public sealed class CoopRequest
    {
        public const int CurrentProtocol=6;
        public int protocol;
        public string invite;
        public bool submit;
        public CoopOrder order;
    }

    // Only the owning seat's summary leaves the host.
    [Serializable]
    public sealed class CoopView
    {
        public int seat, players, enemies, tick, sequence, revision, flux, target, cost, votes;
        public int barracks, buildCell, livingEnemies;
        public int[] stock, army;
        public int[] available;
        public int readyMask;
        public string zone, destination;
        public DifficultyLevel difficulty;
        public bool canTravel;
        public string research;
        public bool connected, departed, accepted;
        public ZoneOutcome outcome;
        public FactionId actor;

        public static CoopView Read(CoopHost h,int seat)
        {
            var s=h.Sim;
            var id=s.PlayerAt(seat);
            var own=s.GetAiObservation(id);
            int target=h.Proposal>=0?h.Proposal:h.LastCheckpoint;
            var v=new CoopView { seat=seat,players=s.PlayerCount,enemies=s.EnemyCount,tick=s.Tick,
                zone=h.CampaignZone,destination=h.NextZone?.id,readyMask=h.ReadyMask,difficulty=h.NextDifficulty,
                canTravel=h.CanTravel,available=h.AvailableCargo(seat),
                sequence=h.Sequence(seat),revision=h.Revision,flux=h.Balance,target=target,cost=h.Quote(target),
                votes=h.Votes,stock=own.Stock,army=own.OwnFighters.ConvertAll(u=>u.Id).ToArray(),
                research=own.ActiveTechId,connected=h.EveryoneOnline,departed=h.Departed,
                outcome=s.Outcome,actor=id,barracks=-1,buildCell=-1 };
            for(int i=0;i<s.EnemyCount;i++) if(!s.Eliminated(s.EnemyAt(i))) v.livingEnemies++;
            foreach(var b in own.OwnBuildings) if(b.Kind==BuildingKind.Barracks) v.barracks=b.Id;
            for(int cell=0;cell<ZoneSimulation.CellCount;cell++)
                if(s.IsPlotFree(cell) && s.Sectors[s.SectorAt(cell)].Owner==id) { v.buildCell=cell; break; }
            return v;
        }

        public CoopOrder NewOrder(CoopAction action) => new CoopOrder {action=action,sequence=sequence+1,
            revision=revision,tick=tick,targetTick=target,cost=cost};
    }

    // Trusted LAN prototype. Never send invitations to discovery or log them.
    public sealed class CoopLan : IDisposable
    {
        readonly UdpClient socket;
        readonly CoopHost host;
        readonly string[] invites;
        readonly double[] seen;
        readonly bool[] accepted;
        public int Port => ((IPEndPoint)socket.Client.LocalEndPoint).Port;
        public string Invite(int seat) => invites[seat];

        public CoopLan(CoopHost authority,IPAddress address,int port)
        {
            host=authority;
            invites=new string[host.Sim.PlayerCount];
            seen=new double[invites.Length];
            accepted=new bool[invites.Length];
            for(int i=1;i<invites.Length;i++) invites[i]=Guid.NewGuid().ToString("N");
            socket=new UdpClient(new IPEndPoint(address,port));
        }

        public void Poll(double now)
        {
            for(int i=1;i<seen.Length;i++)
                if(now-seen[i]>4) host.Connect(i,false);
            var peer=new IPEndPoint(IPAddress.Any,0);
            for(int n=0;n<16 && socket.Available>0;n++)
            {
                byte[] bytes=socket.Receive(ref peer);
                if(bytes.Length>4096) continue;
                CoopRequest q;
                try { q=JsonUtility.FromJson<CoopRequest>(Encoding.UTF8.GetString(bytes)); }
                catch(ArgumentException) { continue; }
                if(q==null || q.protocol!=CoopRequest.CurrentProtocol) continue;
                int seat=Array.IndexOf(invites,q.invite);
                if(seat<=0) continue;
                seen[seat]=now;
                host.Connect(seat,true);
                if(q.submit && q.order!=null && q.order.sequence>host.Sequence(seat))
                    accepted[seat]=host.Submit(seat,q.order);
                var view=CoopView.Read(host,seat);
                view.accepted=accepted[seat];
                bytes=Encoding.UTF8.GetBytes(JsonUtility.ToJson(view));
                socket.Send(bytes,bytes.Length,peer);
            }
        }

        public void Dispose() => socket.Dispose();
    }

    public sealed class CoopGuest : IDisposable
    {
        readonly UdpClient socket=new UdpClient();
        readonly string invite;
        public CoopView View { get; private set; }

        public CoopGuest(IPAddress address,int port,string code)
        {
            invite=code;
            socket.Connect(address,port);
        }

        public void Send(CoopOrder order=null)
        {
            var q=new CoopRequest {protocol=CoopRequest.CurrentProtocol,invite=invite,submit=order!=null,order=order};
            byte[] data=Encoding.UTF8.GetBytes(JsonUtility.ToJson(q));
            socket.Send(data,data.Length);
        }

        public void Poll()
        {
            IPEndPoint peer=null;
            for(int n=0;n<16 && socket.Available>0;n++)
            {
                var bytes=socket.Receive(ref peer);
                if(bytes.Length>8192) continue;
                CoopView v;
                try { v=JsonUtility.FromJson<CoopView>(Encoding.UTF8.GetString(bytes)); }
                catch(ArgumentException) { continue; }
                if(v==null || v.stock==null || (v.stock.Length!=4 && v.stock.Length!=6) || v.army==null) continue;
                if(View==null || v.revision>View.revision || (v.revision==View.revision &&
                    v.tick>=View.tick && v.sequence>=View.sequence)) View=v;
            }
        }

        public void Dispose() => socket.Dispose();
    }
}
