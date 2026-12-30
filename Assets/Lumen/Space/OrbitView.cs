using System;
using System.Collections.Generic;
using UnityEngine;
using Object=UnityEngine.Object;

namespace Lumen.Space
{
    internal sealed class OrbitView : IDisposable
    {
        const int Snow=0xE2EAF1, Ink=0x192844, Steel=0x465577, Gold=0xFFB343;
        const int Mint=unchecked((int)0xFF4AE1CD), Beam=unchecked((int)0xFFFFB252);
        readonly Transform root, astronaut, ship, cockpit, factory;
        readonly Transform[] mines=new Transform[2], habitats=new Transform[2], couriers=new Transform[2], routes=new Transform[2];
        readonly List<Mesh> meshes=new List<Mesh>();
        readonly Material mat;
        readonly OrbitSimulation sim;
        readonly Vector3[] sites=new Vector3[3];
        public Vector3 Location(int i) => sites[i];
        public Vector3 Position { get; private set; }

        Transform Create(string name,OrbitMesh model,Vector3 position)
        {
            var obj=new GameObject(name);
            obj.transform.SetParent(root,false);
            obj.transform.localPosition=position;
            var mesh=model.Finish(name);
            meshes.Add(mesh);
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;
            obj.AddComponent<MeshRenderer>().sharedMaterial=mat;
            return obj.transform;
        }

        public OrbitView(Transform parent,OrbitSimulation sim)
        {
            this.sim=sim;
            var shader=Resources.Load<Shader>("OrbitM7");
            if(shader==null || !shader.isSupported) throw new InvalidOperationException("Missing Orbit shader.");
            root=new GameObject("M7 Orbit").transform;
            root.SetParent(parent,false);
            mat=new Material(shader);
            var sky=new OrbitMesh();
            var rng=new System.Random(704);
            for(int i=0;i<1900;i++)
            {
                var dir=new Vector3((float)rng.NextDouble()-.5f,(float)rng.NextDouble()-.5f,(float)rng.NextDouble()-.5f);
                sky.Star(dir.normalized*300f,i%19==0?.62f:.13f+(float)rng.NextDouble()*.24f,
                    i%12==0?0xC6CDEA:i%23==0?0xF5C47E:0x556690);
            }
            Create("Starfield",sky,Vector3.zero);
            var giant=new OrbitMesh();
            giant.Globe(0,0,0,31,new[]{0x433361,0x684379,0xAC6787,0xF8A584,0xE5827B,0xC3567A,
                0xD97D85,0xFFB580,0xFFCB95,0xCA6D85,0x9E597E,0x693E74},48);
            giant.Ring(0,0,0,54,6,0xB17386,80);
            giant.Ring(0,0,0,47,1,0xF4B2A1,80);
            giant.Ring(0,0,0,56,.5f,0xEEB199,80);
            var moon=Create("Ringed giant",giant,new Vector3(-55,35,145));
            moon.rotation=Quaternion.Euler(12,0,21);
            for(int i=0;i<3;i++)
            {
                var s=sim.Rules.sites[i];
                sites[i]=new Vector3(s.x*.01f,0,s.z*.01f);
                Create(s.name,Landscape(i),sites[i]);
            }
            for(int i=0;i<2;i++)
            {
                mines[i]=Create("Extractor",Extractor(),sites[i]+new Vector3(3.5f,0,1.8f));
                habitats[i]=Create("Habitat",Habitat(),sites[i]+new Vector3(-3.5f,0,1.8f));
                couriers[i]=Create("Courier",Craft(i==0?Gold:Mint),sites[i]);
                couriers[i].localScale=Vector3.one*.58f;
                var route=new OrbitMesh();
                for(int n=1;n<22;n++)
                {
                    Vector3 p=Route(i,n/22f);
                    route.Star(p+Vector3.up*.03f,.09f,Mint);
                }
                routes[i]=Create("Trade lane",route,Vector3.zero);
            }
            factory=Create("Module foundry",Extractor(),sites[2]+new Vector3(-3.5f,0,1.8f));
            var suit=new OrbitMesh();
            suit.Drum(0,.39f,0,.32f,.38f,.64f,Snow);
            suit.Globe(0,1.3f,0,.43f,new[]{Steel,Snow,Snow,Snow,Snow,Snow});
            suit.Box(0,1.3f,.33f,.62f,.34f,.23f,Ink);
            suit.Box(-.13f,1.38f,.45f,.23f,.04f,.02f,Mint);
            suit.Box(0,.84f,-.35f,.48f,.64f,.26f,Gold);
            for(int sign=-1;sign<=1;sign+=2)
            {
                suit.Box(sign*.18f,.24f,0,.27f,.47f,.36f,Steel);
                suit.Box(sign*.41f,.75f,0,.22f,.48f,.25f,Snow,0,sign*12);
            }
            astronaut=Create("Expander",suit,sites[0]);
            ship=Create("Survey ship",Craft(Beam),sites[0]);
            var dash=new OrbitMesh();
            dash.Box(0,-.52f,.89f,2.4f,.35f,.2f,Ink);
            dash.Box(0,-.355f,.9f,.76f,.055f,.14f,Steel);
            for(int sign=-1;sign<=1;sign+=2)
            {
                dash.Box(.83f*sign,.02f,.88f,.075f,1.67f,.13f,Steel,0,sign*19);
                dash.Box(.8f*sign,.02f,.87f,.012f,1.67f,.14f,Mint,0,sign*19);
                dash.Box(.61f*sign,-.36f,.81f,.5f,.14f,.09f,Steel,0,sign*10);
                for(int j=0;j<7;j++)
                    dash.Box((.41f+j*.059f)*sign,-.33f+j*.011f,.76f,.037f,.021f,.02f,j<5?Mint:Beam);
            }
            cockpit=Create("Cockpit",dash,Vector3.zero);
            cockpit.gameObject.SetActive(false);
            Sync(false,0,0);
        }

        public void Cockpit(Transform camera,bool visible)
        {
            cockpit.gameObject.SetActive(visible);
            if(visible) cockpit.SetPositionAndRotation(camera.position,camera.rotation);
        }

        static OrbitMesh Landscape(int index)
        {
            var m=new OrbitMesh();
            if(index<2)
            {
                bool frost=index==1;
                int ground=frost?0x75B8CC:0xD9895B,edge=frost?0x406692:0x8B4247;
                m.Drum(0,-11,0,1,6,3,Ink,32);
                m.Drum(0,-8,0,6,9,4,edge,32);
                m.Drum(0,-4,0,9,10,3.4f,ground,32);
                m.Drum(0,-.6f,0,10,9.7f,.6f,ground,32);
                m.Ring(0,.01f,0,9.3f,.06f,frost?Mint:Beam);
                for(int i=0;i<27;i++)
                {
                    float a=i*2.39996f,r=8.5f+(i%4)*.26f;
                    float h=.35f+(i*7%11)*.19f;
                    float x=Mathf.Cos(a)*r,z=Mathf.Sin(a)*r;
                    m.Drum(x,-.15f,z,.8f,.3f,h,edge,5);
                    m.Drum(x,h-.16f,z,.33f,.08f,h*.34f,frost?Snow:0xF9B567,5);
                }
                for(int i=0;i<7;i++)
                {
                    float x=3.5f+Mathf.Sin(i*2.4f)*.65f,z=1.8f+Mathf.Cos(i*2.4f)*.65f;
                    m.Drum(x,.01f,z,.31f,.23f,.35f+i*.12f,frost?Mint:Beam,5);
                    m.Drum(x,.36f+i*.12f,z,.23f,.01f,.4f,frost?Snow:Gold,5);
                }
            }
            else
            {
                m.Drum(0,-2.6f,0,5,10,2.4f,Steel,16);
                m.Drum(0,-.2f,0,10,10,.2f,0x7183A3,16);
                m.Ring(0,.02f,0,9.45f,.18f,Mint,32);
                for(int sign=-1;sign<=1;sign+=2)
                {
                    m.Box(10*sign,-.58f,0,13,.4f,.55f,Snow);
                    for(int i=0;i<4;i++)
                    for(int j=0;j<4;j++)
                    {
                        float x=sign*(10.3f+1.6f*i),z=(j-1.5f)*2.1f;
                        m.Box(x,-.33f,z,1.55f,.15f,2,Steel);
                        m.Box(x,-.24f,z,1.39f,.08f,1.84f,0x3755A3);
                        m.Box(x,-.19f,z,.06f,.025f,1.84f,0x869CDD);
                    }
                }
                m.Drum(3.5f,0,1.8f,1,1,2.4f,Snow);
                m.Drum(3.5f,2.4f,1.8f,1.1f,.8f,.42f,Ink);
                m.Drum(3.5f,2.82f,1.8f,.8f,.15f,.22f,Mint);
                m.Drum(3.5f,3,1.8f,.06f,.06f,1.5f,Gold);
            }
            m.Drum(0,.01f,-4.7f,2.6f,2.45f,.12f,Ink,16);
            m.Ring(0,.15f,-4.7f,2.3f,.09f,Snow);
            for(int i=-1;i<=1;i+=2) m.Box(i*.46f,.16f,-4.7f,.18f,.02f,1.45f,Gold);
            m.Box(0,.16f,-4.7f,.92f,.02f,.2f,Gold);
            for(int sign=-1;sign<=1;sign+=2)
            {
                m.Ring(sign*3.5f,.03f,1.8f,1.88f,.08f,sign==1?Beam:Mint);
                for(int n=1;n<=8;n++)
                    m.Box(sign*.34f*n,.025f,-2.65f+.39f*n,.11f,.02f,.29f,Snow,sign*41);
            }
            return m;
        }

        static OrbitMesh Craft(int trim)
        {
            var m=new OrbitMesh();
            m.Box(0,0,0,1,.65f,3.1f,Snow);
            m.Box(0,.36f,.42f,.84f,.52f,1.32f,Ink);
            m.Box(0,.51f,1.1f,.69f,.12f,.06f,Mint);
            m.Box(0,.35f,-1,.86f,.12f,.75f,trim);
            for(int i=-1;i<=1;i+=2)
            {
                m.Box(i*.94f,-.08f,-.26f,1.3f,.24f,1.5f,Steel,i*26);
                m.Box(i*1.35f,.02f,-.68f,.47f,.5f,1.9f,Snow);
                m.Box(i*1.35f,.25f,-1.23f,.5f,.11f,.69f,trim);
                m.Box(i*1.35f,0,-1.65f,.38f,.31f,.11f,Mint);
            }
            return m;
        }

        static OrbitMesh Extractor()
        {
            var m=new OrbitMesh();
            m.Drum(0,.02f,0,1.5f,1.26f,.39f,Ink);
            m.Drum(0,.41f,0,1.25f,1,1.68f,Snow);
            for(int i=0;i<3;i++) m.Drum(0,.65f+i*.55f,0,1.26f-i*.08f,1.26f-i*.08f,.16f,Steel);
            m.Drum(0,2.1f,0,1,.6f,.52f,Gold);
            m.Drum(0,2.62f,0,.55f,.55f,.25f,Mint);
            return m;
        }

        static OrbitMesh Habitat()
        {
            var m=new OrbitMesh();
            for(int sign=-1;sign<=1;sign+=2)
            {
                m.Box(sign*1.5f,1.2f,0,.19f,2.4f,3,Snow);
                m.Box(sign*1.17f,1.2f,-1.5f,.72f,2.4f,.18f,Snow);
                m.Box(sign*.78f,1.1f,-1.6f,.1f,2.2f,.1f,Mint);
            }
            m.Box(0,1.2f,1.5f,3,2.4f,.18f,Snow);
            m.Box(0,1.37f,1.39f,2.21f,.85f,.08f,Ink);
            m.Box(0,1.28f,1.33f,1.83f,.12f,.03f,Mint);
            m.Box(0,2.41f,0,3.43f,.24f,3.42f,Steel);
            m.Drum(0,2.53f,0,1.45f,1.1f,.54f,Snow);
            m.Drum(0,3.07f,0,1.1f,.77f,.3f,Mint);
            return m;
        }

        Vector3 Route(int i,float t)
        {
            var point=Vector3.Lerp(sites[i],sites[2],t);
            point.y=3.5f+Mathf.Sin(Mathf.PI*t)*5;
            return point;
        }

        public void Sync(bool first,float yaw,float fraction)
        {
            var s=sim.Live;
            Position=new Vector3(s.x+s.vx*fraction,s.altitude+s.vy*fraction,s.z+s.vz*fraction)*.01f;
            astronaut.gameObject.SetActive(!s.flying && !first);
            astronaut.SetPositionAndRotation(Position,Quaternion.Euler(0,yaw,0));
            ship.gameObject.SetActive(!first || !s.flying);
            ship.SetPositionAndRotation(s.flying?Position:sites[s.site]+new Vector3(0,.55f,-4.7f),Quaternion.Euler(0,s.flying?yaw:180,0));
            factory.gameObject.SetActive(s.factory);
            for(int i=0;i<2;i++)
            {
                var p=s.colonies[i];
                mines[i].gameObject.SetActive(p.mine);
                habitats[i].gameObject.SetActive(p.habitat);
                routes[i].gameObject.SetActive(p.route);
                couriers[i].gameObject.SetActive(p.flight!=0);
                if(p.flight==0) continue;
                float t=p.flight>0?1-(p.flight-fraction)/sim.Rules.journeyTicks:-(p.flight+fraction)/sim.Rules.journeyTicks;
                couriers[i].SetPositionAndRotation(Route(i,t),Quaternion.LookRotation((sites[2]-sites[i])*Mathf.Sign(p.flight)));
            }
        }

        public void Dispose()
        {
            Object.Destroy(root.gameObject);
            foreach(var m in meshes) Object.Destroy(m);
            Object.Destroy(mat);
        }
    }
}
