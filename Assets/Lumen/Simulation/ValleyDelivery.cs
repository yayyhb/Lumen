using System;
using Lumen.Progression;

namespace Lumen.Simulation
{
    [Serializable]
    public sealed class ValleyRules
    {
        public string version;
        public int tickHz,walkingSpeed,carrierSpeed,gatherTicks,capacity,wood;
        public void Validate()
        {
            if(string.IsNullOrEmpty(version) || tickHz<10 || tickHz>60 ||
               walkingSpeed<1 || walkingSpeed>30 || carrierSpeed<1 || carrierSpeed>30 ||
               gatherTicks<1 || gatherTicks>600 || capacity<1 || capacity>100 ||
               wood<1 || wood>100) throw new ArgumentException("Invalid valley data");
        }
    }

    [Serializable]
    public sealed class ValleyState
    {
        public int tick,x,z,workerX,remaining,personal,delegated,leaderTime,workerTime;
        public CivilianJob leaderJob,workerJob;
        public bool halted;
    }

    public enum ValleyOrder { Gather, Deposit, Delegate, CancelPersonal, CancelWorker }
    public enum ValleyResult { Ok, Far, Busy, Taken, Empty, Full, Nothing, Carrying, Interrupted, Invalid }

    // Positions are centimetres. The short unobstructed path between both doors has a fixed z.
    public sealed class ValleyDelivery
    {
        public const int SourceX=-370, StoreX=370, SiteZ=530, LaneZ=360, Reach=290;
        public readonly ValleyRules Rules;
        readonly ResourceDeposit wood;
        readonly FactionState camp;
        readonly CivilianEntity leader,worker;
        public int Tick {get; private set;}
        public int X {get; private set;}
        public int Z {get; private set;}
        public int WorkerX {get; private set;}
        public int Personal {get; private set;}
        public int Delegated {get; private set;}
        public bool WorkerHalted {get; private set;}
        public int Remaining => wood.Remaining;
        public int Stock => camp.Stock[0];
        public int Incoming => camp.Incoming[0];
        public int Load => leader.Cargo(0);
        public int WorkerLoad => worker.Cargo(0);
        public CivilianJob Job => leader.Task;
        public CivilianJob WorkerJob => worker.Task;
        public int GatherLeft => leader.Timer;
        public bool Finished => Stock==Math.Min(Rules.capacity,Rules.wood);

        public ValleyDelivery(ValleyRules rules,ResearchGraph graph,ValleyState saved=null)
        {
            rules.Validate();
            Rules=rules;
            var s=saved ?? new ValleyState{x=-60,z=-240,remaining=rules.wood};
            if(s.tick<0 || !Walkable(s.x,s.z) || s.workerX<SourceX || s.workerX>StoreX ||
               s.remaining<0 || s.remaining>rules.wood || s.personal<0 || s.personal>rules.capacity ||
               s.delegated<0 || s.delegated>rules.capacity || (s.halted && s.workerJob!=CivilianJob.Deliver))
                throw new ArgumentException("Invalid valley snapshot");
            Tick=s.tick;
            X=s.x;
            Z=s.z;
            WorkerX=s.workerX;
            WorkerHalted=s.halted;
            Personal=s.personal;
            Delegated=s.delegated;
            camp=new FactionState(FactionId.Player,new[]{Personal+Delegated,0,0,0},graph);
            camp.Gathered[0]=rules.wood-s.remaining;
            wood=new ResourceDeposit(1,0,0,s.remaining);
            leader=Restore(1,s.leaderJob,s.leaderTime);
            worker=Restore(2,s.workerJob,s.workerTime);
            if(Stock+Incoming>rules.capacity || Stock+Load+WorkerLoad+Remaining!=rules.wood)
                throw new ArgumentException("Inconsistent wood balance");
        }

        CivilianEntity Restore(int id,CivilianJob job,int timer)
        {
            var c=new CivilianEntity(id,FactionId.Player,0);
            if(job==CivilianJob.Gather)
            {
                if(timer<1 || timer>Rules.gatherTicks || (id==1?!Near(SourceX):WorkerX!=SourceX))
                    throw new ArgumentException("Invalid gathering");
            }
            else if(timer!=0) throw new ArgumentException("Invalid timer");
            switch(job)
            {
                case CivilianJob.Idle: break;
                case CivilianJob.Out when id==2:
                case CivilianJob.Gather:
                    if(!ResourceTransfer.Reserve(camp,c,wood,Rules.capacity))
                        throw new ArgumentException("Duplicate claim");
                    break;
                case CivilianJob.Deliver:
                    c.Item=0;
                    c.Bag[0]=1;
                    camp.Incoming[0]++;
                    break;
                default: throw new ArgumentException("Invalid job");
            }
            c.Task=job;
            c.Timer=timer;
            return c;
        }

        public ValleyState Snapshot() => new ValleyState
        {
            tick=Tick,x=X,z=Z,workerX=WorkerX,remaining=Remaining,personal=Personal,delegated=Delegated,
            leaderTime=leader.Timer,workerTime=worker.Timer,leaderJob=Job,workerJob=WorkerJob,halted=WorkerHalted
        };

        static bool Walkable(int x,int z) => x>=-840 && x<=840 && z>=-620 && z<=1000 &&
            !(Math.Abs(x-SourceX)<158 && Math.Abs(z-SiteZ)<111) &&
            !(Math.Abs(x-StoreX)<202 && z>SiteZ-95 && z<SiteZ+329);

        public bool Near(int x)
        {
            int dx=X-x,dz=Z-SiteZ;
            return dx*dx+dz*dz<=Reach*Reach && (x!=StoreX || (Z<=SiteZ-95 && Math.Abs(dx)<=200));
        }

        public ValleyResult Can(ValleyOrder order)
        {
            switch(order)
            {
                case ValleyOrder.Gather:
                    if(!Near(SourceX)) return ValleyResult.Far;
                    if(Load>0) return ValleyResult.Carrying;
                    if(Job!=CivilianJob.Idle) return ValleyResult.Busy;
                    break;
                case ValleyOrder.Delegate:
                    if(WorkerHalted) return ValleyResult.Ok;
                    if(WorkerJob!=CivilianJob.Idle) return ValleyResult.Busy;
                    break;
                case ValleyOrder.Deposit:
                    if(!Near(StoreX)) return ValleyResult.Far;
                    return Load==1?ValleyResult.Ok:ValleyResult.Nothing;
                case ValleyOrder.CancelPersonal:
                    if(Load>0) return ValleyResult.Carrying;
                    return Job==CivilianJob.Gather?ValleyResult.Ok:ValleyResult.Nothing;
                case ValleyOrder.CancelWorker:
                    return WorkerJob!=CivilianJob.Idle && !WorkerHalted?ValleyResult.Ok:ValleyResult.Nothing;
                default: return ValleyResult.Invalid;
            }
            if(Stock+Incoming>=Rules.capacity) return ValleyResult.Full;
            if(Remaining==0) return ValleyResult.Empty;
            return wood.ReservedByWorkerId<0?ValleyResult.Ok:ValleyResult.Taken;
        }

        public ValleyResult Execute(ValleyOrder order)
        {
            var result=Can(order);
            if(result!=ValleyResult.Ok) return result;
            switch(order)
            {
                case ValleyOrder.Gather:
                case ValleyOrder.Delegate:
                    var c=order==ValleyOrder.Gather?leader:worker;
                    if(c==worker && WorkerHalted) { WorkerHalted=false; break; }
                    if(!ResourceTransfer.Reserve(camp,c,wood,Rules.capacity)) return ValleyResult.Invalid;
                    if(c==worker) c.Task=CivilianJob.Out;
                    else StartGather(c);
                    break;
                case ValleyOrder.Deposit:
                    ResourceTransfer.Deliver(camp,leader);
                    Personal++;
                    break;
                case ValleyOrder.CancelWorker:
                    if(WorkerLoad>0) WorkerHalted=true;
                    else Release(worker);
                    break;
                case ValleyOrder.CancelPersonal: Release(leader); break;
            }
            return ValleyResult.Ok;
        }

        void Release(CivilianEntity c)
        {
            if(wood.ReservedByWorkerId!=c.Id) throw new InvalidOperationException("Reservation mismatch");
            wood.ReservedByWorkerId=-1;
            camp.Incoming[0]--;
            c.Item=c.TargetDepositCell=-1;
            c.Timer=0;
            c.Task=CivilianJob.Idle;
        }

        void StartGather(CivilianEntity c)
        {
            c.Timer=Rules.gatherTicks;
            c.Task=CivilianJob.Gather;
        }

        void Gather(CivilianEntity c)
        {
            if(--c.Timer!=0) return;
            ResourceTransfer.PickUp(camp,c,wood);
            c.Task=CivilianJob.Deliver;
        }

        public ValleyResult Step(int x=0,int z=0)
        {
            if(x< -100 || x>100 || z< -100 || z>100) throw new ArgumentOutOfRangeException();
            Tick++;
            int divisor=Math.Max(100,(int)Math.Sqrt(x*x+z*z));
            int nx=X+x*Rules.walkingSpeed/divisor,nz=Z+z*Rules.walkingSpeed/divisor;
            if(Walkable(nx,Z)) X=nx;
            if(Walkable(X,nz)) Z=nz;
            var result=ValleyResult.Ok;
            if(Job==CivilianJob.Gather)
            {
                if(!Near(SourceX)) { Release(leader); result=ValleyResult.Interrupted; }
                else Gather(leader);
            }
            if(WorkerHalted) return result;
            switch(WorkerJob)
            {
                case CivilianJob.Out:
                    WorkerX=Math.Max(SourceX,WorkerX-Rules.carrierSpeed);
                    if(WorkerX==SourceX) StartGather(worker);
                    break;
                case CivilianJob.Gather: Gather(worker); break;
                case CivilianJob.Deliver:
                    WorkerX=Math.Min(StoreX,WorkerX+Rules.carrierSpeed);
                    if(WorkerX==StoreX)
                    {
                        ResourceTransfer.Deliver(camp,worker);
                        Delegated++;
                    }
                    break;
            }
            return result;
        }
    }
}
