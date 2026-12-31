using Lumen.Simulation;
using UnityEngine;
using static Lumen.FrontArt;

namespace Lumen
{
    public sealed partial class FrontView
    {
        Transform basket,fruit,arrow,upper,lower,drawHand,drawArm;

        public Vector3 FishingPoint(int cell)
        {
            var p=Point(cell);
            p.y=-.443f;
            return p+Vector3.forward*(5.95f*RiverMap.BankDirection(cell));
        }

        // All moving parts are children of their visible source. The animal count is
        // a visual stock indicator, never a set of independently harvestable entities.
        void ShowFood(Transform source,ResourceDeposit d,int stage,float time)
        {
            var type=RiverMap.FoodAt(d.Cell);
            if(type==FoodKind.Berries)
            {
                Change(source,4800+stage,()=>FoodArt.Thicket(stage));
                return;
            }
            bool fish=type==FoodKind.Fish;
            if(fish) Change(source,4810+stage,()=>FoodArt.FishRack(stage));
            else Change(source,4814,FoodArt.Tracks);
            if(source.childCount==0)
            {
                var mesh=fish?Cached(4820,FoodArt.Trout):Cached(4821,FoodArt.Deer);
                for(int i=0;i<3;i++) Shape(fish?"Trout":"Deer",mesh,Vector3.zero,source);
            }
            float t=time*run.Zone.Rules.TickDuration+d.Cell;
            for(int i=0;i<3;i++)
            {
                var animal=source.GetChild(i);
                bool present=i<3-stage;
                animal.gameObject.SetActive(present);
                if(!present) continue;
                float phase=t*1.7f+i*2.7f;
                if(fish)
                {
                    animal.position=FishingPoint(d.Cell)+P(.71f*Mathf.Sin(phase),.041f+.038f*Mathf.Cos(phase*3),
                        (.12f+.55f*i)*RiverMap.BankDirection(d.Cell)+.16f*Mathf.Cos(phase));
                    animal.localRotation=Quaternion.Euler(0,90-81*Mathf.Clamp(4*Mathf.Cos(phase),-1,1),9*Mathf.Sin(phase*3));
                }
                else
                {
                    animal.localPosition=P(i==0?0:i==1?-.7f:.72f,0,i==0?-.54f:.63f);
                    animal.localScale=Vector3.one*(1-i*.136f);
                    animal.localRotation=Quaternion.Euler(0,(i==1?204:19)+7*Mathf.Sin(phase),2*Mathf.Sin(phase));
                }
            }
        }

        void HideFood()
        {
            if(basket!=null) basket.gameObject.SetActive(false);
            if(fruit!=null) fruit.gameObject.SetActive(false);
            if(arrow!=null)
            {
                arrow.gameObject.SetActive(false);
                upper.gameObject.SetActive(false);
                lower.gameObject.SetActive(false);
                drawHand.gameObject.SetActive(false);
                drawArm.gameObject.SetActive(false);
            }
        }

        void PositionArm(ref Transform arm,Vector3 grip,int side)
        {
            if(arm==null) arm=Shape("Working arm",Cached(4830,()=>HarvestArt.Arm(LeaderStudio.Skin[run.SkinTone],
                LeaderStudio.Cloth[run.Sleeve])),Vector3.zero,held.parent);
            arm.gameObject.SetActive(true);
            arm.localPosition=grip;
            var direction=P(side*.45f,-.42f,.20f)-grip;
            arm.localRotation=Quaternion.LookRotation(direction);
            arm.localScale=P(1,1,direction.magnitude);
        }

        void GatherFood(float fraction)
        {
            var type=RiverMap.FoodAt(run.Gathering);
            float t=HarvestFraction(run,fraction);
            float Reach(float from,float to)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(from,to,t));
            switch(type)
            {
                case FoodKind.Berries:
                    if(basket==null)
                    {
                        basket=Shape("Picking basket",Make(FoodArt.Basket(false)),Vector3.zero,held.parent);
                        fruit=Shape("Picked berries",Make(FoodArt.Fruit()),Vector3.zero,held.parent);
                    }
                    basket.gameObject.SetActive(true);
                    basket.localPosition=P(-.19f,-.297f,.59f);
                    float reach=Reach(0,.41f),back=Reach(.48f,.94f);
                    held.localPosition=Vector3.Lerp(Vector3.Lerp(P(.29f,-.26f,.49f),P(.044f,.03f,.76f),reach),
                        P(-.078f,-.083f,.49f),back);
                    held.localRotation=Quaternion.Euler(14+32*back,-18,18-31*back);
                    fruit.gameObject.SetActive(t>=.4f);
                    fruit.localPosition=held.localPosition+held.localRotation*P(-.036f,-.03f,.127f)-
                        Vector3.up*(.1f*Reach(.89f,.99f));
                    PositionArm(ref forearm,held.localPosition+P(.018f,-.014f,-.022f),1);
                    break;
                case FoodKind.Fish:
                    float thrust=Reach(.35f,.62f)-Reach(.68f,1);
                    held.localPosition=P(.34f-.045f*thrust,-.196f+.013f*thrust,.41f+.329f*thrust);
                    var tip=P(-.076f,.246f,1.35f);
                    if(sources[run.Gathering].childCount>0)
                    {
                        var local=held.parent.InverseTransformPoint(sources[run.Gathering].GetChild(0).position);
                        if(local.z>.2f) tip=Vector3.Lerp(tip,P(Mathf.Clamp(local.x/local.z,-.26f,.26f),
                            Mathf.Clamp(local.y/local.z,-.22f,.22f),1)*1.78f,thrust);
                    }
                    held.localRotation=Quaternion.FromToRotation(Vector3.up,tip-held.localPosition);
                    PositionArm(ref forearm,held.localPosition+P(.042f,-.01f,-.01f),1);
                    break;
                case FoodKind.Meat:
                    Shoot(Reach(.06f,.57f),Reach(.61f,.72f),Reach(.61f,.92f));
                    break;
            }
        }

        void Shoot(float draw,float release,float flight)
        {
            if(arrow==null)
            {
                arrow=Shape("Hunting arrow",Make(FoodArt.Arrow(false)),Vector3.zero,held.parent);
                var cord=Make(FoodArt.Arrow(true));
                upper=Shape("Upper string",cord,Vector3.zero,held.parent);
                lower=Shape("Lower string",cord,Vector3.zero,held.parent);
                drawHand=Shape("Drawing hand",Make(FoodArt.Picking(LeaderStudio.Skin[run.SkinTone])),Vector3.zero,held.parent);
            }
            void Span(Transform part,Vector3 a,Vector3 b)
            {
                part.gameObject.SetActive(true);
                part.localPosition=a;
                part.localRotation=Quaternion.LookRotation(b-a);
                part.localScale=P(1,1,(b-a).magnitude);
            }
            var grip=P(-.258f+.135f*draw,-.243f+.107f*draw,.68f+.078f*draw);
            held.localPosition=grip;
            held.localRotation=Quaternion.Euler(0,0,-12);
            PositionArm(ref forearm,grip+P(-.036f,-.012f,-.01f),-1);
            var rest=grip+P(.053f,.078f,0);
            var nock=Vector3.Lerp(rest+P(.03f,-.023f,-.224f),P(.084f,-.146f,.347f),draw);
            var stringPoint=Vector3.Lerp(nock,grip+P(0,.067f,-.194f),release);
            Span(upper,stringPoint,grip+held.localRotation*P(0,.61f,-.194f));
            Span(lower,stringPoint,grip+held.localRotation*P(0,-.61f,-.194f));
            drawHand.gameObject.SetActive(true);
            drawHand.localPosition=nock+P(.051f,.029f,-.082f)+P(.21f,-.131f,0)*release;
            drawHand.localRotation=Quaternion.Euler(1,-12,71);
            PositionArm(ref drawArm,drawHand.localPosition,1);
            var mark=held.parent.InverseTransformPoint(Point(run.Gathering)+Vector3.up*.83f);
            var direction=(rest-nock).normalized;
            if(mark.z<1 || Mathf.Abs(mark.x/mark.z)>.5f) mark=rest+Vector3.forward*2;
            var start=Vector3.Lerp(nock,mark,flight);
            Span(arrow,start,start+Vector3.Slerp(direction,(mark-nock).normalized,release)*.772f);
            arrow.gameObject.SetActive(flight<.95f);
        }
    }
}
