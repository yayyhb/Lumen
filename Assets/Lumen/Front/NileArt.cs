using UnityEngine;
using Model=Lumen.Space.OrbitMesh;
using static Lumen.FrontArt;
using static Lumen.ValleyView;

namespace Lumen
{
    internal static class NileArt
    {
        public static void Palm(Model m,float x,float z,float h)
        {
            var crown=P(x+.22f,h,z);
            for(int j=0;j<10;j++)
            {
                var a=P(x+.022f*j,h*j/10,z);
                Beam(m,a,a+P(.022f,h/10+.04f,0),.18f-j*.005f,j%2==0?0x965A37:0xAA7244);
            }
            for(int i=0;i<14;i++)
            {
                float a=i*2.39f,reach=h*(.34f+.06f*(i%3));
                var axis=P(Mathf.Sin(a),0,Mathf.Cos(a));
                var side=Vector3.Cross(axis,Vector3.up)*reach*.15f;
                var mid=crown+axis*reach*.52f+Vector3.up*(i%2==0?.62f:.21f);
                var tip=crown+axis*reach+Vector3.up*(i%2==0?.25f:-.67f);
                m.Face(crown,mid-side,tip,mid,i%3==0?0x44784D:0x739449);
                m.Face(crown,mid,tip,mid+side,i%3==0?0x83AC56:0x366954);
            }
            for(int i=0;i<4;i++) Bush(m,x+.19f+.15f*Mathf.Cos(i*1.6f),h-.29f,z+.14f*Mathf.Sin(i*1.6f),.17f,0xBD7339);
        }

        public static Model Landscape()
        {
            var m=new Model();
            var rng=new System.Random(306);
            float R(float min,float max)=>min+(float)rng.NextDouble()*(max-min);
            m.Globe(0,0,0,185,new[]{Cream,Cream,Cream,Cream,Cream,Cream},38);
            m.Box(0,-.7f,0,74,1.38f,45,0xDDB471);
            m.Box(0,-.85f,0,164,1,146,0x2897AB);
            for(int i=0;i<48;i++)
            {
                float a=i*2.39f,x=Mathf.Cos(a)*61,z=Mathf.Sin(a)*51,r=R(5,14),h=R(4,17);
                m.Drum(x,-2,z,r,r*.79f,h,0xBE774C,8);
                m.Drum(x,h-2,z,r*.79f,r*.63f,1.7f,0xE2A35D,8);
                m.Drum(x,h-.3f,z,r*.63f,r*.58f,.39f,0xFBD589,8);
            }
            for(int i=-12;i<=12;i+=2) m.Box(i*3,-.03f,0,1.57f,.06f,44,0xF1CC8C);
            for(int i=-6;i<=6;i+=2) m.Box(0,-.025f,i*3,74,.06f,1.75f,0xF1CC8C);
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<23;i++)
                {
                    float x=R(-36,36),z=s*R(21.9f,22.4f);
                    if(i%3==1) Palm(m,x,z,R(3,6));
                    else Bush(m,x,-.1f,z,R(.4f,1.15f),0x6B9542);
                }
                for(int j=0;j<290;j++)
                    m.Box(R(-48,48),-.33f,s*R(22.8f,39),R(.25f,2),.016f,.1f,0x82D9D5);
                for(int i=0;i<4;i++)
                {
                    float x=i*18-28,z=s*(26+i%2*4);
                    for(int j=-4;j<=4;j++)
                        m.Box(x+j*.57f,-.2f+.044f*j*j,z,.68f,.44f,1.09f-.042f*j*j,0xAA6138);
                    m.Drum(x,0,z,.057f,.042f,3.8f,0x693623);
                    m.Face(P(x-1.42f,1,z),P(x+1.42f,1,z),P(x+.97f,3.48f,z),P(x-.97f,3.48f,z),Cream);
                    m.Box(x,3.51f,z,2.4f,.08f,.1f,0xA2663B);
                }
            }
            for(int i=0;i<900;i++)
            {
                float x=R(-36,36),z=R(-21,21);
                if(i%7==0 && Mathf.Abs(z)>19) Bush(m,x,-.1f,z,.41f,0x809B4E);
                else Oval(m,x,.014f,z,R(.02f,.16f),.069f,i%2==0?0xAD7447:0xF3DA8D,5);
            }
            return m;
        }
    }
}
