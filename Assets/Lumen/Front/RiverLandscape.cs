using UnityEngine;
using Model=Lumen.Space.OrbitMesh;
using static Lumen.FrontArt;
using static Lumen.ValleyView;

namespace Lumen
{
    internal static class RiverLandscape
    {
        const float River=27;
        static readonly int[] Wood={0xA46B3A,0xC1874D,0xB17940,0xCB9759};
        // The high byte marks blades (1) or soil (2) for the footpath shader.
        static readonly int[] Greens={0x0156834B,0x01769749,0x01A3B958,0x01C8CA65};

        // Flat building pads alternate with gentle slopes. Match the two triangles of each tile.
        static float Node(float x,float z)
        {
            float Plateau(float v)=>Mathf.Abs(v%3)==1.5f?Mathf.Floor(v/6)*6+3:v;
            x=Plateau(x);
            z=Plateau(z+21)-21;
            float valley=Mathf.Clamp01((Mathf.Abs(z-River)-8)/22);
            return valley*(1.15f+.77f*Mathf.Sin(x*.116f+z*.068f)+.60f*Mathf.Cos(z*.176f-x*.094f));
        }

        public static float Height(float x,float z)
        {
            float a=Mathf.Floor(x/1.5f)*1.5f,b=Mathf.Floor(z/1.5f)*1.5f;
            float u=(x-a)/1.5f,v=(z-b)/1.5f;
            return (1-Mathf.Max(u,v))*Node(a,b)+Mathf.Min(u,v)*Node(a+1.5f,b+1.5f)+
                Mathf.Abs(u-v)*(u>v?Node(a+1.5f,b):Node(a,b+1.5f));
        }

        public static Vector3 OnGround(Vector3 p)=>P(p.x,Height(p.x,p.z),p.z);

        public static Model Create()
        {
            var m=new Model();
            var rng=new System.Random(614);
            float R(float min,float max)=>min+(float)rng.NextDouble()*(max-min);
            m.Globe(0,0,River,142,new[]{Cream,Cream,Cream,Cream,Cream,Cream},36);
            for(int side=-1;side<=1;side+=2)
            {
                float bank=River+side*4.5f;
                Vector3 Ground(float x,float z)=>P(x,Node(x,z)-.02f,z);
                for(int row=0;row<50;row++)
                for(float x=-69;x<69;x+=1.5f)
                {
                    float z=bank+1.5f*(side<0?-row-1:row);
                    m.Face(Ground(x,z),Ground(x,z+1.5f),Ground(x+1.5f,z+1.5f),Ground(x+1.5f,z),
                        side<0?0x0297B454:0x0291AD65);
                }
                m.Box(0,-.17f,bank+side*.37f,120,.31f,1.3f,0xD6B775);
                for(int i=0;i<140;i++)
                {
                    float x=R(-51,51),z=bank-side*R(.12f,.73f);
                    if(Mathf.Abs(x-24*Mathf.Round(x/24))<1.85f) continue;
                    float h=R(.13f,.61f);
                    m.Drum(x,-.64f,z,h*1.36f,h*.62f,h,i%2==0?0x878F80:0xB7AC87,7);
                    if(i%3==0)
                        for(int j=0;j<5;j++)
                        {
                            float dx=R(-.26f,.26f),t=R(.41f,1.27f);
                            Beam(m,P(x+dx,-.38f,z),P(x+1.6f*dx,t-.38f,z),.022f,0x718743);
                            if(j%2==0) m.Drum(x+dx*1.6f,t-.41f,z,.046f,.031f,.22f,0x8B492D,6);
                        }
                }
            }
            m.Box(0,-.8f,River,150,.7f,11,0x348C9D);
            for(int i=0;i<640;i++)
            {
                float x=R(-54,54),z=R(-4.4f,4.4f);
                Oval(m,x,-.445f+i*.000035f,River+z,R(.18f,1.9f),R(.04f,.26f),
                    Mathf.Abs(z)>3.4f?0x75C6AF:i%3==0?0x449FA7:0x327F98,6);
                if(i%3==0) m.Box(x,-.408f,River+z,R(.12f,1.04f),.009f,.039f,0xB6EEDE,R(-8,8));
            }
            for(int i=0;i<15000;i++)
            {
                float x=R(-37.4f,37.4f),z=R(-22.4f,76.4f);
                if(Mathf.Abs(z-River)<4.5f) continue;
                float h=R(.085f,.36f),y=Height(x,z);
                for(int j=-1;j<2;j++)
                {
                    var a=P(x+.071f*j,y-.024f,z);
                    var b=a+P(j*.11f,h,.049f);
                    m.Face(a-P(.033f,0,.03f),a+P(.033f,0,.03f),b,b,Greens[(i+j+1)%4]);
                }
                if(i%19==0) m.Drum(x,y+h*.78f,z,.034f,.084f,.064f,i%4==0?0x01FFF0CB:0x01F9BC31,5);
            }
            for(int i=0;i<74;i++)
            {
                float a=i*2.39f, x=Mathf.Cos(a)*58, z=River+Mathf.Sin(a)*77;
                float r=R(7,15),h=R(13,36);
                m.Drum(x,-3,z,r,r*.18f,h,i%2==0?0x386864:0x547981,7);
                m.Drum(x,h-3,z,r*.18f,.05f,h*.2f,h>24?Cream:0x78966D,7);
            }
            for(int i=0;i<460;i++)
            {
                float x=R(-52,52),z=R(-37,91);
                if(Mathf.Abs(x)<39 && Mathf.Abs(z-River)<51 || Mathf.Abs(z-River)<5) continue;
                Pine(m,x,z,R(3,10),Height(x,z));
            }
            int[] paints={0xC15336,0xD49328,0x207A83};
            for(int i=0;i<3;i++) Crossing(m,24*(i-1),i,paints[i]);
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
