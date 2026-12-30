using System;
using System.Collections.Generic;
using Lumen.Simulation;
using UnityEngine;
using Object=UnityEngine.Object;
using Model=Lumen.Space.OrbitMesh;

namespace Lumen
{
    // One static landscape, separate meshes for the moving figure, carried wood and stacks.
    internal sealed class ValleyView : IDisposable
    {
        const int Bark=0x754533, Dark=0x50342e, Cut=0xffc079, Gold=0xeaa545, Pine=0x28635b;
        const int Linen=0xffe6bc, Clay=0xcc5734, Shadow=0x857645;
        readonly List<Mesh> meshes=new List<Mesh>();
        readonly Material mat;
        readonly System.Random random=new System.Random(812);
        readonly Transform root,person,torso,bundle,hands;
        readonly Transform[] legs=new Transform[2],arms=new Transform[2],source=new Transform[6],store=new Transform[6];
        readonly Transform[] birds=new Transform[4];
        float stride;

        float R(float low,float high) => low+(high-low)*(float)random.NextDouble();
        static Vector3 P(float x,float y,float z) => new Vector3(x,y,z);

        Transform Create(string name,Model shape,Vector3 position,Transform parent=null)
        {
            var obj=new GameObject(name);
            obj.transform.SetParent(parent==null?root:parent,false);
            obj.transform.localPosition=position;
            var mesh=shape.Finish(name);
            meshes.Add(mesh);
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;
            obj.AddComponent<MeshRenderer>().sharedMaterial=mat;
            return obj.transform;
        }

        internal static void Beam(Model m,Vector3 a,Vector3 b,float radius,int color,bool cut=false)
        {
            Vector3 axis=(b-a).normalized;
            Vector3 u=Vector3.Cross(axis,Math.Abs(axis.y)>.95f?Vector3.right:Vector3.up).normalized*radius;
            Vector3 v=Vector3.Cross(axis,u);
            Vector3 last=u;
            for(int i=1;i<=9;i++)
            {
                float t=i*(2*Mathf.PI/9);
                Vector3 p=u*Mathf.Cos(t)+v*Mathf.Sin(t);
                m.Face(a+last,a+p,b+p,b+last,color);
                m.Face(b,b+last,b+p,b,cut?Cut:color);
                m.Face(a,a+p,a+last,a,cut?Cut:color);
                last=p;
            }
        }

        internal static void Oval(Model m,float x,float y,float z,float w,float d,int color,int sides=14)
        {
            var c=P(x,y,z);
            var last=c+P(0,0,d);
            for(int i=1;i<=sides;i++)
            {
                float a=i*2*Mathf.PI/sides;
                var p=c+P(w*Mathf.Sin(a),0,d*Mathf.Cos(a));
                m.Face(c,last,p,c,color);
                last=p;
            }
        }

        internal static void Bush(Model m,float x,float y,float z,float r,int col)
        {
            m.Drum(x,y,z,r*.38f,r,r*.49f,col,7);
            m.Drum(x,y+r*.49f,z,r,r*.59f,r*.72f,col,7);
        }

        void Tree(Model m,float x,float z,float h,bool fir)
        {
            Oval(m,x+.8f,.016f,z+.45f,h*.34f,h*.26f,0x69904b);
            m.Drum(x,-.3f,z,h*.058f,h*.021f,h*.98f,Bark,8);
            if(fir)
            {
                for(int i=0;i<3;i++)
                    m.Drum(x,h*(.26f+i*.205f),z,h*(.29f-i*.055f),0,h*.48f,
                        i==0?0x275953:i==1?0x337363:0x529264,9);
            }
            else
            {
                int[] leaves={0x4c883f,0x82aa40,0xb6c34c,0x739e40,0x99b943};
                for(int i=0;i<5;i++)
                {
                    float ex=x+Mathf.Sin(i*2.1f)*h*.19f,ez=z+Mathf.Cos(i*2.1f)*h*.18f;
                    float ey=h*(.52f+.075f*i);
                    Beam(m,P(x,h*.34f,z),P(ex,ey+.22f,ez),h*.026f,Bark);
                    Bush(m,ex,ey,ez,h*R(.19f,.32f),leaves[i]);
                }
            }
        }

        void Landscape(Model m)
        {
            m.Globe(0,0,0,170,new[]{0xffffff,0xffffff,0xffffff,0xffffff,0xffffff,0xffffff},40);
            for(int i=0;i<45;i++)
            {
                float a=i*2.4f,r=R(35,65),x=Mathf.Cos(a)*r,z=Mathf.Sin(a)*r;
                float h=R(9,24),w=R(10,22);
                m.Drum(x,-4,z,w,w*.23f,h,i%2==0?0x497888:0x446177,7);
                if(h>18) m.Drum(x,h-4,z,w*.23f,0,h*.24f,0xfff0da,7);
                else m.Drum(x,h-4,z,w*.23f,0,h*.24f,0x648a85,7);
                if(i%3==0)
                {
                    float y=R(13,25);
                    for(int j=0;j<4;j++) Bush(m,x+j*2,y+R(-.4f,.3f),z,R(1,2.4f),0xfff7df);
                }
            }
            m.Box(0,-.8f,-9,64,1.58f,40,0x99b94f);
            m.Box(0,-.7f,30,78,1.45f,18,0x75a658);
            m.Box(0,-.49f,16,85,.64f,12,0x3da9a9);
            for(int i=0;i<220;i++)
                m.Box(R(-27,27),-.157f,R(11.1f,20.7f),R(.25f,2),.01f,R(.035f,.14f),
                    i%4==0?0xffefbc:0x81daca);
            for(int i=0;i<175;i++)
            {
                float x=R(-30,30),z=i<85?R(22,33):R(-24,10);
                if(Math.Abs(x)<10 && z> -8 && z<11) continue;
                Tree(m,x,z,R(3,10),i%4!=0);
            }
            Tree(m,-6.8f,7.8f,7,false);
            Tree(m,8.35f,8.7f,7.1f,true);
            Tree(m,-8.6f,-.5f,6.6f,true);
            for(int i=0;i<100;i++)
            {
                float x=R(-16,16),z=i%2==0?R(10.6f,11.3f):R(20.8f,21.5f);
                Bush(m,x,-.32f,z,R(.22f,.77f),i%3==0?0x88857a:0xa5a393);
            }
            // Worn paths between both sites and the river.
            Oval(m,0,0,4.2f,6.35f,2.05f,0xd4ad68,24);
            Oval(m,-.48f,.002f,-3,1.78f,9.3f,0xd4ad68,24);
            Oval(m,.05f,.004f,6.9f,1.13f,4.2f,0xd4ad68);
            for(int i=0;i<650;i++)
            {
                float x=R(-6,6),z=R(-7,10);
                if(Math.Abs(x+.45f)>1.55f && (z<2.6f || z>5.8f)) continue;
                float b=R(.02f,.135f);
                Oval(m,x,.009f,z,b,b*.65f,i%3==0?0xba8d54:0xecc17a,6);
            }
            for(int i=0;i<3000;i++)
            {
                float x=R(-12,12),z=R(-9,11);
                if(x>1.8f && x<5.6f && z>4.35f && z<8.5f) continue;
                if(Math.Abs(x+.45f)<R(1.05f,1.96f) || (Math.Abs(x)<5.9f && Math.Abs(z-4.2f)<R(1.3f,2))) continue;
                float h=R(.06f,.36f);
                int green=i%3==0?0x82a43f:i%3==1?0xbdd450:0x789836;
                for(int j=-1;j<2;j++)
                {
                    var p=P(x+j*.065f,-.02f,z);
                    var end=p+P(j*.11f,h,R(-.09f,.09f));
                    m.Face(p-P(.031f,0,0),p+P(.031f,0,0),end,end,green);
                }
                if(i%9==0) m.Drum(x,h*.79f,z,.025f,.075f,.067f,i%2==0?0xfff1cc:0xffae24,5);
            }
            for(int i=0;i<68;i++)
            {
                float x=R(-11,11),z=R(-8,10);
                if(Math.Abs(x)<8.7f && z> -6.8f) continue;
                Bush(m,x,-.26f,z,R(.44f,1.2f),i%3==0?0x85968b:0x518846);
            }
        }

        void Depot(Model m)
        {
            Oval(m,4.15f,.018f,6.25f,2.75f,2.15f,Shadow);
            // Sloped, layered reed roof with lashed ridge and carved timber braces.
            for(int i=0;i<13;i++)
                m.Box(2.15f+i*.26f,.11f,6.5f,.254f,.24f,3.8f,i%2==0?Bark:0x965c39);
            for(int i=0;i<10;i++)
                Beam(m,P(2.05f,.35f+i*.18f,7.94f),P(5.35f,.35f+i*.18f,7.94f),.105f,Dark,true);
            foreach(int sign in new[]{-1,1})
            {
                float x=3.7f+1.49f*sign;
                for(int i=0;i<10;i++)
                    Beam(m,P(x,.34f+i*.18f,4.93f),P(x,.34f+i*.18f,8),.111f,i%2==0?Bark:0x935835,true);
                foreach(float z in new[]{4.8f,7.9f})
                {
                    m.Drum(x,0,z,.15f,.13f,2.55f,Dark);
                    for(int i=0;i<4;i++) m.Drum(x,1.66f+i*.06f,z,.15f,.15f,.045f,Gold);
                    Beam(m,P(x,1.45f,z),P(3.7f+sign*.71f,2.18f,z),.087f,Bark);
                }
                for(int j=0;j<5;j++)
                {
                    float t=(j+.45f)*.2f;
                    m.Box(3.7f+sign*t*1.94f,3.44f-t*1.54f,6.37f,.7f,.24f,4.18f,
                        j%2==0?0xe8a543:0xe2a046,0,-sign*39);
                    for(int n=0;n<30;n++)
                        m.Box(3.7f+sign*t*1.94f,3.55f-t*1.54f,4.34f+n*.14f,R(.6f,.87f),.125f,.115f,
                            n%3==0?0xffce65:0xefaf48,0,-sign*39);
                }
                Beam(m,P(3.7f,3.47f,4.19f),P(3.7f+sign*2.1f,1.75f,4.19f),.105f,Bark);
            }
            Beam(m,P(3.7f,3.5f,4.02f),P(3.7f,3.5f,8.72f),.155f,Dark,true);
            m.Box(3.7f,2.07f,4.78f,3.48f,.25f,.2f,Bark);
            m.Box(3.7f,1.98f,4.45f,.79f,.75f,.07f,Pine);
            for(int i=0;i<3;i++) m.Box(3.7f+(i-1)*.177f,1.99f,4.394f,.102f,.45f,.046f,Linen,0,-23);
            m.Drum(4.78f,.24f,5.3f,.35f,.42f,.6f,Clay);
            m.Drum(4.78f,.85f,5.3f,.42f,.21f,.19f,Clay);
            m.Drum(4.78f,1.04f,5.3f,.22f,.22f,.09f,Gold);
            m.Drum(4.78f,1.13f,5.3f,.17f,.17f,.01f,Dark);
            Oval(m,-3.47f,.024f,5.6f,1.93f,1.29f,Shadow);
            for(int i=0;i<4;i++) m.Box(-4.64f+i*.64f,.115f,5.3f,.2f,.23f,1.68f,Bark);
            for(int sign=-1;sign<=1;sign+=2)
            {
                m.Drum(-3.7f+1.24f*sign,0,4.72f,.09f,.081f,1.16f,Dark);
                m.Drum(-3.7f+1.24f*sign,1,4.72f,.094f,.095f,.12f,Gold);
            }
            m.Drum(-3.7f,0,6,.062f,.052f,2.04f,Bark);
            m.Box(-3.7f,1.7f,5.92f,.59f,.61f,.07f,Clay);
            m.Box(-3.7f,1.7f,5.87f,.11f,.42f,.03f,Linen,0,-35);
            m.Box(-3.7f,1.7f,5.85f,.11f,.42f,.03f,Linen,0,35);
        }

        internal static Model Log(float length,float r)
        {
            var m=new Model();
            Beam(m,P(0,0,-length*.5f),P(0,0,length*.5f),r,Bark,true);
            Beam(m,P(0,0,-length*.5f-.003f),P(0,0,length*.5f+.003f),r*.63f,0xd99050);
            Beam(m,P(0,0,-length*.5f-.007f),P(0,0,length*.5f+.007f),r*.4f,0xffcf81);
            return m;
        }

        public ValleyView(Transform owner,Camera camera)
        {
            root=new GameObject("River valley").transform;
            root.SetParent(owner,false);
            mat=new Material(Resources.Load<Shader>("RiverPC1"));
            var land=new Model();
            Landscape(land);
            Depot(land);
            Create("Flusstal",land,Vector3.zero);
            for(int i=0;i<6;i++)
            {
                int row=i<3?0:i<5?1:2;
                float dx=i<3?i-1:i<5?i-3.5f:0;
                source[i]=Create("Timber",Log(R(1.42f,1.58f),.346f),P(-3.7f+dx*.7f,.57f+row*.61f,5.3f));
                store[i]=Create("Stock",Log(1.44f,.24f),P(3.35f+dx*.49f,.46f+row*.43f,5.6f));
            }

            var body=new Model();
            body.Drum(0,0,0,.32f,.242f,.55f,0x237974);
            body.Drum(0,.15f,0,.304f,.296f,.073f,Bark);
            body.Drum(0,.46f,0,.291f,.15f,.18f,Clay);
            body.Drum(0,.61f,0,.11f,.1f,.12f,0xc98054);
            body.Globe(0,.851f,0,.219f,new[]{0xca8053,0xe29b69,0xe29b69,0xe29b69,Dark,Dark},10);
            body.Drum(0,.928f,0,.241f,.227f,.07f,Gold);
            body.Drum(0,.99f,0,.23f,.14f,.127f,Dark);
            body.Drum(0,1.11f,-.038f,.085f,.105f,.088f,Dark);
            body.Box(0,.825f,.207f,.049f,.052f,.055f,0xc88159);
            body.Box(0,.755f,.186f,.058f,.014f,.02f,Bark);
            foreach(int sign in new[]{-1,1}) body.Box(.081f*sign,.87f,.2f,.029f,.052f,.025f,Dark);
            person=new GameObject("Expander").transform;
            person.SetParent(root,false);
            torso=Create("Carrier",body,P(0,.64f,0),person);
            var shade=new Model();
            Oval(shade,0,.035f,0,.43f,.34f,Shadow);
            Create("Shade",shade,Vector3.zero,person);
            for(int i=0;i<2;i++)
            {
                int sign=i*2-1;
                var leg=new Model();
                leg.Drum(0,-.55f,0,.083f,.11f,.56f,0x6d4332);
                leg.Box(0,-.59f,.046f,.162f,.126f,.255f,Dark);
                legs[i]=Create("Leg",leg,P(.126f*sign,.65f,0),person);
                var arm=new Model();
                arm.Drum(0,-.5f,0,.064f,.084f,.51f,0xcd875d);
                arm.Drum(0,-.232f,0,.091f,.091f,.236f,0x237974);
                arms[i]=Create("Arm",arm,P(.27f*sign,.477f,0),torso);
            }
            bundle=Create("Carrier load",Log(.95f,.149f),P(0,.3f,.38f),torso);
            bundle.localRotation=Quaternion.Euler(0,90,0);
            var held=Log(.84f,.102f);
            for(int i=-1;i<=1;i+=2)
            {
                var grip=P(.033f,-.084f,i*.25f);
                Beam(held,grip+P(.28f,-.26f,-.09f),grip,.06f,0x29716a);
                Beam(held,grip+P(.068f,-.064f,-.022f),grip,.061f,0xdd9664);
                for(int j=0;j<4;j++)
                    Beam(held,grip+P(.02f,0,j*.023f-.04f),grip+P(-.12f,.09f,j*.023f-.04f),.015f,0xe39c69);
            }
            hands=Create("Carried timber",held,P(.08f,-.241f,.54f),camera.transform);
            hands.localRotation=Quaternion.Euler(0,70,-8);
            for(int i=0;i<4;i++)
            {
                var bird=new Model();
                for(int side=-1;side<=1;side+=2)
                    bird.Face(P(0,0,-.1f),P(.55f*side,.17f,0),P(.22f*side,.14f,.19f),P(0,0,.14f),Dark);
                birds[i]=Create("Swift",bird,Vector3.zero);
            }
        }

        public void Sync(ValleyDelivery s,float workerX,float time,float dt)
        {
            for(int i=0;i<6;i++)
            {
                source[i].gameObject.SetActive(i<s.Remaining);
                store[i].gameObject.SetActive(i<s.Stock);
            }
            bool moving=!s.WorkerHalted && (s.WorkerJob==CivilianJob.Out || s.WorkerJob==CivilianJob.Deliver);
            if(moving) stride+=dt*9;
            float swing=moving?Mathf.Sin(stride)*27:0;
            person.position=P(workerX,0,3.6f);
            float face=moving?(s.WorkerLoad>0?90:270):s.WorkerJob==CivilianJob.Gather?0:180;
            person.rotation=Quaternion.RotateTowards(person.rotation,Quaternion.Euler(0,face,0),dt*580);
            torso.localRotation=Quaternion.Euler(s.WorkerJob==CivilianJob.Gather?32+Mathf.Sin(time*8)*14:0,0,0);
            torso.localPosition=P(0,.64f+Math.Abs(swing)*.0014f,0);
            for(int i=0;i<2;i++)
            {
                float angle=i==0?swing:-swing;
                legs[i].localRotation=Quaternion.Euler(angle,0,0);
                arms[i].localRotation=Quaternion.Euler(s.WorkerLoad>0?-68:-angle,0,0);
            }
            bundle.gameObject.SetActive(s.WorkerLoad>0);
            hands.gameObject.SetActive(s.Load>0);
            for(int i=0;i<birds.Length;i++)
                birds[i].position=P(Mathf.Sin(time*.13f+i*.13f)*23,7+i*.62f+Mathf.Sin(time+i)*.3f,25+i*1.7f);
        }

        public void Dispose()
        {
            if(hands!=null) Object.Destroy(hands.gameObject);
            if(root!=null) Object.Destroy(root.gameObject);
            foreach(var m in meshes) Object.Destroy(m);
            Object.Destroy(mat);
        }
    }
}
