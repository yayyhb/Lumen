using Lumen.Simulation;
using UnityEngine;
using static Lumen.FrontArt;

namespace Lumen
{
    public sealed partial class FrontView
    {
        sealed class Villager
        {
            public Transform torso,head,tool,heart;
            public readonly Transform[] arm=new Transform[2],forearm=new Transform[2],
                thigh=new Transform[2],shin=new Transform[2];
        }

        Body CreateVillager(CivilianEntity person)
        {
            var b=new Body();
            var v=b.resident=new Villager();
            int variant=person.Id%15;
            int color=person.Owner==FactionId.Player?Teal:Red;
            int key=2000+variant*10+(int)person.Owner*200;
            b.main=new GameObject("Resident "+person.Id).transform;
            b.main.SetParent(root,false);
            b.main.localRotation=Quaternion.Euler(0,180,0);
            b.selected=Shape("Selection",ring,Vector3.zero,b.main);
            v.torso=Shape("Tunic",Cached(key,()=>VillagerArt.Torso(color,variant)),P(0,.75f,0),b.main);
            v.head=Shape("Head",Cached(key+1,()=>VillagerArt.Head(variant)),P(0,.65f,0),v.torso);
            b.load=Shape("Cargo",null,P(0,.26f,.452f),v.torso);
            for(int i=0;i<2;i++)
            {
                float side=i==0?-1:1;
                v.arm[i]=Shape("Shoulder",Cached(key+2,()=>VillagerArt.Arm(color,variant)),
                    P(side*.246f,.484f,0),v.torso);
                v.forearm[i]=Shape("Elbow",Cached(key+3,()=>VillagerArt.Forearm(variant)),
                    P(0,-.29f,0),v.arm[i]);
                v.thigh[i]=Shape("Thigh",Cached(2501,()=>VillagerArt.Leg(false)),P(side*.113f,.75f,0),b.main);
                v.shin[i]=Shape("Boot",Cached(2502,()=>VillagerArt.Leg(true)),P(0,-.34f,0),v.thigh[i]);
            }
            v.tool=Shape("Hand tool",null,P(0,-.273f,0),v.forearm[1]);
            v.tool.localRotation=Quaternion.Euler(0,0,180);
            actors.Add(person.Id,b);
            return b;
        }

        // Stable lanes across a shared cell, including the first three arrivals at the store.
        Vector3 ResidentOffset(CivilianEntity person)
        {
            int index=0;
            foreach(var c in run.Zone.Civilians)
            {
                if(c.Id==person.Id) break;
                if(c.Owner==person.Owner) index++;
            }
            if(index<9)
                return P((index%3-1)*.92f,0,index<3?0:index<6?-.86f:.86f);
            int ring=(index-9)/12;
            float angle=(index-9)*Mathf.PI/6;
            return P(Mathf.Cos(angle),0,Mathf.Sin(angle))*(1.9f+ring*.8f);
        }

        void ResidentActor(CivilianEntity c,float t,float fraction,int cargo,bool selected)
        {
            bool shown=c.Task!=CivilianJob.Exited && (c.Owner==FactionId.Player || run.Visible(c.Cell));
            if(!actors.TryGetValue(c.Id,out var b))
            {
                if(!shown) return;
                b=CreateVillager(c);
            }
            b.main.gameObject.SetActive(shown);
            if(!shown) return;
            var v=b.resident;
            b.main.localScale=Vector3.one*(c.Dependent?.62f:1f);
            v.head.localScale=Vector3.one*(c.Dependent?1.26f:1f);
            float since=(run.Zone.Tick-c.PairedAt+fraction)*run.Zone.Rules.TickDuration;
            if(c.PartnerId!=0 && c.IsActive && since<3f)
            {
                if(v.heart==null) v.heart=Shape("Heart",Cached(2510,VillagerArt.Heart),Vector3.zero,b.main);
                v.heart.gameObject.SetActive(true);
                v.heart.localPosition=P(0,2.1f+.12f*since+.055f*Mathf.Sin(6*since),0);
                v.heart.localScale=Vector3.one*(1+.1f*Mathf.Sin(9*since))*Mathf.Clamp01((3-since)*3);
            }
            else if(v.heart!=null) v.heart.gameObject.SetActive(false);
            var offset=ResidentOffset(c);
            if(c.Cell==c.Target && (c.Task==CivilianJob.SupplySite || c.Task==CivilianJob.BuildSite))
                offset=Vector3.Lerp(offset,P(-.92f,0,1.22f),t);
            if(run.Zone.Valley.OnRiver(ZoneSimulation.CellZ(c.Cell))) offset.x*=.8f;
            Vector3 from=Point(c.From),to=Point(c.Cell);
            b.main.position=RiverLandscape.OnGround(Vector3.Lerp(from,to,t)+offset,run.Zone.Valley);
            bool walking=c.From!=c.Cell && t<1;
            var action=run.Zone.ActivityOf(c);
            bool sitting=action==VillageActivity.Resting;
            var friend=run.Zone.ConversationPartner(c);
            bool gathering=c.Task==CivilianJob.Gather;
            bool building=c.Task==CivilianJob.BuildSite && run.Zone.BuilderPresent(run.Zone.BuildingById(c.TargetBuildingId));
            bool making=c.Task==CivilianJob.Craft || building;
            bool usingTool=making || (gathering && c.Item!=2);
            bool carrying=cargo>=0 && !making;
            float clock=(run.Zone.Tick+fraction)*run.Zone.Rules.TickDuration;
            float phase=clock*3.1f+c.Id;
            float beat=Mathf.Sin(phase*3);
            float stride=walking?Mathf.Sin(t*Mathf.PI*2):0;
            var facing=Vector3.back;
            if(walking) facing=to-from;
            else if(friend!=null) facing=ResidentOffset(friend)-offset;
            else if(gathering) facing=Point(c.TargetDepositCell)-b.main.position;
            else if(making && run.Zone.BuildingById(c.TargetBuildingId) is BuildingEntity shop)
                facing=Point(shop.Cell)-b.main.position;
            else if(c.Task!=CivilianJob.Idle && c.Cell!=c.Target) facing=Point(c.Target)-to;
            else if(sitting) facing=Quaternion.Euler(0,offset.x*36,0)*Vector3.back;
            facing.y=0;
            if(facing.sqrMagnitude>.001f) b.main.rotation=Quaternion.LookRotation(facing);
            if(v.heart!=null && v.heart.gameObject.activeSelf)
            {
                var facingEye=b.main.position-Feet(run);
                facingEye.y=0;
                if(facingEye.sqrMagnitude>.001f) v.heart.rotation=Quaternion.LookRotation(facingEye);
            }

            // Seated on the ground, knees raised and heels ahead of the hips.
            float hips=sitting?.146f:.75f-.044f*Mathf.Abs(stride);
            float lean=usingTool?14+beat*10:gathering?31+beat*5:walking?6:sitting?9:0;
            v.torso.localPosition=P(0,hips+.006f*Mathf.Sin(phase),0);
            v.torso.localRotation=Quaternion.Euler(lean,walking?stride*5:0,0);
            v.head.localRotation=Quaternion.Euler(friend!=null?Mathf.Sin(phase)*6:usingTool?12:0,
                walking?0:Mathf.Sin(phase*.47f)*11,0);
            for(int i=0;i<2;i++)
            {
                float side=i==0?-1:1;
                bool gesture=friend!=null && i==(c.Id%2);
                float shoulder=side*stride*24;
                float elbow=-14;
                if(carrying) { shoulder=-15; elbow=-88; }
                else if(gathering || making)
                {
                    shoulder=usingTool?(i==1?-50+42*beat:-21):(-26+beat*side*15);
                    elbow=i==1?-50:-28;
                }
                else if(gesture) { shoulder=-22+Mathf.Sin(phase)*12; elbow=-78+17*Mathf.Cos(phase); }
                else if(sitting) { shoulder=-16; elbow=-76; }
                v.arm[i].localRotation=Quaternion.Euler(shoulder,0,side*(sitting?-6:carrying?2:9));
                v.forearm[i].localRotation=Quaternion.Euler(elbow,0,carrying || sitting?-side*15:0);
                v.thigh[i].localPosition=P(side*.113f,hips,0);
                v.thigh[i].localRotation=Quaternion.Euler(sitting?-120:-stride*side*29,sitting?side*8:0,0);
                v.shin[i].localRotation=Quaternion.Euler(sitting?70:Mathf.Max(0,stride*side)*24,0,0);
            }
            v.tool.gameObject.SetActive(usingTool);
            if(usingTool)
            {
                bool axe=gathering && c.Item==0;
                Change(v.tool,axe?2503:2504,()=>VillagerArt.Tool(axe));
            }
            b.selected.gameObject.SetActive(selected);
            b.load.gameObject.SetActive(carrying);
            if(carrying)
            {
                // Lift the load with the chest and lower it at the receiving end.
                float lower=c.Cell==c.Target?Mathf.SmoothStep(0,.12f,t):0;
                b.load.localPosition=P(0,.26f-lower+.012f*Mathf.Abs(stride),.452f+.48f*lower);
                for(int i=0;i<2;i++)
                    v.forearm[i].localRotation=Quaternion.Euler(-88+lower*160,0,i==0?15:-15);
                if(c.Task==CivilianJob.SupplySite)
                {
                    var kind=run.Zone.BuildingById(c.TargetBuildingId).Kind;
                    Change(b.load,3120+(int)kind,()=>ConstructionArt.Bundle(kind));
                }
                else if(cargo==2) Change(b.load,4900+(int)c.FoodCargo,()=>FoodArt.Basket(true,c.FoodCargo));
                else Change(b.load,200+cargo,()=>Item(cargo));
                b.load.localRotation=cargo==2?Quaternion.identity:Quaternion.Euler(0,90,0);
            }
        }
    }
}
