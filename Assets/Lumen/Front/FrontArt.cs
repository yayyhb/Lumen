using UnityEngine;
using Lumen.Simulation;
using Model=Lumen.Space.OrbitMesh;
using static Lumen.ValleyView;

namespace Lumen
{
    internal static class FrontArt
    {
        public const int Teal=0x16786D, Red=0xC24434, Gold=0xFFC458, Cream=0xFFEAC1;
        const int Wood=0x905330, Dark=0x56372B, Rock=0x849498;
        public static Vector3 P(float x,float y,float z) => new Vector3(x,y,z);

        internal static void Pine(Model m,float x,float z,float h,float y=0)
        {
            m.Drum(x,y-.1f,z,h*.055f,h*.018f,h*.8f,Wood,7);
            for(int j=0;j<3;j++)
                m.Drum(x,y+h*(.22f+j*.19f),z,h*(.266f-j*.045f),.03f,h*.42f,
                    j==0?0x275958:j==1?0x337763:0x588C57,8);
        }

        public static Model Landscape(bool highland=false)
        {
            var m=new Model();
            var rand=new System.Random(highland?202:247);
            float R(float a,float b) => a+(b-a)*(float)rand.NextDouble();
            m.Globe(0,0,0,185,new[]{Cream,Cream,Cream,Cream,Cream,Cream},38);
            m.Box(0,-.7f,0,74,1.38f,45,highland?0xB6A859:0x9EBC51);
            m.Box(0,-.98f,0,130,1.4f,98,0x439EAB);
            for(int i=0;i<60;i++)
            {
                float a=i*2.39f,x=Mathf.Cos(a)*54,z=Mathf.Sin(a)*44;
                float r=R(5,15),h=highland?R(20,40):R(6,23);
                m.Drum(x,-2,z,r,r*.18f,h,i%2==0?0x52798A:0x45736A,7);
                m.Drum(x,h-2,z,r*.18f,0,h*.22f,h>16?Cream:0x689263,7);
                if(i%3==0)
                    for(int j=0;j<4;j++) Bush(m,x+j*2,16+i%7,z,R(1,2.7f),0xFFF9E6);
            }
            for(int i=0;i<300;i++)
            {
                float x=R(-40,40),z=R(-28,28);
                if(Mathf.Abs(x)<35 && Mathf.Abs(z)<21) continue;
                if(z>21 && Mathf.Abs(x)<31) m.Box(x,-.26f,z,1.7f,.02f,.096f,0xA4E8DE);
                else Pine(m,x,z,R(3,10));
            }
            for(int i=-12;i<=12;i+=2) m.Box(i*3,-.03f,0,1.52f,.06f,44,0xD6B271);
            for(int i=-6;i<=6;i+=2) m.Box(0,-.025f,i*3,74,.06f,1.7f,0xD6B271);
            for(int i=0;i<6900;i++)
            {
                float x=R(-36,36),z=R(-21,21);
                if(Mathf.Abs(x-Mathf.Round(x/6)*6)<R(.62f,.98f) ||
                    Mathf.Abs(z-Mathf.Round(z/6)*6)<R(.69f,1.07f))
                {
                    if(i%3==0) Oval(m,x,.014f,z,R(.03f,.2f),.069f,i%2==0?0xBE8B50:0xF5CE8B,5);
                    continue;
                }
                float h=R(.075f,.28f);
                for(int j=-1;j<2;j++)
                {
                    Vector3 a=P(x+.06f*j,0,z),b=a+P(j*.094f,h,.028f);
                    m.Face(a-Vector3.right*.032f,a+Vector3.right*.032f,b,b,i%2==0?0x789836:0xC2D354);
                }
                if(i%19==0) m.Drum(x,h*.75f,z,.025f,.075f,.067f,i%2==0?0xFFEEDC:0xFFAF21,5);
            }
            return m;
        }

        public static Model Deposit(int item,bool nile=false,int depleted=0)
        {
            var m=new Model();
            Oval(m,0,.022f,0,1.56f,1.44f,0x809143);
            if(item==0 && depleted>0)
            {
                if(depleted==1) Pine(m,-.69f,.64f,4.7f);
                for(int j=0;j<(depleted==1?1:2);j++)
                {
                    float x=j==0?.6f:-.69f;
                    m.Drum(x,0,.64f,.28f,.22f,.33f,Wood,8);
                    m.Drum(x,.33f,.64f,.2f,.2f,.015f,0xE2B172,8);
                }
                for(int j=depleted;j<3;j++)
                    Beam(m,P((j-1)*.52f,.28f,-1.03f),P((j-1)*.52f,.28f,.42f),.26f,Wood,true);
                return m;
            }
            if(item==0)
            {
                if(nile) NileArt.Palm(m,0,.81f,4.1f);
                else { Pine(m,-.69f,.64f,4.7f); Pine(m,.6f,.63f,3.8f); }
                for(int i=0;i<3;i++)
                    Beam(m,P((i-1)*.52f,.28f,-1.03f),P((i-1)*.52f,.28f,.42f),.26f,Wood,true);
                Beam(m,P(-.26f,.71f,-1.03f),P(-.26f,.71f,.42f),.26f,Dark,true);
            }
            else if(item==2)
            {
                for(int j=-1;j<2;j++) Bush(m,j*.53f,0,j*.22f,.75f,0x558B42);
                for(int j=0;j<31-depleted*10-(depleted==3?1:0);j++)
                {
                    float t=j*2.4f;
                    var point=P(Mathf.Sin(t)*1.02f,.57f+.14f*(j%3),Mathf.Cos(t)*.67f);
                    m.Drum(point.x,point.y,point.z,.09f,.074f,.14f,j%3==0?0xff9637:Red,6);
                }
            }
            else if(item==4 || item==5)
            {
                int baseColor=item==4?0x83442C:0x45596B;
                int vein=item==4?0xF3944F:0xC4E9EF;
                Oval(m,0,.033f,0,1.52f,1.39f,0xB69465);
                for(int i=0;i<7;i++)
                {
                    float x=Mathf.Sin(i*2.4f)*.81f,z=Mathf.Cos(i*2.4f)*.69f;
                    float h=.35f+.16f*(i%3)+.36f*(z+.7f);
                    m.Drum(x,0,z,.54f,.38f,h,baseColor,6);
                    m.Drum(x,h,z,.39f,.35f,.085f,vein,6);
                    m.Drum(x,h+.085f,z,.35f,.19f,.17f,item==4?0xBC6236:0x81A6B6,6);
                }
                Beam(m,P(-1.16f,.06f,-.94f),P(-.68f,1.3f,-.86f),.055f,Dark,true);
                Beam(m,P(-1.03f,1.36f,-.86f),P(-.35f,1.11f,-.86f),.09f,vein,true);
            }
            else for(int i=0;i<6-depleted*2;i++) Bush(m,Mathf.Sin(i*2.4f)*.7f,-.2f,Mathf.Cos(i*2.4f)*.68f,
                .55f+i*.17f,i%2==0?Rock:0xA4ADAA);
            return m;
        }

        static void Facade(Model m,BuildingKind kind,int team)
        {
            // Wattle gables, bundled reeds, lashings and an inset plank door.
            for(int s=-1;s<=1;s+=2)
            {
                for(int n=0;n<10;n++)
                {
                    float y=2.02f+n*.094f;
                    m.Box(0,y,s*1.1f,2.38f-n*.236f,.096f,.074f,n%2==0?0xB67E48:0xCF9658);
                }
                Beam(m,P(-1.16f,1.94f,s*1.14f),P(1.16f,1.94f,s*1.14f),.085f,Dark);
                for(int n=0;n<22;n++)
                {
                    float z=-1.42f+.134f*n;
                    var eave=P(s*1.58f,1.88f+.034f*Mathf.Sin(n*7),z);
                    Beam(m,P(0,3.15f,z),eave,.081f,n%3==0?0xD19036:n%3==1?0xF5C568:0xE1AA4B);
                }
                for(int n=0;n<3;n++)
                {
                    float t=.25f+.32f*n;
                    Beam(m,P(s*t*1.58f,3.24f-t*1.27f,-1.48f),P(s*t*1.58f,3.24f-t*1.27f,1.48f),.032f,Wood);
                }
                for(int j=-1;j<=1;j+=2)
                for(int k=0;k<4;k++) m.Drum(s*1.06f,1.47f+k*.038f,j,.133f,.133f,.03f,0xDFB46F,8);
                for(int n=0;n<15;n++)
                    m.Box(s*1.158f,.32f+n*.108f,0,.056f,.103f,1.84f,n%3==0?0x96603B:0xB47A46);
                m.Box(s*1.194f,1.04f,0,.062f,1.75f,.11f,Dark);
                if(kind!=BuildingKind.Home) continue;
                m.Box(s*.48f,1,-1.12f,.098f,1.78f,.11f,Dark);
                for(int n=0;n<3;n++)
                    m.Box(s*(.075f+.15f*n),1,-1.067f,.144f,1.61f,.07f,n==1?0x995031:0xB46438);
                for(int n=0;n<2;n++) m.Box(0,.52f+n*.92f,-1.13f,.87f,.095f,.07f,Dark);
                m.Box(s*.77f,1.2f,-1.094f,.39f,.48f,.05f,0x442C28);
                for(int n=-1;n<=1;n++)
                    m.Box(s*.77f+n*.103f,1.2f,-1.134f,.032f,.5f,.03f,0xD09354);
                m.Box(s*.77f,.93f,-1.15f,.46f,.07f,.19f,Wood);
            }
            if(kind==BuildingKind.Home)
            {
                m.Box(0,.105f,-1.28f,1.06f,.19f,.29f,0x948574);
                m.Box(.29f,.93f,-1.16f,.072f,.18f,.09f,Gold);
                m.Box(0,1.76f,-1.18f,.76f,.09f,.06f,team);
            }
        }

        public static Model Building(BuildingKind kind,int team,bool ghost=false,bool nile=false,bool river=false)
        {
            var m=new Model();
            int timber=ghost?team:Wood, dark=ghost?team:Dark,roof=ghost?team:0xEBAC47;
            Oval(m,.17f,.024f,.09f,1.76f,1.63f,ghost?team:0x7E7C43);
            bool tower=kind==BuildingKind.CivilOutpost || kind==BuildingKind.MilitaryOutpost;
            if(river && !tower && !ghost && !nile) Facade(m,kind,team);
            float y=tower?1.86f:0;
            if(tower)
            {
                if(river && !ghost) ConstructionArt.Tower(m,kind,4,team);
                if(river && ghost)
                    for(int x=-1;x<=1;x+=2)
                    for(int z=-1;z<=1;z+=2) m.Drum(x*1.06f,0,z,.13f,.11f,y,team);
                for(int n=0;n<6;n++) m.Box(0,.27f+n*.29f,-1.16f,.66f,.082f,.112f,timber);
                for(int side=-1;side<=1;side+=2)
                    Beam(m,P(side*.3f,0,-1.16f),P(side*.3f,2,-1.16f),.052f,dark);
            }
            m.Box(0,y+.105f,0,2.37f,.21f,2.36f,timber);
            for(int side=-1;side<=1;side+=2)
            {
                for(int j=-1;j<=1;j+=2) m.Drum(side*1.06f,0,j,.114f,.098f,y+2.18f,dark);
                for(int i=0;i<(tower?3:kind==BuildingKind.Home?9:5);i++)
                    Beam(m,P(1.07f*side,y+.3f+i*.18f,-1),P(1.07f*side,y+.3f+i*.18f,1),.093f,timber,true);
                if(nile)
                {
                    int clay=ghost?team:0xD7995C;
                    m.Box(side*1.08f,y+1,0,.28f,2,2.38f,clay);
                    m.Box(side*.65f,y+2.2f,0,1.32f,.27f,2.59f,ghost?team:Cream);
                    m.Box(side*1.18f,y+2.46f,0,.19f,.32f,2.52f,clay);
                    m.Box(side*.86f,y+1.12f,-1.06f,.62f,2.14f,.22f,clay);
                }
                else for(int i=0;i<5;i++)
                {
                    float t=.1f+i*.2f;
                    m.Box(side*1.44f*t,y+3.01f-t*1.15f,0,.57f,.21f,2.95f,roof,0,-side*39);
                    Beam(m,P(side*1.44f*t-.13f,y+3.11f-t*1.15f,-1.48f),
                        P(side*1.44f*t+.13f,y+3.11f-t*1.15f,-1.48f),.048f,ghost?team:Gold);
                }
                if(!nile) Beam(m,P(0,y+3.08f,-1.48f),P(side*1.63f,y+1.79f,-1.48f),.107f,dark,true);
                m.Drum(side*1.06f,y+1.57f,-1,.123f,.123f,.27f,team);
            }
            m.Box(0,y+2.08f,-1,2.52f,.23f,.16f,dark);
            m.Box(0,y+2.13f,-1.38f,.76f,.81f,.08f,team);
            if(!nile) Beam(m,P(0,y+3.05f,-1.6f),P(0,y+3.05f,1.58f),.11f,dark,true);
            if(!tower)
                for(int j=0;j<9;j++) m.Box(0,.35f+j*.18f,1.03f,2.08f,.167f,.21f,dark);
            if(kind==BuildingKind.Home)
            {
                m.Box(-.75f,.99f,-1,.51f,1.7f,.13f,timber);
                m.Box(.75f,.99f,-1,.51f,1.7f,.13f,timber);
                m.Box(0,.99f,-.99f,.98f,1.65f,.1f,team);
            }
            if(kind==BuildingKind.Store)
            {
                for(int i=0;i<3;i++) Beam(m,P(-.71f+i*.38f,.4f,-.83f),P(-.71f+i*.38f,.4f,.55f),.19f,timber,true);
                m.Drum(.58f,.22f,-.15f,.31f,.42f,.6f,ghost?team:Red);
                m.Drum(.58f,.82f,-.15f,.42f,.19f,.18f,roof);
            }
            if(kind==BuildingKind.Workshop)
            {
                m.Box(0,.54f,-.68f,1.72f,.67f,.66f,timber);
                m.Box(0,.93f,-.68f,1.95f,.13f,.8f,dark);
                m.Drum(.47f,1,-.72f,.2f,.17f,.24f,Rock,7);
                m.Box(-.4f,1.04f,-.66f,.53f,.07f,.065f,Gold);
            }
            if(kind==BuildingKind.Barracks && river && !ghost && !nile) ConstructionArt.Rack(m);
            if(kind==BuildingKind.Barracks || kind==BuildingKind.MilitaryOutpost)
            {
                for(int i=-1;i<=1;i++)
                {
                    float x=i*.24f+(river && tower ? .78f : 0);
                    m.Drum(x,0,-1.29f,.04f,.04f,1.36f,dark);
                    m.Drum(x,1.36f,-1.29f,.1f,0,.36f,Rock,6);
                }
            }
            int ink=ghost?team:Cream;
            if(kind==BuildingKind.Store)
                for(int j=-1;j<=1;j++) m.Box(.16f*j,y+2.12f,-1.45f,.085f,.43f,.04f,ink,0,-20);
            else if(kind==BuildingKind.Workshop)
            {
                m.Box(0,y+2.1f,-1.45f,.074f,.49f,.038f,ink,0,-29);
                m.Box(.06f,y+2.28f,-1.45f,.33f,.14f,.038f,ink,0,-29);
            }
            else if(kind==BuildingKind.Home)
                for(int j=-1;j<=1;j+=2) m.Box(.12f*j,y+2.17f,-1.45f,.37f,.09f,.04f,ink,0,-j*40);
            else if(river && kind==BuildingKind.CivilOutpost)
            {
                m.Box(-.13f,y+2.12f,-1.45f,.064f,.55f,.04f,ink);
                m.Box(.05f,y+2.25f,-1.45f,.32f,.22f,.04f,ink);
            }
            else
            {
                for(int j=-1;j<=1;j+=2) m.Box(0,y+2.12f,-1.45f,.085f,.55f,.04f,ink,0,j*45);
                if(river && kind==BuildingKind.MilitaryOutpost) m.Box(0,y+2.12f,-1.45f,.054f,.55f,.04f,ink);
            }
            return m;
        }

        public static Model Person(int color,bool fighter,bool ranged,int variant=-1)
        {
            var m=new Model();
            Oval(m,0,.04f,0,.36f,.3f,0x79773E);
            m.Drum(0,.62f,0,.314f,.238f,.63f,color);
            m.Drum(0,.88f,0,.3f,.29f,.08f,Dark);
            m.Drum(0,1.22f,0,.28f,.118f,.15f,fighter?Gold:Cream);
            int hair=variant<0?Dark:LeaderStudio.Hair[variant%5];
            int skin=variant<0?0xe29b69:LeaderStudio.Skin[1+variant%5];
            m.Globe(0,1.53f,0,.228f,variant<0?new[]{0xb7744b,0xdf945f,0xe29b69,0xe29b69,Dark,Dark}:
                new[]{skin,skin,skin,skin,hair,hair},10);
            m.Drum(0,1.61f,0,.242f,.22f,.09f,fighter?Gold:color);
            m.Drum(0,1.69f,0,.23f,.13f,.128f,hair);
            if(variant>=0)
            {
                m.Drum(0,1.2f,0,.286f,.286f,.047f,LeaderStudio.Cloth[variant%5]);
                if(variant%3==0) m.Globe(0,1.83f,-.044f,.122f,new[]{hair,hair,hair,hair},9);
                if(variant%3==1)
                    for(int i=-1;i<=1;i+=2) Beam(m,P(i*.2f,1.65f,0),P(i*.235f,1.29f,.08f),.055f,hair);
            }
            for(int j=-1;j<=1;j+=2)
            {
                m.Box(j*.082f,1.55f,.203f,.034f,.046f,.024f,Dark);
                Beam(m,P(j*.25f,1.2f,0),P(j*.35f,.85f,.18f),.086f,variant<0?0xCD875D:skin);
            }
            if(fighter)
            {
                m.Drum(.35f,.29f,.2f,.039f,.039f,1.45f,Wood);
                m.Drum(.35f,1.74f,.2f,.09f,0,.32f,Rock,6);
                if(!ranged) Beam(m,P(-.3f,1,.21f),P(-.3f,1,.33f),.34f,Dark,true);
            }
            return m;
        }
    }
}
