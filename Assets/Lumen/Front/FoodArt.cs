using UnityEngine;
using Lumen.Simulation;
using Model=Lumen.Space.OrbitMesh;
using static Lumen.ValleyView;
using static Lumen.FrontArt;

namespace Lumen
{
    internal static class FoodArt
    {
        const int Twig=0x794327, Reed=0xC98949, Straw=0xFFD188, Dark=0x543520;
        static readonly int[] Berry={0x8F213A,0xCC2B38,0xF94545,0xFF9072};

        public static Model Thicket(int stage)
        {
            var m=new Model();
            Oval(m,0,.022f,0,1.37f,1.18f,0x556934);
            for(int j=0;j<9;j++)
            {
                float a=j*2.4f;
                var dir=P(Mathf.Sin(a),0,Mathf.Cos(a));
                var top=dir*(j==0?0:.79f)+Vector3.up*(j==0?1.06f:.58f+.09f*(j%3));
                Beam(m,dir*.41f,top,.048f,Twig);
                RiverFlora.Clump(m,top,.55f,.39f,j%2==0?0x49833D:0x397245);
                for(int i=0;i<5;i++)
                {
                    float t=i*1.257f;
                    var outwards=P(Mathf.Cos(t),0,Mathf.Sin(t));
                    var p=top+outwards*.36f+Vector3.up*(i%2==0?.23f:.115f);
                    var tip=p+outwards*.22f+Vector3.up*.116f;
                    var side=Vector3.Cross(outwards,Vector3.up)*.118f;
                    m.Face(p,p+side,tip,p-side,0x9CC748);
                    if((i+j)%3<stage) continue;
                    for(int k=0;k<3;k++)
                    {
                        var b=p+outwards*.083f+side*(k-1)*.52f+Vector3.up*(k==1?.04f:-.038f);
                        m.Globe(b.x,b.y,b.z,.065f,Berry,6);
                    }
                }
            }
            return m;
        }

        internal static Model Tracks()
        {
            var m=new Model();
            Oval(m,0,.026f,0,1.31f,1.16f,0x93964F);
            for(int i=0;i<6;i++)
                for(int j=-1;j<=1;j+=2)
                    Oval(m,-.91f+i*.36f,.033f,i*.18f-.55f+j*.059f+.19f*(i%2),.093f,.043f,0x635135,7);
            for(int j=-1;j<=1;j+=2) RiverFlora.Clump(m,P(j*1.03f,.11f,.38f),.36f,.3f,0x7B823F);
            return m;
        }

        internal static Model FishRack(int stage)
        {
            var m=new Model();
            for(int s=-1;s<=1;s+=2)
            {
                Beam(m,P(s*.84f,0,0),P(s*.84f,1.34f,0),.062f,Twig,true);
                Beam(m,P(s*.84f,.018f,-.65f),P(s*.84f,.85f,0),.044f,Twig);
                m.Drum(s*.84f,1.075f,0,.071f,.071f,.116f,Reed);
            }
            Beam(m,P(-1,1.12f,0),P(1,1.12f,0),.054f,Twig);
            for(int i=-4;i<=4;i++)
            {
                Beam(m,P(i*.16f,1.12f,0),P(i*.16f,.31f,0),.009f,Straw);
                if(i<4) Beam(m,P(i*.16f,.31f,0),P(i*.16f+.16f,1.12f,0),.009f,Reed);
            }
            for(int i=0;i<5;i++) Beam(m,P(-.64f,.31f+.16f*i,0),P(.64f,.31f+.16f*i,0),.01f,Reed);
            for(int i=stage;i<3;i++) m.Globe((i-1)*.39f,1.145f,0,.099f,new[]{Dark,0xCC532F,Straw,0xDD6238},8);
            return m;
        }

        public static Model Picking(int skin)
        {
            var m=new Model();
            m.Globe(0,0,0,.065f,new[]{skin,skin,skin,skin},12);
            for(int i=0;i<4;i++)
            {
                float x=(i-1.5f)*.027f;
                var middle=P(x,.022f,.088f-.009f*i);
                Beam(m,P(x,0,.025f),middle,.016f,skin);
                Beam(m,middle,P(x,-.004f,.139f-.009f*i),.014f,skin);
            }
            Beam(m,P(-.034f,-.012f,.02f),P(-.073f,-.044f,.078f),.019f,skin);
            Beam(m,P(-.073f,-.044f,.078f),P(-.039f,-.056f,.124f),.017f,skin);
            return m;
        }

        public static Model Fruit()
        {
            var m=new Model();
            m.Globe(0,0,0,.036f,Berry,9);
            m.Globe(.043f,.007f,0,.028f,Berry,9);
            return m;
        }

        public static Model Spear(int skin)
        {
            var m=new Model();
            HarvestArt.Grip(m,skin);
            Beam(m,P(0,-.25f,0),P(0,.82f,0),.029f,Twig);
            for(int j=0;j<4;j++) m.Drum(0,.678f+j*.031f,0,.037f,.037f,.023f,Straw,8);
            for(int i=-1;i<=1;i++)
            {
                Beam(m,P(0,.80f,0),P(i*.055f,.893f,0),.017f,Reed);
                m.Drum(i*.055f,.88f,0,.019f,0,.192f-Mathf.Abs(i)*.047f,0xD6DFD2,6);
                Beam(m,P(i*.055f,.95f,0),P(i*.055f+.026f,.921f,0),.006f,0xD6DFD2);
            }
            return m;
        }

        public static Model Bow(int skin)
        {
            var m=new Model();
            HarvestArt.Grip(m,skin);
            Beam(m,P(0,-.1f,0),P(0,.1f,0),.034f,Dark);
            for(int s=-1;s<=1;s+=2)
            {
                var a=P(0,0,0);
                for(int i=1;i<=9;i++)
                {
                    float t=i/9f;
                    var b=P(0,s*t*.61f,-.194f*t*t);
                    Beam(m,a,b,.032f-t*.018f,i==2 || i==9?Straw:Twig);
                    a=b;
                }
            }
            return m;
        }

        public static Model Arrow(bool stringOnly)
        {
            var m=new Model();
            Beam(m,Vector3.zero,Vector3.forward,stringOnly?.0026f:.009f,stringOnly?Straw:Reed);
            if(stringOnly) return m;
            for(int i=-1;i<=1;i+=2)
            {
                m.Box(i*.016f,0,.145f,.028f,.006f,.13f,0xD76633);
                Beam(m,P(i*.021f,0,.93f),P(0,0,1.043f),.013f,0x5C7270);
            }
            return m;
        }

        public static Model Basket(bool full,FoodKind kind=FoodKind.Berries)
        {
            var m=new Model();
            m.Drum(0,-.116f,0,.114f,.186f,.199f,Twig,16);
            for(int j=0;j<10;j++)
            {
                float r=.123f+j*.008f;
                m.Drum(0,-.116f+j*.021f,0,r,r+.003f,.015f,j%3==0?Straw:Reed,16);
            }
            for(int i=0;i<12;i++)
            {
                float a=i*Mathf.PI/6;
                var d=P(Mathf.Cos(a),0,Mathf.Sin(a));
                Beam(m,d*.122f-Vector3.up*.11f,d*.199f+Vector3.up*.088f,.007f,Dark);
            }
            m.Drum(0,.085f,0,.194f,.198f,.003f,Dark,16);
            m.Ring(0,.091f,0,.202f,.019f,Straw,24);
            if(!full) return m;
            if(kind==FoodKind.Fish)
            {
                Body(m,P(-.14f,.104f,0),P(.093f,.151f,0),.027f,.036f,.077f,.064f,0x56979B,0xDBF1DC);
                Body(m,P(.093f,.151f,0),P(.214f,.164f,0),.077f,.064f,0,0,0x56979B,0xDBF1DC);
                Body(m,P(-.24f,.137f,0),P(-.14f,.104f,0),.067f,.008f,.027f,.036f,0xE28542,0xE28542);
                m.Globe(.12f,.174f,-.046f,.011f,new[]{Dark,Dark,Dark},6);
            }
            else if(kind==FoodKind.Meat)
            {
                for(int i=-1;i<=1;i++)
                {
                    m.Box(0,i==0?.127f:.095f,i*.088f,.244f,.107f,.086f,0x9E5531);
                    m.Box(.01f,i==0?.127f:.095f,i*.088f,.025f,.114f,.089f,Straw);
                }
            }
            else for(int i=0;i<46;i++)
            {
                float r=.024f*Mathf.Sqrt(i);
                m.Globe(Mathf.Sin(i*2.4f)*r,.154f-r*r*2,Mathf.Cos(i*2.4f)*r,.029f,Berry,7);
            }
            return m;
        }

        // Cross sections along the spine. Shared by the fish, the deer and its muzzle.
        static void Body(Model m,Vector3 start,Vector3 end,float h,float w,float h2,float w2,int back,int belly)
        {
            Vector3 Section(Vector3 centre,float y,float z,float a)=>centre+P(0,y*Mathf.Cos(a),z*Mathf.Sin(a));
            for(int j=0;j<10;j++)
            {
                float a=j*Mathf.PI/5,b=(j+1)*Mathf.PI/5;
                m.Face(Section(start,h,w,a),Section(start,h,w,b),Section(end,h2,w2,b),Section(end,h2,w2,a),
                    j>=3 && j<=6?belly:back);
            }
        }

        public static Model Trout()
        {
            var m=new Model();
            const int scales=0x488D94,silver=0xD5F1CF,fin=0xF09D4C;
            var a=P(-.257f,0,0); var b=P(.036f,.013f,0); var c=P(.22f,.01f,0);
            Body(m,a,b,.032f,.018f,.114f,.085f,scales,silver);
            Body(m,b,c,.114f,.085f,.073f,.058f,0x63ADAB,silver);
            Body(m,c,P(.32f,-.008f,0),.073f,.058f,0,0,scales,silver);
            Body(m,P(-.14f,.076f,0),P(-.035f,.09f,0),.067f,.007f,0,0,fin,fin);
            foreach(int s in new[]{-1,1})
            {
                m.Globe(.215f,.03f,s*.056f,.023f,new[]{Dark,Dark,Dark},8);
                Beam(m,P(.122f,-.019f,s*.076f),P(.019f,-.07f,s*.15f),.022f,fin);
                for(int i=0;i<6;i++) m.Box(.09f-i*.04f,.025f,s*(.08f-Mathf.Max(0,i-1)*.008f),.019f,.019f,.011f,silver);
            }
            return m;
        }

        public static Model Tail()
        {
            var m=new Model();
            Body(m,P(-.139f,0,0),Vector3.zero,.116f,.006f,.032f,.018f,0xF09D4C,0xF09D4C);
            return m;
        }

        public static Model Deer()
        {
            var m=new Model();
            const int coat=0xB56031,belly=0xF1C88D;
            var a=P(-.55f,.81f,0); var b=P(-.25f,.76f,0); var c=P(.32f,.8f,0);
            Body(m,P(-.66f,.81f,0),a,0,0,.2f,.17f,coat,belly);
            Body(m,a,b,.2f,.17f,.31f,.245f,coat,belly);
            Body(m,b,c,.31f,.245f,.265f,.21f,coat,belly);
            Body(m,c,P(.55f,.87f,0),.265f,.21f,.1f,.117f,coat,belly);
            Beam(m,P(-.56f,.92f,0),P(-.71f,1.017f,0),.065f,belly);
            return m;
        }

        public static Model DeerLeg(bool front)
        {
            var m=new Model();
            var knee=P(front?.023f:-.095f,-.419f,0);
            var foot=P(.043f,-.725f,0);
            Beam(m,Vector3.zero,knee,front?.076f:.096f,0xB56031);
            Beam(m,knee,foot,.042f,0x884022);
            m.Box(.058f,-.753f,0,.134f,.091f,.091f,Dark);
            return m;
        }

        public static Model DeerHead()
        {
            var m=new Model();
            const int coat=0xB56031,belly=0xF1C88D;
            Beam(m,P(.32f,.8f,0),P(.545f,1.276f,0),.159f,coat);
            Beam(m,P(.461f,.82f,0),P(.622f,1.219f,0),.082f,belly);
            var head=P(.6f,1.301f,0);
            Body(m,P(.407f,1.34f,0),head,0,0,.167f,.137f,coat,belly);
            Body(m,head,P(.884f,1.218f,0),.167f,.137f,.061f,.063f,coat,belly);
            m.Globe(.874f,1.23f,0,.065f,new[]{Dark,Dark,Dark},8);
            for(int s=-1;s<=1;s+=2)
            {
                float side=s*.135f;
                m.Globe(.668f,1.331f,s*.12f,.029f,new[]{Dark,Dark,Dark},8);
                Beam(m,P(.53f,1.389f,side*.54f),P(.413f,1.553f,s*.223f),.057f,coat);
                Beam(m,P(.546f,1.406f,side*.67f),P(.457f,1.543f,s*.222f),.031f,belly);
                var fork=P(.545f,1.61f,s*.18f);
                Beam(m,P(.546f,1.411f,side*.49f),fork,.026f,Dark);
                Beam(m,fork,P(.39f,1.816f,s*.283f),.02f,Twig);
                Beam(m,fork,P(.62f,1.793f,s*.238f),.018f,Twig);
                Beam(m,P(.46f,1.712f,s*.24f),P(.328f,1.76f,s*.253f),.014f,Twig);
            }
            return m;
        }
    }
}
