using UnityEngine;
using Lumen.Simulation;
using Model=Lumen.Space.OrbitMesh;
using static Lumen.ValleyView;

namespace Lumen
{
    internal sealed class LeaderStudio : System.IDisposable
    {
        public static readonly int[] Skin={0xF5CEAC,0xEAB28B,0xD29169,0xBA7955,0x965A40,0x754331,0x54322C};
        public static readonly int[] Hair={0x2F2326,0x603A2D,0x984D2E,0xD4A059,0xABA19B};
        public static readonly int[] Eyes={0x4C2B21,0x95623C,0x527763,0x477798,0x827B76};
        public static readonly int[] Cloth={0x117F79,0xB44932,0x456499,0x885177,0xA27624};
        const int Gold=0xEFA945,Ivory=0xFFEAC5,Leather=0x633E32;
        readonly GameObject stage;
        readonly MeshFilter figure;
        readonly Mesh set;
        readonly Material mat;
        readonly Camera eye;
        readonly Vector3 origin=new Vector3(0,350,0);
        public float Yaw=158;
        public bool Portrait;
        float scale;

        public LeaderStudio(Camera camera)
        {
            eye=camera;
            stage=new GameObject("PC3 Atelier");
            mat=new Material(Resources.Load<Shader>("RiverPC1"));
            MeshFilter Part(string title)
            {
                var obj=new GameObject(title);
                obj.transform.SetParent(stage.transform,false);
                obj.AddComponent<MeshRenderer>().sharedMaterial=mat;
                return obj.AddComponent<MeshFilter>();
            }
            var m=new Model();
            m.Box(0,1.2f,2,18,14,.1f,0x233F44);
            for(int i=0;i<5;i++)
            {
                float radius=1.57f-i*.058f;
                Disc(m,1.29f,1.6f-i*.02f,radius,i==0 || i==3?0xE4A951:i==4?0x29716A:0x295759);
            }
            for(int j=0;j<52;j++)
            {
                float a=j*Mathf.PI/26;
                m.Box(1.48f*Mathf.Sin(a),1.29f+1.48f*Mathf.Cos(a),1.46f,.012f,j%13==0?.096f:.04f,.012f,Ivory,0,-j*360f/52);
            }
            m.Drum(0,-.24f,0,.81f,.81f,.15f,0x284747,40);
            m.Drum(0,-.09f,0,.81f,.77f,.035f,Gold,40);
            m.Drum(0,-.055f,0,.77f,.74f,.055f,0x436363,40);
            m.Ring(0,.001f,0,.62f,.009f,Gold);
            set=m.Finish("Studio");
            Part("Set").sharedMesh=set;
            figure=Part("Leader");
            eye.transform.SetPositionAndRotation(origin,Quaternion.identity);
            eye.farClipPlane=14;
            eye.fieldOfView=36;
        }

        static void Disc(Model m,float y,float z,float r,int color)
        {
            var p=new Vector3(0,y,z);
            Vector3 V(int i)=>p+new Vector3(Mathf.Sin(i*Mathf.PI/48)*r,Mathf.Cos(i*Mathf.PI/48)*r,0);
            for(int i=0;i<96;i++) m.Face(p,V(i),V(i+1),p,color);
        }

        public void Position()
        {
            float depth=Portrait?1.39f:4.15f;
            float offset=Mathf.Min(Screen.width/1280f,Screen.height/720f)*602f/Screen.width;
            var center=eye.ViewportToWorldPoint(new Vector3((1-offset)*.5f,.5f,depth));
            stage.transform.position=center-Vector3.up*(Portrait?1.63f*scale:.97f*scale);
            figure.transform.localRotation=Quaternion.Euler(0,Yaw,0);
            figure.transform.localScale=Vector3.one*scale;
        }

        public void Sculpt(LeaderLook a)
        {
            a.Validate();
            if(figure.sharedMesh!=null) Object.Destroy(figure.sharedMesh);
            scale=.91f+.017f*a.height;
            figure.sharedMesh=ModelFor(a).Finish("Leader preview");
            Position();
        }

        internal static Model ModelFor(LeaderLook a)
        {
            var m=new Model();
            int skin=Skin[a.skin],hair=Hair[a.hair],fabric=Cloth[a.cloth];
            Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);
            void Band(float y,float rx,float rz,float z,float top,float tx,float tz,float oz,int color,int sides=18)
            {
                Vector3 V(int i,float h,float w,float d,float depth)
                {
                    float t=i*2*Mathf.PI/sides;
                    return P(w*Mathf.Sin(t),h,depth+d*Mathf.Cos(t));
                }
                for(int i=0;i<sides;i++)
                    m.Face(V(i,y,rx,rz,z),V(i+1,y,rx,rz,z),V(i+1,top,tx,tz,oz),V(i,top,tx,tz,oz),color);
            }
            void OvalAt(float x,float y,float z,float w,float h,float d,int color,int n=12)
            {
                Vector3 V(int i,int j)
                {
                    float t=i*2*Mathf.PI/n,b=(j/8f-.5f)*Mathf.PI,f=Mathf.Cos(b);
                    return P(x+w*Mathf.Sin(t)*f,y+h*Mathf.Sin(b),z+d*Mathf.Cos(t)*f);
                }
                for(int j=0;j<8;j++)
                    for(int i=0;i<n;i++) m.Face(V(i,j),V(i+1,j),V(i+1,j+1),V(i,j+1),color);
            }
            float bulk=.85f+a.build*.03f,waist=(a.female?.162f:.188f)*bulk;
            float shoulders=(a.female?.187f:.215f)+.008f*a.shoulders;
            float hip=(a.female?.245f:.219f)*bulk;
            float cheek=.143f+.0035f*a.cheeks,jaw=.088f+.006f*a.jaw;
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*.127f;
                Beam(m,P(x,.146f,0),P(x*.84f,.78f,0),.074f*bulk,skin);
                m.Drum(x,0,0,.09f,.087f,.255f,Leather);
                m.Drum(x,.23f,0,.096f,.096f,.04f,Gold);
                OvalAt(x,.073f,.048f,.098f,.071f,.159f,Leather);
                for(int j=0;j<3;j++) m.Drum(x,.103f+.038f*j,0,.092f,.092f,.011f,0xA6754A);
                Vector3 elbow=P((shoulders+.084f)*s,1.031f,-.018f),wrist=P((shoulders+.115f)*s,.777f,.075f);
                Beam(m,elbow,wrist,.055f*bulk,skin);
                OvalAt(elbow.x,elbow.y,elbow.z,.06f*bulk,.07f,.06f*bulk,skin);
                Beam(m,P(shoulders*s,1.313f,0),elbow,.067f*bulk,skin);
                Beam(m,P(shoulders*s,1.334f,0),Vector3.Lerp(elbow,P(shoulders*s,1.334f,0),.48f),.088f*bulk,fabric);
                OvalAt(shoulders*s,1.306f,0,.093f*bulk,.087f,.092f,fabric);
                Beam(m,Vector3.Lerp(wrist,elbow,.1f),Vector3.Lerp(wrist,elbow,.31f),.063f*bulk,Leather);
                Beam(m,Vector3.Lerp(wrist,elbow,.13f),Vector3.Lerp(wrist,elbow,.17f),.065f*bulk,Gold);
                OvalAt(wrist.x,.719f,.086f,.056f,.092f,.062f,skin);
                OvalAt(wrist.x-s*.043f,.735f,.12f,.023f,.047f,.024f,skin);
            }
            Band(.52f,hip+.05f,.181f,0,1,waist,.138f,0,fabric);
            Band(.52f,hip+.055f,.185f,0,.562f,hip+.05f,.183f,0,Gold);
            Band(.58f,hip+.05f,.183f,0,.592f,hip+.05f,.183f,0,Ivory);
            Band(.96f,waist,.143f,0,1.29f,shoulders+.024f,.168f,0,fabric);
            Band(1.29f,shoulders+.024f,.168f,0,1.385f,shoulders-.04f,.118f,0,fabric);
            Band(1.385f,shoulders-.04f,.118f,0,1.41f,0,0,0,fabric);
            Band(.935f,waist+.026f,.151f,0,1.018f,waist+.016f,.153f,0,Leather);
            m.Box(0,.975f,.157f,.095f,.076f,.021f,Gold);
            m.Box(0,.975f,.172f,.055f,.039f,.013f,Leather);
            m.Box(-.088f,.81f,.154f,.068f,.277f,.022f,Leather,0,-12);
            m.Drum(0,1.33f,0,.093f,.083f,.214f,skin);
            for(int j=0;j<21;j++)
            {
                float t=j*Mathf.PI/20;
                OvalAt(.153f*Mathf.Cos(t),1.378f-.145f*Mathf.Sin(t),.082f+.1f*Mathf.Sin(t),.016f,.018f,.015f,j%3==0?Gold:Ivory,7);
            }
            m.Box(0,1.206f,.187f,.057f,.057f,.018f,Gold,0,45);
            Band(1.457f,.052f,.047f,.062f,1.506f,jaw,.112f,.035f,skin);
            Band(1.506f,jaw,.112f,.035f,1.604f,cheek,.151f,.016f,skin);
            Band(1.604f,cheek,.151f,.016f,1.744f,.164f,.163f,0,skin);
            Band(1.744f,.164f,.163f,0,1.834f,.116f,.104f,0,skin);
            for(int s=-1;s<=1;s+=2)
            {
                float x=(.052f+.002f*a.eyes)*s;
                OvalAt(s*cheek,1.603f,.002f,.031f,.055f,.036f,skin);
                OvalAt(s*cheek,1.55f,.015f,.014f,.02f,.014f,Gold);
                OvalAt(x,1.641f,.15f,.036f,.018f,.011f,Ivory);
                OvalAt(x,1.641f,.159f,.014f,.016f,.008f,Eyes[a.iris]);
                OvalAt(x,1.641f,.165f,.008f,.011f,.004f,0x271E24);
                OvalAt(x-.004f,1.646f,.168f,.003f,.003f,.003f,0xFFFAEE,6);
                Beam(m,P(x-s*.033f,1.675f,.164f),P(x+s*.033f,1.66f+.004f*a.brows,.142f),.009f,hair);
            }
            Band(1.57f,.017f,.015f,.163f,1.588f,.021f+a.nose*.0015f,.025f,.164f+.002f*a.nose,skin,8);
            Band(1.588f,.021f+a.nose*.0015f,.025f,.164f+.002f*a.nose,1.668f,.011f,.014f,.15f,skin,8);
            if(a.beard)
            {
                Band(1.4f,.037f,.043f,.088f,1.522f,jaw+.011f,.126f,.029f,hair);
                for(int s=-1;s<=1;s+=2) Beam(m,P(s*jaw*.75f,1.492f,.1f),P(s*cheek*.95f,1.634f,.038f),.028f,hair);
            }
            OvalAt(0,1.534f,.157f,.037f+a.lips*.002f,.007f+.001f*a.lips,.009f,0x944E42);
            OvalAt(0,1.536f,.165f,.035f+a.lips*.002f,.002f,.003f,0x582E2A);
            OvalAt(0,1.758f,-.024f,.18f,.126f,.189f,hair,18);
            OvalAt(0,1.661f,-.087f,.171f,.166f,.127f,hair,18);
            if(a.style==1 || a.style==3)
                for(int i=0;i<11;i++)
                {
                    float t=(i-5)*.255f;
                    OvalAt(.141f*Mathf.Sin(t),1.783f+.012f*Mathf.Cos(5*t),.133f*Mathf.Cos(t),.057f,.064f,.055f,hair);
                }
            if(a.style==2 || a.style==3)
                OvalAt(0,1.872f,-.112f,.121f,.106f,.117f,hair,16);
            if(a.style==3 || a.style==4)
                for(int s=-1;s<=1;s+=2)
                {
                    for(int i=0;i<10;i++)
                        OvalAt(s*(.154f+.011f*(i%2)),1.718f-i*.049f,.024f+i*.014f,.042f,.062f,.044f,hair);
                    m.Drum(.165f*s,1.264f,.15f,.044f,.044f,.032f,Gold);
                }
            if(a.style==4) OvalAt(0,1.546f,-.133f,.182f,.281f,.093f,hair);
            Band(1.74f,.184f,.191f,-.013f,1.767f,.185f,.192f,-.013f,fabric);
            return m;
        }

        public void Dispose()
        {
            Object.Destroy(figure.sharedMesh);
            Object.Destroy(mat);
            Object.Destroy(set);
            Object.Destroy(stage);
            if(eye!=null) { eye.farClipPlane=210; eye.fieldOfView=66; }
        }
    }
}
