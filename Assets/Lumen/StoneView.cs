using UnityEngine;
using System.Collections.Generic;
using Lumen.Simulation;

namespace Lumen
{
    // One world unit per grid cell. Buildings and people use the same coordinates.
    internal sealed class StoneView
    {
        readonly Transform root;
        readonly Dictionary<string,Material> palette=new Dictionary<string,Material>();
        readonly List<Transform> figures=new List<Transform>();
        readonly List<Transform> cargo=new List<Transform>();
        readonly List<Transform> pads=new List<Transform>();
        readonly List<int> plots=new List<int>();
        readonly string[] colors={"A7532E","89919B","DF4958","FACE62"};
        readonly Material template=Resources.Load<Material>("StoneAgeLit");
        readonly Shader shader=Shader.Find("Universal Render Pipeline/Lit");
        public static Vector3 Point(int id)=>new Vector3(id%13-6,0,id/13-5);
        public Vector3 Position(int i)=>figures[i].position;

        Material Paint(string code)
        {
            if(palette.TryGetValue(code,out var m)) return m;
            ColorUtility.TryParseHtmlString("#"+code,out var c);
            m=template!=null?new Material(template){name=code}:new Material(shader){name=code};
            m.SetColor("_BaseColor",c);
            m.SetFloat("_Smoothness",.08f);
            palette.Add(code,m);
            return m;
        }
        Transform Shape(Transform parent,PrimitiveType type,Vector3 pos,Vector3 size,string color)
        {
            var o=GameObject.CreatePrimitive(type);
            Object.Destroy(o.GetComponent<Collider>());
            o.transform.SetParent(parent,false);
            o.transform.localPosition=pos;
            o.transform.localScale=size;
            Tint(o.GetComponent<Renderer>(),color);
            return o.transform;
        }
        readonly MaterialPropertyBlock block=new MaterialPropertyBlock();
        void Tint(Renderer renderer,string code)
        {
            var material=Paint(code);
            renderer.sharedMaterial=material;
            block.SetColor("_BaseColor",material.GetColor("_BaseColor"));
            renderer.SetPropertyBlock(block);
        }
        Transform Ball(Transform p,float x,float y,float z,float w,float h,string color)=>
            Shape(p,PrimitiveType.Sphere,new Vector3(x,y,z),new Vector3(w,h,w),color);
        Transform Box(Transform p,float x,float y,float z,float w,float h,float d,string color)=>
            Shape(p,PrimitiveType.Cube,new Vector3(x,y,z),new Vector3(w,h,d),color);
        Transform Anchor(Vector3 pos,string name)
        {
            var t=new GameObject(name).transform;
            t.SetParent(root,false); t.localPosition=pos; return t;
        }
        public StoneView(Transform parent,Settlement sim)
        {
            root=parent;
            Box(root,0,-.48f,0,80,.15f,80,"489DA6");
            Box(root,0,-.29f,0,13.55f,.5f,11.55f,"BB905E");
            Box(root,0,-.08f,0,13.3f,.16f,11.3f,"96BC6B");
            Shore();
            for(int i=0;i<143;i++)
            {
                var v=Point(i);
                if(sim.At(i)!=Site.Empty) { Add(i,sim.At(i)); continue; }
                if(Settlement.Plot(i))
                {
                    plots.Add(i);
                    pads.Add(Box(root,v.x,.009f,v.z,.93f,.015f,.93f,"F5D17D"));
                }
                else if(i%13==0 || i%13==12 || i<13 || i>=130)
                {
                    Ball(root,v.x,.01f,v.z,.14f+i%4*.06f,.11f,"709C53");
                    if(i%3==0) Ball(root,v.x+.08f,.1f,v.z,.08f,.07f,"F9E297");
                }
            }
            Box(root,0,.002f,-1,12,.003f,.48f,"D5B475");
            for(int x=-4;x<=4;x+=4) Box(root,x,.003f,0,.39f,.003f,9,"D5B475");
            Highlight(sim,Site.Empty);
        }
        void Shore()
        {
            // Decorative variation has its own seed and never affects simulation order.
            var random=new System.Random(87);
            float Pick()=> (float)random.NextDouble();
            for(int edge=0;edge<4;edge++)
            {
                var side=Anchor(Vector3.zero,"Shore");
                side.localRotation=Quaternion.Euler(0,edge*90,0);
                float depth=edge%2==0?5.4f:6.4f;
                float length=11.8f-depth;
                for(int n=0;n<19;n++)
                {
                    float x=length*(n/9f-1);
                    float z=depth+Pick()*.42f;
                    Ball(side,x,-.32f,z,1.15f+Pick()*.65f,.49f,"EBC181");
                    Ball(side,x,-.16f,z-.19f,1.15f,.35f,n%2==0?"87B363":"96BC6B");
                    if(n%3==0) Ball(side,x,-.18f,z+.47f,.44f,.54f,"92958C");
                    if(n%2==0)
                    {
                        Ball(side,x,.07f,z-.18f,.54f,.41f,"508953");
                        Ball(side,x+.23f,.08f,z-.01f,.39f,.3f,"7AA54B");
                    }
                    Box(side,x,-.393f,z+1+Pick()*2,.27f+Pick()*.62f,.003f,.05f,"92D6CB");
                }
            }
            for(int n=0;n<65;n++)
            {
                float x=Pick()*11.6f-5.8f,z=Pick()*9.4f-4.7f;
                if(Mathf.Abs(z+1)<.45f || Mathf.Abs(x-4*Mathf.Round(x/4))<.4f) continue;
                Ball(root,x,0,z,.21f+Pick()*.34f,.019f,"88AF5C");
                if(n%3==0) Ball(root,x,.045f,z,.105f,.1f,"FFF0AB");
            }
        }
        public void Highlight(Settlement sim,Site kind)
        {
            for(int i=0;i<pads.Count;i++)
                pads[i].gameObject.SetActive(kind!=Site.Empty && sim.At(plots[i])==Site.Empty);
        }
        public void Add(int id,Site site)
        {
            var p=Anchor(Point(id),site.ToString());
            if(site==Site.Wood)
            {
                for(int n=-1;n<=1;n++)
                {
                    float x=n*.32f,z=Mathf.Abs(n)*.26f;
                    Box(p,x,.35f,z,.13f,.72f,.13f,"77482E");
                    Ball(p,x,.87f+n*.11f,z,.7f,1.02f,n==0?"317359":"468957");
                    Ball(p,x,1.19f+n*.11f,z,.43f,.55f,"74A84D");
                }
                return;
            }
            if(site==Site.Stone || site==Site.Rock)
            {
                for(int n=-1;n<=1;n++) Ball(p,n*.26f,.14f,n*.17f,.62f,.98f-.5f*Mathf.Abs(n),
                    site==Site.Stone?"85909D":"A5A082");
                if(site==Site.Stone) Box(p,0,.55f,-.2f,.17f,.26f,.17f,"DDE7EE").localRotation=Quaternion.Euler(12,0,26);
                return;
            }
            if(site==Site.Food)
            {
                Ball(p,0,.21f,0,1,.65f,"487D40");
                for(int n=0;n<10;n++) Ball(p,.38f*Mathf.Sin(n*1.9f),.42f,.38f*Mathf.Cos(n*1.9f),.13f,.14f,"CB354A");
                return;
            }
            Box(p,0,.25f,0,.89f,.5f,.78f,"EAC591");
            Box(p,0,.17f,-.4f,.26f,.34f,.04f,"59372D");
            for(int n=-1;n<=1;n+=2)
            {
                Box(p,n*.37f,.26f,-.41f,.08f,.52f,.09f,"895330");
                Box(p,n*.25f,.61f,0,.71f,.13f,1.06f,site==Site.Home?"E8AE50":site==Site.Store?"B85739":"427C80")
                    .localRotation=Quaternion.Euler(0,0,-n*36);
            }
            if(site==Site.Workshop)
            {
                Box(p,.32f,.68f,.21f,.19f,.6f,.2f,"67686C");
                Box(p,.32f,.98f,.21f,.24f,.08f,.25f,"424857");
                Box(p,.32f,.18f,-.5f,.32f,.06f,.19f,"65422A");
                Ball(p,.32f,.25f,-.51f,.14f,.11f,"999495");
            }
            if(site==Site.Store) for(int n=0;n<3;n++) Box(p,-.37f,.09f+n*.15f,-.54f,.33f,.14f,.21f,"B87940");
        }
        public void Sync(Settlement sim,float fraction,int selected)
        {
            for(int i=0;i<sim.People.Count;i++)
            {
                if(i==figures.Count)
                {
                    var t=Anchor(Vector3.zero,"Expander "+(i+1)); figures.Add(t);
                    Ball(t,0,.01f,0,.52f,.025f,"FFE674");
                    Ball(t,0,.17f,0,.23f,.27f,new[]{"207E89","B54539","634F9A","BD7928"}[i%4]);
                    Ball(t,0,.35f,0,.228f,.22f,i%2==0?"D49364":"A56443");
                    Ball(t,0,.41f,-.016f,.25f,.15f,"4B332B");
                    foreach(int sign in new[]{-1,1})
                    {
                        Ball(t,.044f*sign,.351f,.103f,.026f,.036f,"362726");
                        Box(t,.06f*sign,.045f,.021f,.076f,.09f,.13f,"59372D");
                    }
                    cargo.Add(Box(t,0,.21f,-.145f,.18f,.18f,.15f,"A7532E"));
                }
                var f=figures[i]; var a=sim.People[i];
                float u=(sim.Tick%Settlement.Step+fraction)/Settlement.Step;
                var dir=Point(a.Cell)-Point(a.From);
                f.position=Point(a.From)+dir*u;
                if(dir.sqrMagnitude>0) f.forward=dir;
                f.GetChild(0).gameObject.SetActive(selected==i);
                f.GetChild(1).localPosition=Vector3.up*(.17f+dir.sqrMagnitude*.024f*Mathf.Sin(u*Mathf.PI));
                bool carries=a.Cargo(0)+a.Cargo(1)+a.Cargo(2)+a.Cargo(3)>0;
                cargo[i].gameObject.SetActive(carries);
                if(carries) Tint(cargo[i].GetComponent<Renderer>(),a.Item<0?"E7BC85":colors[a.Item]);
            }
        }
        public void Dispose(){foreach(var m in palette.Values) Object.Destroy(m);}
    }
}
