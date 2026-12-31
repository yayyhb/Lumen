using System.Collections.Generic;
using Lumen.Simulation;
using UnityEngine;
using static Lumen.FrontArt;

namespace Lumen
{
    public sealed partial class FrontView
    {
        Transform forearm;
        Transform[] chips;
        sealed class TreeMotion
        {
            public Transform Trunk;
            public float StartTick;
            public Vector3 Axis;
        }
        readonly Dictionary<int,TreeMotion> falls=new Dictionary<int,TreeMotion>();

        public static float HarvestFraction(FrontRun world,float fraction)
        {
            int duration=world.Zone.Rules.gatherTicks;
            return Mathf.Clamp01((duration-world.GatherLeft+Mathf.Clamp01(fraction))/duration);
        }

        static int Depletion(ResourceDeposit d,ZoneRules rules)=>
            Mathf.Clamp(3-Mathf.CeilToInt(3f*d.Remaining/rules.depositAmounts[d.ResourceIndex]),0,3);

        // Only animate a change actually seen by this view. A loaded or rediscovered grove
        // is drawn in its current state, without replaying unseen work.
        void StartFall(Transform source,int cell,int stage,int variant,float time)
        {
            if(!falls.TryGetValue(cell,out var motion))
            {
                motion=new TreeMotion{Trunk=Shape("Falling tree",null,Vector3.zero,source)};
                motion.Trunk.GetComponent<MeshRenderer>().sharedMaterial=riverMaterial;
                falls.Add(cell,motion);
            }
            var trunk=motion.Trunk;
            Change(trunk,4600+variant*3+stage,()=>RiverFlora.FallingTree(stage,variant));
            trunk.localPosition=RiverFlora.Stump(stage);
            trunk.localRotation=Quaternion.identity;
            trunk.gameObject.SetActive(true);
            motion.StartTick=time;
            var away=Vector3.ProjectOnPlane(trunk.position-Feet(run),Vector3.up).normalized;
            motion.Axis=Vector3.Cross(Vector3.up,Quaternion.AngleAxis(47,Vector3.up)*away);
        }

        void AnimateFalls(float time)
        {
            foreach(var pair in falls)
            {
                var motion=pair.Value;
                var trunk=motion.Trunk;
                if(!trunk.gameObject.activeSelf) continue;
                float t=(time-motion.StartTick)*run.Zone.Rules.TickDuration;
                if(t<0 || t>=1.55f || !run.Visible(pair.Key))
                {
                    trunk.gameObject.SetActive(false);
                    continue;
                }
                float tilt=Mathf.Clamp01(t/1.14f);
                float rebound=t<=1.14f?0:4*Mathf.Sin(Mathf.PI*(t-1.14f)/.41f);
                trunk.localRotation=Quaternion.AngleAxis(83*tilt*tilt-rebound,motion.Axis);
            }
        }

        void HideHarvest()
        {
            if(forearm!=null) forearm.gameObject.SetActive(false);
            if(chips!=null) foreach(var chip in chips) chip.gameObject.SetActive(false);
        }

        void SwingTool(float fraction)
        {
            bool axe=run.GatherItem==0;
            var d=run.Zone.DepositAt(run.Gathering);
            var camera=held.parent;
            int stage=Depletion(d,run.Zone.Rules);
            var contact=Point(d.Cell)+(axe?RiverFlora.BarkPoint(stage,d.Cell%5):Vector3.up*(.95f-.18f*stage));
            var normal=Vector3.ProjectOnPlane(camera.position-contact,Vector3.up).normalized;
            contact+=normal*(axe?.165f+.034f*stage:.685f);
            float progress=HarvestFraction(run,fraction);
            float cycle=Mathf.Min(progress*2,1.9999f);
            float phase=cycle-Mathf.Floor(cycle);
            const float impact=.64f;
            float hit=phase<impact?Mathf.SmoothStep(0,1,Mathf.InverseLerp(.16f,impact,phase)):
                Mathf.SmoothStep(1,0,Mathf.InverseLerp(impact+.10f,1,phase));
            float lift=phase<.32f?Mathf.Sin(Mathf.PI*phase/.32f):0;
            var start=Quaternion.Euler(12-11*lift,axe?-29:-15,axe?-18:-10);
            var end=Quaternion.Euler(axe?42:49,axe?-27:-21,axe?12:5);
            // Align the cutting edge with the source in the camera projection. Keep the
            // wrist inside the normal reach of the arm as the leader moves or looks around.
            var ray=camera.InverseTransformPoint(contact);
            var mark=ray.z>.1f?ray/ray.z:Vector3.forward;
            var tip=P(Mathf.Clamp(mark.x,-.19f,.17f),Mathf.Clamp(mark.y,-.18f,.12f),1);
            var grip=Vector3.Lerp(P(.32f,-.187f+.036f*lift,.659f),tip-end*HarvestArt.Tip(axe),hit);
            held.localPosition=grip;
            held.localRotation=Quaternion.Slerp(start,end,hit);
            if(forearm==null) forearm=Shape("Working arm",Make(HarvestArt.Arm(LeaderStudio.Skin[run.SkinTone],
                LeaderStudio.Cloth[run.Sleeve])),Vector3.zero,camera);
            forearm.gameObject.SetActive(true);
            forearm.localPosition=grip+P(.044f,-.02f,-.026f);
            var arm=P(.45f,-.42f,.20f)-forearm.localPosition;
            forearm.localRotation=Quaternion.LookRotation(arm);
            forearm.localScale=P(1,1,arm.magnitude);
            float age=(cycle-(cycle<1+impact?impact:1+impact))*.5f*run.Zone.Rules.gatherTicks*run.Zone.Rules.TickDuration;
            Scatter(axe,contact,normal,age);
        }

        void Scatter(bool axe,Vector3 contact,Vector3 normal,float age)
        {
            bool show=age>=0 && age<.31f;
            if(chips==null)
            {
                if(!show) return;
                chips=new Transform[9];
                for(int i=0;i<chips.Length;i++) chips[i]=Shape("Chip",null,Vector3.zero);
            }
            var tangent=Vector3.Cross(Vector3.up,normal);
            for(int i=0;i<chips.Length;i++)
            {
                var chip=chips[i];
                chip.gameObject.SetActive(show);
                if(!show) continue;
                Change(chip,axe?4700:4701,()=>HarvestArt.Chip(axe));
                var velocity=tangent*((i-4)*.68f)+normal*(.68f+i%3*.45f)+Vector3.up*(.8f+i%4*.53f);
                chip.position=contact+velocity*age+Vector3.down*(4.905f*age*age);
                chip.rotation=Quaternion.Euler(63*i+age*610,45*i+age*324,39*i);
                chip.localScale=Vector3.one*((.73f+.2f*(i%3))*Mathf.Clamp01((.31f-age)*14));
            }
        }
    }

}
