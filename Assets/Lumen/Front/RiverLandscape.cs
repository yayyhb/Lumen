using UnityEngine;
using Lumen.Simulation;
using Model=Lumen.Space.OrbitMesh;
using static Lumen.FrontArt;
using static Lumen.ValleyView;

namespace Lumen
{
    internal static class RiverLandscape
    {
        const float River=27;
        internal static readonly int[] Willows={-35,-18,-9,7,17,32};
        static readonly int[] Wood={0xA46B3A,0xC1874D,0xB17940,0xCB9759};
        const int Water=0x04000000, Sky=0x05000000, Ridge=0x06000000, Beach=0x07000000;

        // Continuous silhouettes in three depth bands leave open sight lines over the river.
        static void Mountains(Model m,ValleyLayout map)
        {
            for(int layer=0;layer<3;layer++)
            {
                const int count=128;
                Vector3 Point(int k,int level)
                {
                    float a=2*Mathf.PI*(k%count)/(float)count;
                    float t=a+layer*2.35f;
                    float fold=.55f*Mathf.Sin(7*t)+.23f*Mathf.Cos(13*t)+.21f*Mathf.Sin(27*t);
                    float radius=61+layer*18+6*fold+level*5;
                    float peak=(9+layer*10)*(1+.57f*fold)+3*Mathf.Cos(4*a);
                    float height=level==0?-5:level==1?peak*.55f:level==2?peak*(.82f+.096f*Mathf.Sin(31*t)):peak;
                    return P(radius*Mathf.Cos(a),height,River+radius*(map.Key==0?1.14f:7f)*Mathf.Sin(a));
                }
                for(int k=0;k<count;k++)
                for(int level=0;level<3;level++)
                {
                    var a=Point(k,level); var b=Point(k+1,level);
                    var c=Point(k+1,level+1); var d=Point(k,level+1);
                    int color=layer==0?0x376754:layer==1?0x447275:0x567588;
                    if(layer==2 && level==2 && (c.y+d.y)>64) color=0xE2E9D9;
                    m.Face(a,b,c,c,Ridge|color);
                    m.Face(a,c,d,d,Ridge|color);
                }
            }
        }

        static void Forest(Model m,ValleyLayout map)
        {
            var rng=new System.Random(445+map.Key);
            float R(float min,float max)=>min+(float)rng.NextDouble()*(max-min);
            for(int n=0;n<(map.Key==0?95:340);n++)
            {
                float a=n*2.4f;
                float px=R(42,59)*Mathf.Cos(a),pz=River+R(54,69)*Mathf.Sin(a);
                if(map.Key!=0) { px=(n%2==0?1:-1)*R(45,58); pz=River+R(-370,370); }
                for(int k=0;k<8;k++)
                {
                    float x=px+R(-6,6),z=pz+R(-6,6);
                    if(Mathf.Abs(x)<38.65f && Mathf.Abs(z-River)<50.6f || Mathf.Abs(z-River)<5.5f) continue;
                    float y=Height(x,z,map),h=R(4,11);
                    if(!map.Highland && k%3==0) RiverFlora.Tree(m,P(x,y,z),h,n*8+k,false,true);
                    else Pine(m,x,z,h,y);
                }
            }
        }

        // Flat building pads alternate with gentle slopes. Match the two triangles of each tile.
        static float Node(float x,float z,ValleyLayout map)
        {
            float Plateau(float v)=>Mathf.Abs(v%3)==1.5f?Mathf.Floor(v/6)*6+3:v;
            x=Plateau(x);
            z=Plateau(z+21)-21;
            float valley=Mathf.Clamp01((Mathf.Abs(z-River)-8)/22);
            z+=map.Key%997;
            if(map.Highland)
                return valley*(3.25f+1.6f*Mathf.Sin(x*.084f+z*.072f)+1.2f*Mathf.Cos(z*.104f-x*.091f));
            return valley*(1.15f+.77f*Mathf.Sin(x*.116f+z*.068f)+.60f*Mathf.Cos(z*.176f-x*.094f));
        }

        public static float Height(float x,float z,ValleyLayout map)
        {
            float a=Mathf.Floor(x/1.5f)*1.5f,b=Mathf.Floor(z/1.5f)*1.5f;
            float u=(x-a)/1.5f,v=(z-b)/1.5f;
            return (1-Mathf.Max(u,v))*Node(a,b,map)+Mathf.Min(u,v)*Node(a+1.5f,b+1.5f,map)+
                Mathf.Abs(u-v)*(u>v?Node(a+1.5f,b,map):Node(a,b+1.5f,map));
        }

        public static Vector3 OnGround(Vector3 p,ValleyLayout map)=>P(p.x,Height(p.x,p.z,map),p.z);

        public static Model Create(ValleyLayout map)
        {
            var m=new Model();
            var rng=new System.Random(614+map.Key);
            float R(float min,float max)=>min+(float)rng.NextDouble()*(max-min);
            m.Globe(0,0,0,194,new[]{Sky,Sky,Sky,Sky,Sky,Sky,Sky,Sky},48);
            Mountains(m,map);
            Forest(m,map);
            if(map.Highland)
            {
                Vector3 Slope(float x,float z)=>P(x,Node(x,z,map)-.02f,z);
                for(float z=-342;z<396;z+=1.5f)
                for(float x=-69;x<69;x+=1.5f)
                    m.Face(Slope(x,z),Slope(x,z+1.5f),Slope(x+1.5f,z+1.5f),Slope(x+1.5f,z),
                        Mathf.Abs(z-River)<6?0x02998974:0x028C995E);
                for(int k=-21;k<=21;k++)
                {
                    if(map.Bridge(k+12)) continue;
                    float h=R(5,11);
                    for(int j=-1;j<=1;j++)
                    {
                        float peak=h-R(0,3)*Mathf.Abs(j);
                        m.Drum(3*k,-.25f,River+j*3,1.87f,1.38f,peak,0x776E67,7);
                        m.Drum(3*k,peak-.27f,River+j*3,1.4f,.55f,R(.5f,2),0xACA597,7);
                    }
                }
                return m;
            }
            for(int side=-1;side<=1;side+=2)
            {
                float bank=River+side*4.5f;
                // Leave a clear sight line over the three fishing spots on each bank.
                float FishGap(float x)=>Mathf.Abs(x-side*9-24*Mathf.Round((x-side*9)/24));
                Vector3 Ground(float x,float z)=>P(x,Node(x,z,map)-.02f,z);
                for(int row=0;row<(map.Key==0?50:244);row++)
                for(float x=-69;x<69;x+=1.5f)
                {
                    float z=bank+1.5f*(side<0?-row-1:row);
                    m.Face(Ground(x,z),Ground(x,z+1.5f),Ground(x+1.5f,z+1.5f),Ground(x+1.5f,z),
                        side<0?0x0297B454:0x0291AD65);
                }
                // The sloped gravel shelf stays on the water side of the movement boundary.
                for(int k=-138;k<138;k++)
                {
                    Vector3 Edge(int index)
                    {
                        float x=index*.5f;
                        float width=.7f+.27f*Mathf.Sin(x*.83f+map.Key%79)+.21f*Mathf.Cos(x*2.64f);
                        return P(x,-.64f,bank-side*width);
                    }
                    m.Face(P(k*.5f,-.021f,bank),P((k+1)*.5f,-.021f,bank),Edge(k+1),Edge(k),Beach|0xB49E73);
                }
                foreach(int pos in Willows)
                {
                    float x=pos+side*1.07f;
                    if(FishGap(x)<3.15f) x+=side*4.7f;
                    RiverFlora.Tree(m,P(x,-.42f,bank-side*.51f),R(5.3f,7.3f),rng.Next(1000),true);
                    for(int n=0;n<6;n++)
                    {
                        float dx=R(-1.36f,1.36f);
                        RiverFlora.Clump(m,P(x+dx,-.16f,bank-side*.39f),R(.36f,.7f),R(.36f,.79f),0x03578543);
                    }
                }
                for(int i=0;i<235;i++)
                {
                    float x=R(-58,58),z=bank-side*R(.12f,1.34f);
                    if(Mathf.Abs(x-24*Mathf.Round(x/24))<1.85f || FishGap(x)<2.05f) continue;
                    float h=R(.075f,.53f);
                    RiverFlora.Clump(m,P(x,-.38f,z),h*1.29f,h,i%2==0?0x7C8580:0xB4AA94,6);
                    if(i%4==0)
                        for(int j=0;j<9;j++)
                        {
                            float dx=R(-.26f,.26f),t=R(.43f,1.37f);
                            var root=P(x+dx,-.48f,z+R(-.22f,.22f));
                            var tip=root+P(.8f*dx,t,.07f);
                            Beam(m,root,tip,.015f,0x87933F);
                            if(j%3==0) m.Drum(tip.x,tip.y-.15f,tip.z,.041f,.029f,.19f,0x7E4427,5);
                            var leaf=tip+P(dx*.73f,-.13f,-.11f);
                            m.Face(root-P(.046f,0,0),root+P(.046f,0,0),leaf,leaf,0x037BA344);
                        }
                }
            }
            m.Face(P(-80,-.445f,River-5),P(-80,-.445f,River+5),P(80,-.445f,River+5),
                P(80,-.445f,River-5),Water|0x348C9D);
            int[] paints={0xC15336,0xD49328,0x207A83};
            for(int i=0;i<3;i++) Crossing(m,3*(map.Crossing(i)-12),i,paints[i]);
            return m;
        }

        static void Crossing(Model m,float x,int index,int paint)
        {
            for(int i=-1;i<=1;i++) m.Box(x+i*1.12f,-.21f,River,.22f,.28f,9.7f,0x583926);
            for(int i=-13;i<=13;i++)
                m.Box(x,-.064f,River+.35f*i,3.04f+.07f*(i%3),.15f,.34f,Wood[(i+13)%4]);
            for(int side=-1;side<=1;side+=2)
            {
                float a=x+side*1.38f;
                for(int j=-3;j<=3;j++)
                {
                    float z=River+j*1.5f;
                    bool end=Mathf.Abs(j)==3;
                    float h=end?2.36f:1.04f;
                    m.Drum(a,-.88f,z,.151f,.111f,h+.88f,0x73432B,8);
                    m.Drum(a,h-.25f,z,.125f,.125f,.18f,paint,8);
                    for(int i=0;i<3;i++) m.Drum(a,.77f+.055f*i,z,.149f,.149f,.037f,0xE1C28C,8);
                    if(end)
                    {
                        m.Drum(a,h,z,.112f,0,.21f,0xE6BB73,8);
                        m.Box(a+side*.34f,1.77f,z,.66f,.78f,.06f,paint);
                        for(int k=0;k<=index;k++)
                            m.Box(a+side*(.34f+(k-index*.5f)*.16f),1.77f,z,.074f,.39f,.075f,Cream);
                    }
                    if(j==3) continue;
                    Beam(m,P(a,.88f,z),P(a,.79f,z+.75f),.046f,0xC79C61);
                    Beam(m,P(a,.79f,z+.75f),P(a,.88f,z+1.5f),.046f,0xC79C61);
                    Beam(m,P(a,.22f,z),P(a,.22f,z+1.5f),.064f,0x7F5236);
                }
            }
        }
    }
}
