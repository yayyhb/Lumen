using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;
using Lumen.Simulation;
using Lumen.Campaign;

namespace Lumen.Networking
{
    [Serializable]
    public sealed class AllianceMessage
    {
        public int protocol;
        public string version,key;
        public bool submit;
        public int reply;
        public AllianceOrder order;
        public string leader,home,rival;
        public LeaderLook look;
    }

    // Length-prefixed TCP. Bounded buffering and per-frame work on the Unity main thread.
    sealed class ValleyPipe : IDisposable
    {
        readonly Socket socket;
        readonly int limit;
        readonly byte[] header=new byte[4];
        byte[] body,output;
        int read,sent;
        public bool Free=>output==null;
        public ValleyPipe(Socket connection,int max)
        {
            socket=connection; limit=max;
            socket.Blocking=false;
            socket.NoDelay=true;
        }
        public void Dispose()=>socket.Dispose();

        public void Queue(object message)
        {
            if(!Free) throw new IOException("Send queue busy");
            var data=Encoding.UTF8.GetBytes(JsonUtility.ToJson(message));
            output=new byte[4+data.Length];
            BitConverter.GetBytes(data.Length).CopyTo(output,0);
            data.CopyTo(output,4);
            sent=0;
            Flush();
        }

        public void Flush()
        {
            if(Free || !socket.Poll(0,SelectMode.SelectWrite)) return;
            int n=socket.Send(output,sent,output.Length-sent,SocketFlags.None,out var error);
            if(error==SocketError.WouldBlock) return;
            if(n<=0) throw new IOException("Link lost");
            sent+=n;
            if(sent==output.Length) output=null;
        }

        public T Read<T>() where T:class
        {
            while(socket.Poll(0,SelectMode.SelectRead))
            {
                var target=body??header;
                int n=socket.Receive(target,read,target.Length-read,SocketFlags.None,out var error);
                if(error==SocketError.WouldBlock) return null;
                if(n<=0) throw new IOException("Disconnected");
                read+=n;
                if(read!=target.Length) return null;
                read=0;
                if(body==null)
                {
                    int length=BitConverter.ToInt32(header,0);
                    if(length<2 || length>limit) throw new InvalidDataException("Invalid frame");
                    body=new byte[length];
                    continue;
                }
                string text=Encoding.UTF8.GetString(body);
                body=null;
                return JsonUtility.FromJson<T>(text)??throw new InvalidDataException("Empty frame");
            }
            return null;
        }
    }

    public sealed class AllianceServer : IDisposable
    {
        public const int Protocol=52;
        readonly TcpListener listener;
        readonly string version;
        readonly string[] keys;
        readonly Dynasty[] seats;
        readonly Alliance saved;
        readonly CampaignCatalog catalog;
        readonly ZoneRules stone;
        readonly List<Peer> clients=new List<Peer>();
        public Alliance Group {get; private set;}
        public int Count=>seats.Length;
        public int Port=>((IPEndPoint)listener.LocalEndpoint).Port;
        public string Key(int seat)=>keys[seat];
        public bool Resuming=>saved!=null && Group==null;
        public string Leader(int seat)=>seats[seat]?.World.People.leaderName;
        public bool Online(int seat)=>seat==0 || clients.Exists(p=>p.seat==seat);
        int ConnectedCount()
        {
            int count=1;
            foreach(var peer in clients) if(peer.seat>0) count++;
            return count;
        }
        public int ResponseMs(int seat)=>clients.Find(p=>p.seat==seat)?.responseMs??0;

        sealed class Peer
        {
            public ValleyPipe pipe;
            public int seat=-1,error;
            public double last,next;
            public int probe,responseMs;
            public double sent;
            public bool awaiting;

            public void Measure(AllianceView view,double now)
            {
                if(probe==0 || !awaiting && now-sent>=1)
                {
                    sent=now;
                    awaiting=true;
                    view.probe=++probe;
                }
                view.responseMs=responseMs;
            }

            public void ReceiveReply(int reply,double now)
            {
                if(!awaiting || reply!=probe) return;
                awaiting=false;
                responseMs=Math.Max(1,(int)Math.Round((now-sent)*1000));
            }
        }

        public AllianceServer(IPAddress address,int port,string version,CampaignCatalog catalog,ZoneRules stone,
            Dynasty founder,int count,Alliance resume=null)
        {
            if(count<2 || count>4 || (resume!=null && resume.Count!=count)) throw new ArgumentException();
            this.version=version; this.catalog=catalog; this.stone=stone;
            saved=resume;
            keys=new string[count];
            seats=new Dynasty[count];
            seats[0]=resume==null?founder:resume.District(0);
            for(int i=1;i<count;i++)
            {
                seats[i]=resume?.District(i);
                keys[i]=Guid.NewGuid().ToString("N");
            }
            listener=new TcpListener(address,port);
            listener.Start(8);
        }

        bool Welcome(Peer peer,AllianceMessage message)
        {
            if(message.protocol!=Protocol || message.version!=version || message.submit) return false;
            int seat=Array.IndexOf(keys,message.key);
            if(seat<=0 || Online(seat)) return false;
            if(Group==null && seats[seat]==null)
            {
                if(!RiverScenario.NameAllowed(message.leader) || !RiverScenario.Allows(RiverScenario.Id,message.home,message.rival)
                    || message.look==null) return false;
                var host=seats[0].World.Zone;
                var w=new FrontRun(stone,host.Difficulty,host.EnemyPersonality,(ulong)(42+seat));
                w.CreatePeople(new PeopleState{leaderName=message.leader,profileName=message.leader,look=message.look,
                    home=message.home,rival=message.rival});
                seats[seat]=new Dynasty(catalog,stone,w);
            }
            peer.seat=seat;
            if(Group==null)
            {
                for(int i=1;i<Count;i++) if(!Online(i)) return true;
                Group=saved??new Alliance(seats);
                for(int i=1;i<Count;i++) Group.Connect(i,true);
            }
            else Group.Connect(seat,true);
            return true;
        }

        public void Pump(double now)
        {
            if(listener.Pending() && clients.Count<8)
                clients.Add(new Peer{pipe=new ValleyPipe(listener.AcceptSocket(),16384),last=now});
            for(int i=clients.Count-1;i>=0;i--)
            {
                var p=clients[i];
                try
                {
                    if(now-p.last>4) throw new IOException("Timeout");
                    p.pipe.Flush();
                    for(int n=0;n<16;n++)
                    {
                        var message=p.pipe.Read<AllianceMessage>();
                        if(message==null) break;
                        if(message.protocol!=Protocol || message.version!=version) throw new IOException("Incompatible");
                        p.last=now;
                        p.ReceiveReply(message.reply,now);
                        if(p.seat<0)
                        {
                            if(!Welcome(p,message)) throw new IOException("Invitation rejected");
                        }
                        else if(message.submit && Group!=null)
                        {
                            var result=Group.Apply(p.seat,message.order);
                            if(result!=ZoneResult.Ok) p.error=(int)result;
                        }
                    }
                    if(p.seat<0 || !p.pipe.Free || now<p.next) continue;
                    var view=Group==null?new AllianceView{error=-1,waitingSeat=p.seat,
                        connected=ConnectedCount(),total=Count}:AllianceView.For(Group,p.seat);
                    p.Measure(view,now);
                    if(Group!=null) view.error=p.error;
                    p.pipe.Queue(view);
                    p.next=now+(Group==null?.5:.098);
                    p.error=0;
                }
                catch(Exception e) when(e is IOException || e is SocketException || e is ArgumentException ||
                    e is InvalidOperationException || e is IndexOutOfRangeException || e is NullReferenceException)
                {
                    if(p.seat>0) Group?.Connect(p.seat,false);
                    p.pipe.Dispose();
                    clients.RemoveAt(i);
                }
            }
        }

        public void Dispose()
        {
            listener.Stop();
            foreach(var p in clients)
            {
                if(p.seat>0) Group?.Connect(p.seat,false);
                p.pipe.Dispose();
            }
            clients.Clear();
        }
    }

    public sealed class AllianceClient : IDisposable
    {
        readonly Socket socket=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp);
        readonly IAsyncResult pending;
        readonly AllianceMessage hello;
        readonly Queue<AllianceOrder> orders=new Queue<AllianceOrder>();
        ValleyPipe pipe;
        double last,next;
        public int ResponseMs {get; private set;}
        public int WaitingSeat {get; private set;}
        public int Connected {get; private set;}
        public int Total {get; private set;}
        int reply;
        public AllianceClient(IPAddress address,int port,string version,string key,PeopleState profile,double now)
        {
            last=now;
            hello=new AllianceMessage{protocol=AllianceServer.Protocol,version=version,key=key,leader=profile?.leaderName,
                home=profile?.home,rival=profile?.rival,look=profile?.look};
            try { pending=socket.BeginConnect(address,port,null,null); }
            catch { socket.Dispose(); throw; }
        }
        public void Submit(AllianceOrder order)
        {
            if(orders.Count>=32) throw new IOException("Too many pending orders");
            orders.Enqueue(order);
        }
        public AllianceView Pump(double now)
        {
            if(now-last>6) throw new IOException("Host unavailable");
            if(pipe==null)
            {
                if(!pending.IsCompleted) return null;
                socket.EndConnect(pending);
                pipe=new ValleyPipe(socket,4*1024*1024);
                pipe.Queue(hello);
                next=now+0.5;
            }
            pipe.Flush();
            AllianceView latest=null;
            for(int i=0;i<4;i++)
            {
                var v=pipe.Read<AllianceView>();
                if(v==null) break;
                last=now;
                if(v.probe>0) reply=v.probe;
                ResponseMs=v.responseMs;
                if(v.error==-1)
                {
                    WaitingSeat=v.waitingSeat;
                    Connected=v.connected;
                    Total=v.total;
                    continue;
                }
                if(latest!=null && latest.error!=0 && v.error==0) v.error=latest.error;
                latest=v;
            }
            // After a zone change the host rejects older revisions without consuming their sequence.
            if(latest!=null)
                while(orders.Count>0 && orders.Peek().revision<latest.board.revision) orders.Dequeue();
            if(pipe.Free && (reply!=0 || orders.Count>0 || now>=next))
            {
                bool submit=orders.Count>0;
                pipe.Queue(new AllianceMessage{version=hello.version,protocol=hello.protocol,submit=submit,
                    reply=reply,order=submit?orders.Dequeue():null});
                reply=0;
                next=now+.5;
            }
            return latest;
        }
        public void Dispose()=>socket.Dispose();
    }
}
