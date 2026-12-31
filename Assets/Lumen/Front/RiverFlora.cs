using UnityEngine;
using Model=Lumen.Space.OrbitMesh;
using static Lumen.FrontArt;
using static Lumen.ValleyView;

namespace Lumen
{
    // Geometry belongs to the view. Each patch has a private seed independent of simulation RNG.
    internal static class RiverFlora
    {
        const int Leaf=0x03000000,Blade=0x01000000;
        static readonly int[] Grass={0x77A249,0x93B94F,0x6A994A,0xB7C756,0x8FAE42};
        static readonly int[] Flowers={0xFFFCDF,0xFFBE23,0x9898EA,0xFFF4C7};
        static readonly int[] Leaves={0x65943D,0x4D8741,0x8AA53F,0x49885A,0xA1B945};
        static Vector3 Radial(float a)=>P(Mathf.Cos(a),0,Mathf.Sin(a));
        static float Range(System.Random r,float lo,float hi)=>lo+(hi-lo)*(float)r.NextDouble();

        // Offset rings give a faceted irregular crown or a worn pebble without a sphere mesh per object.
        internal static void Clump(Model m,Vector3 center,float radius,float height,int color,int sides=7)
        {
            Vector3 Low(float a)=>center+Radial(a)*radius*(.87f+.12f*Mathf.Sin(3*a+center.x))-Vector3.up*height*.3f;
            Vector3 High(float a)=>center+Radial(a+.24f)*(.77f*radius)+Vector3.up*height*(.45f+.16f*Mathf.Cos(2*a+center.z));
            var top=center+P(.12f*radius,height,-.09f*radius);
            var bottom=center-Vector3.up*(height*.91f);
            var a=Low(0); var b=High(0);
            for(int j=1;j<=sides;j++)
            {
                float t=2*Mathf.PI*j/sides;
                var c=Low(t); var d=High(t);
                m.Face(a,b,d,c,color);
                m.Face(b,top,top,d,color);
                m.Face(a,c,bottom,bottom,color);
                a=c; b=d;
            }
        }

        internal static void Tree(Model m,Vector3 basePoint,float size,int seed,bool willow=false,bool distant=false)
        {
            var rng=new System.Random(seed);
            float R(float a,float b)=>Range(rng,a,b);
            var up=Vector3.up*size;
            var fork=basePoint+up*.36f+Radial(seed)*size*.038f;
            var trunk=willow?0x675341:seed%3==0?0xB7A58A:0x684430;
            Beam(m,basePoint-Vector3.up*.12f,fork,size*.043f,trunk);
            Beam(m,fork,fork+up*.39f,size*.029f,trunk);
            int tint=willow?0x8DAA54:Leaves[rng.Next(Leaves.Length)];
            int count=distant?3:6;
            for(int j=0;j<count;j++)
            {
                var outwards=Radial(seed+j*2.4f);
                var elbow=fork+up*(.032f*j)+outwards*size*.094f;
                var tip=elbow+up*R(.12f,.25f)+outwards*size*R(.066f,.154f);
                if(!distant)
                {
                    Beam(m,fork+up*(.025f*j),elbow,size*.021f,trunk);
                    Beam(m,elbow,tip,size*.014f,trunk);
                }
                int color=willow?(j%2==0?0x649451:0x81AA59):j%3==0?0x477D41:tint;
                Clump(m,tip,size*R(.16f,.234f),size*R(.13f,.19f),Leaf|color,distant?5:8);
                if(distant) continue;
                Clump(m,tip+up*.11f+outwards*.2f,size*.136f,size*.111f,Leaf|tint,6);
                if(!willow) continue;
                for(int k=0;k<8;k++)
                {
                    var p=tip+Radial(k*.7854f)*size*.145f;
                    var edge=p+outwards*.22f-up*R(.21f,.4f);
                    var width=Radial(k*.7854f+1.57f)*.18f;
                    m.Face(p-width,p+width,edge+.14f*width,edge-.14f*width,Leaf|color);
                }
            }
            Clump(m,fork+up*.43f,size*.23f,size*.208f,Leaf|tint,distant?6:9);
        }

        // The three trunks follow the existing thirds of the wood stock.
        internal static Vector3 Stump(int i)=>i==0?P(.08f,.32f,-.21f):i==1?P(.83f,.32f,.63f):P(-.76f,.32f,.74f);
        static float Size(int i)=>i==0?4.6f:i==1?6.7f:8.1f;

        // The tall canopy grows from the corners of existing solid plots.
        // Keep the passage between them free, including after a change of detail.
        internal static Model Grove(int seed,bool rich)
        {
            var m=new Model();
            for(int s=-1;s<=1;s+=2)
            {
                var root=P(s*.94f,0,s*.97f);
                var fork=root+P(s*.24f,3.8f,-.2f);
                int bark=s<0?0x604131:0x806049;
                m.Drum(root.x,-.12f,root.z,.29f,.19f,3.4f,bark,9);
                Beam(m,root+Vector3.up*2.7f,fork,.17f,bark);
                for(int i=0;i<6;i++)
                {
                    var dir=Radial(seed+i*2.4f);
                    var tip=fork+dir*(1.4f-.13f*i)+Vector3.up*(.59f*i+.6f);
                    Beam(m,fork,tip,.097f,bark);
                    int leaf=0x03000000|(i<2?0x336347:i<4?0x62893A:0x99B848);
                    Clump(m,tip,1.76f,1.13f,leaf,8);
                    if(!rich) continue;
                    Clump(m,tip+dir*1.03f,.99f,.8f,leaf);
                    Beam(m,root+Vector3.up*.46f,root+dir*.55f,.072f,bark);
                    var p=root+dir*.54f;
                    for(int j=0;j<7;j++)
                    {
                        var axis=Radial(j*.91f);
                        var edge=Vector3.Cross(axis,Vector3.up)*.079f;
                        var middle=p+axis*.22f+Vector3.up*.36f;
                        var end=p+axis*.43f+Vector3.up*(.23f+.04f*j);
                        m.Face(p,middle-edge,end,middle+edge,j%2==0?0x0353843A:0x038DAE42);
                    }
                }
            }
            return m;
        }

        internal static Model Shallows()
        {
            var m=new Model();
            var rng=new System.Random(153);
            for(int s=-1;s<=1;s+=2)
            for(int i=0;i<440;i++)
            {
                float x=(float)rng.NextDouble()*76-38;
                if(Mathf.Abs(x-24*Mathf.Round(x/24))<1.6f) continue;
                float t=(float)rng.NextDouble();
                float radius=.04f+.087f*(float)rng.NextDouble();
                var p=P(x,-.027f-.34f*t,27+s*(4.5f-.31f*t));
                Clump(m,p,radius,.52f*radius,i%3==0?0x858784:i%3==1?0xCAB284:0xA58C71,5);
            }
            return m;
        }
        static int Seed(int i,int variant)=>71+variant*17+i;
        internal static Vector3 BarkPoint(int i,int variant)
        {
            float seed=Seed(i,variant);
            return Stump(i)+Vector3.up*.71f+Radial(seed)*.08f;
        }

        internal static Model FallingTree(int i,int variant)
        {
            var m=new Model();
            Tree(m,Vector3.zero,Size(i),Seed(i,variant));
            return m;
        }

        public static Model Timber(int stage,int variant)
        {
            var m=new Model();
            for(int i=0;i<3;i++)
            {
                var p=Stump(i);
                float radius=Size(i)*.047f;
                m.Drum(p.x,-.09f,p.z,radius*1.35f,radius,.41f,0x684430,9);
                if(stage<=i) Tree(m,p,Size(i),Seed(i,variant));
                else
                {
                    m.Drum(p.x,p.y,p.z,radius*.92f,radius*.92f,.014f,0xE2B172,9);
                    m.Drum(p.x,p.y+.014f,p.z,radius*.55f,radius*.55f,.005f,0xB67D44,9);
                }
            }
            for(int j=stage;j<3;j++)
            {
                var a=P((j-1)*.49f,.23f,-1.24f);
                Beam(m,a,a+Vector3.forward*.78f,.219f,0x835437,true);
            }
            return m;
        }

        public static Model Quarry(int stage)
        {
            var m=new Model();
            Oval(m,0,.026f,0,1.43f,1.31f,0x8B805E);
            for(int i=0;i<12;i++)
            {
                var p=Radial(i*2.4f);
                float size=i<6-stage*2?.38f+.075f*(i%3):.12f;
                Clump(m,p*(i<6?.86f:1.18f)+Vector3.up*(size*.46f),size,size,i%2==0?0x667277:0xA7AEAE);
            }
            if(stage==3) return m;
            float h=1.27f-.24f*stage;
            m.Drum(0,-.18f,0,.86f,.69f,h*.8f,0x637277,8);
            m.Drum(0,h*.8f-.18f,0,.695f,.666f,.068f,0xDAD3B6,8);
            m.Drum(0,h*.8f-.112f,0,.68f,.47f,.2f*h+.112f,0x929E9F,8);
            for(int j=0;j<3;j++)
                Beam(m,P(-.14f,h+.01f,.03f),Radial(j*2.18f)*.41f+Vector3.up*(h+.01f),.015f,0x475254);
            return m;
        }

        static void Flower(Model m,Vector3 foot,float h,float angle,int color)
        {
            var top=foot+Vector3.up*h+Radial(angle)*.042f;
            var width=Radial(angle+1.57f)*.009f;
            m.Face(foot-width,foot+width,top+width,top-width,Blade|0x648033);
            for(int k=0;k<5;k++)
            {
                float a=angle+1.25664f*k;
                var p=top+Radial(a)*.066f+Vector3.up*.025f;
                var w=Radial(a+1.57f)*.028f;
                m.Face(top-w*.24f,top+w*.24f,p+w,p-w,Blade|color);
            }
            m.Face(top+P(-.027f,.017f,0),top+P(0,.017f,.027f),top+P(.027f,.017f,0),
                top+P(0,.017f,-.027f),Blade|0xF99E14);
        }

        public const int Columns=5, Rows=6;
        public static Model Meadow(int column,int row,Lumen.Simulation.ValleyLayout map)
        {
            var m=new Model();
            var rng=new System.Random(2471+column+row*Columns);
            float R(float a,float b)=>Range(rng,a,b);
            float originX=column*15-37.5f,originZ=row*16.5f-22.5f-map.Offset*3;
            for(int n=0;n<(map.Key==0 || Mathf.Abs(originZ-27)<90?1170:230);n++)
            {
                float x=originX+R(0,15),z=originZ+R(0,16.5f);
                if(Mathf.Abs(z-27)<4.88f) continue;
                float field=Mathf.PerlinNoise(x*.23f+28,z*.23f+18);
                if(R(0,.76f)>field+.08f) continue;
                float h=R(.089f,.37f)*(.55f+field);
                var foot=P(x,RiverLandscape.Height(x,z,map)-.042f,z);
                int blades=rng.Next(3,6);
                for(int j=0;j<blades;j++)
                {
                    float angle=R(0,6.283f);
                    var lean=Radial(angle);
                    var a=foot+lean*R(.01f,.098f);
                    var w=Radial(angle+1.57f)*R(.012f,.032f);
                    var tip=a+lean*R(.03f,.147f)+Vector3.up*h*R(.62f,1.05f);
                    m.Face(a-w,a+w,tip,tip,Blade|Grass[rng.Next(Grass.Length)]);
                }
                if(n%14==0 && field>.41f)
                    Flower(m,foot,Mathf.Min(.4f,h+.094f),n,Flowers[(int)(Mathf.PerlinNoise(x*.12f+4,z*.12f+8)*12)%4]);
            }
            return m;
        }
    }
}
