using Lumen.Simulation;
using UnityEngine;
using static Lumen.FrontArt;

namespace Lumen
{
    public sealed partial class FrontView
    {
        void CreateAnimals(Transform source,bool fish)
        {
            var mesh=fish?Cached(4820,FoodArt.Trout):Cached(4821,FoodArt.Deer);
            for(int i=0;i<3;i++)
            {
                var body=Shape(fish?"Trout":"Deer",mesh,Vector3.zero,source);
                if(fish)
                {
                    Shape("Tail",Cached(4822,FoodArt.Tail),P(-.257f,0,0),body);
                    continue;
                }
                body.localScale=Vector3.one*(1-i*.136f);
                var neck=new GameObject("Neck").transform;
                neck.SetParent(body,false);
                neck.localPosition=P(.32f,.8f,0);
                Shape("Head",Cached(4823,FoodArt.DeerHead),-neck.localPosition,neck);
                for(int n=0;n<4;n++)
                {
                    bool front=n>=2;
                    Shape("Leg",Cached(front?4824:4825,()=>FoodArt.DeerLeg(front)),
                        P(front?.35f:-.38f,.799f,n%2==0?-.135f:.135f),body);
                }
            }
        }

        // All poses depend on simulation time and the visible observer. The mesh
        // never moves the actual deposit or decides whether a job succeeds.
        void Swim(Transform body,int cell,int index,float seconds)
        {
            int side=run.Zone.BankDirection(cell);
            float a=seconds*1.35f-index*.23f;
            float x=Mathf.Sin(a),z=Mathf.Cos(a);
            float beat=seconds*12.3f+index*1.7f;
            body.position=FishingPoint(cell)+P(.78f*x,.052f+.028f*Mathf.Sin(beat*.41f),
                side*(.15f+.51f*index+.19f*z));
            float yaw=Mathf.Atan2(side*.19f*x,.78f*z)*Mathf.Rad2Deg;
            body.localRotation=Quaternion.Euler(0,yaw+5*Mathf.Sin(beat),4*Mathf.Sin(beat*.56f));
            body.GetChild(0).localRotation=Quaternion.Euler(0,27*Mathf.Sin(beat-.63f),0);
        }

        void Graze(Transform body,int index,float seconds,Vector3 away)
        {
            float phase=seconds*.94f+index*2.47f;
            float range=away.magnitude;
            float alert=Mathf.SmoothStep(0,1,Mathf.InverseLerp(6.6f,4.1f,range));
            float step=Mathf.SmoothStep(0,1,Mathf.InverseLerp(4.1f,1.5f,range));
            float eating=(1-alert)*Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.73f,.02f,Mathf.Sin(phase)));
            var centre=P(index==0?0:index==1?-.7f:.72f,0,index==0?-.54f:.63f);
            var retreat=away.normalized*(.31f*step);
            body.localPosition=centre+retreat;
            body.localRotation=Quaternion.Euler(0,(index==1?204:19)+5*Mathf.Sin(phase)+13*step,0);
            body.GetChild(0).localRotation=Quaternion.Euler(0,Mathf.Sin(phase*1.4f)*(9+alert*13),
                -eating*(101+4*Mathf.Sin(phase*5))+2*Mathf.Sin(phase*2));
            float stride=Mathf.Sin(step*2*Mathf.PI);
            for(int n=0;n<4;n++)
            {
                float side=n==0 || n==3?1:-1;
                var leg=body.GetChild(n+1);
                leg.localRotation=Quaternion.Euler(0,0,side*(4+16*stride));
                leg.localScale=P(1,1-.085f*Mathf.Max(0,side*stride),1);
            }
        }
    }
}
