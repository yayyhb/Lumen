using UnityEngine;
using Model=Lumen.Space.OrbitMesh;
using static Lumen.ValleyView;
using static Lumen.FrontArt;

namespace Lumen
{
    internal static class HarvestArt
    {
        const int Wood=0x9D6235,Hide=0x6E422B,Cord=0xE2B373,Flint=0x485961,Facet=0x718389,Edge=0xBDD2CA;
        public static Vector3 Tip(bool axe)=>P(0,axe?.438f:.373f,axe?.256f:.309f);

        // Model origin is the centre of the grip. Shaped stone and rawhide lashings.
        public static Model Tool(bool axe,int skin)
        {
            var m=new Model();
            Beam(m,P(0,-.195f,0),P(0,.29f,0),.033f,Wood,true);
            Beam(m,P(0,.255f,0),P(0,.5f,-.025f),.044f,Wood,true);
            for(int i=0;i<9;i++) m.Drum(0,-.158f+i*.022f,0,.037f,.037f,.019f,i%3==0?Cord:Hide,10);
            // Facets meet along the spine and taper to the cutting edge.
            void Section(float z,float y,float w,float h,float z2,float y2,float w2,float h2,int light,int dark)
            {
                var a=P(0,y+h,z); var b=P(w,y,z); var c=P(0,y-h,z); var d=P(-w,y,z);
                var e=P(0,y2+h2,z2); var f=P(w2,y2,z2); var g=P(0,y2-h2,z2); var k=P(-w2,y2,z2);
                m.Face(a,b,f,e,light); m.Face(b,c,g,f,dark);
                m.Face(c,d,k,g,dark); m.Face(d,a,e,k,light);
            }
            if(axe)
            {
                Section(-.126f,.436f,0,0,-.018f,.436f,.062f,.068f,Facet,Flint);
                Section(-.018f,.436f,.062f,.068f,.174f,.444f,.051f,.099f,Flint,0x354549);
                Section(.174f,.444f,.051f,.099f,.236f,.438f,.019f,.114f,Facet,Flint);
                Section(.236f,.438f,.019f,.114f,.256f,.438f,0,.108f,Edge,Edge);
            }
            else
            {
                Section(-.213f,.381f,0,0,-.104f,.43f,.047f,.051f,Facet,Flint);
                Section(-.104f,.43f,.047f,.051f,.057f,.448f,.058f,.063f,Flint,0x34464A);
                Section(.057f,.448f,.058f,.063f,.218f,.423f,.036f,.039f,Facet,Flint);
                Section(.218f,.423f,.036f,.039f,.309f,.373f,0,0,Edge,Facet);
            }
            for(int i=0;i<4;i++)
            {
                float z=-.07f+i*.029f;
                Beam(m,P(0,.44f,z),P(0,.44f,z+.023f),.079f,i%2==0?Cord:0xBE8749);
            }
            for(int s=-1;s<=1;s+=2)
            {
                Beam(m,P(s*.036f,.296f,0),P(s*.067f,.454f,.061f),.012f,Cord);
                Beam(m,P(s*.036f,.296f,0),P(s*.067f,.454f,-.074f),.012f,Cord);
            }
            for(int i=0;i<3;i++) m.Drum(0,.284f+i*.022f,-.004f,.051f,.051f,.018f,Hide);
            Grip(m,skin);
            return m;
        }

        internal static void Grip(Model m,int skin)
        {
            var tones=new[]{skin,skin,skin,skin};
            m.Globe(.042f,0,-.008f,.066f,tones,12);
            void Finger(Vector3 a,Vector3 b,Vector3 c,float radius)
            {
                Beam(m,a,b,radius,skin);
                m.Globe(b.x,b.y,b.z,radius,tones,8);
                Beam(m,b,c,radius,skin);
                m.Globe(c.x,c.y,c.z,radius,tones,8);
            }
            for(int i=0;i<4;i++)
            {
                float y=-.043f+i*.028f, r=i==0?.014f:.016f;
                var joint=P(-.032f,y,.034f);
                Beam(m,P(.05f,y,.033f),joint,r,skin);
                m.Globe(joint.x,y,joint.z,r,tones,8);
                Finger(joint,P(-.048f,y,-.012f),P(i==0?-.029f:-.012f,y-.004f,-.044f),r);
            }
            Finger(P(.076f,.023f,-.028f),P(.032f,.046f,-.053f),P(-.017f,.018f,-.066f),.021f);
        }

        public static Model Arm(int skin,int cloth)
        {
            var m=new Model();
            Beam(m,Vector3.zero,P(0,0,.74f),.058f,skin);
            Beam(m,P(0,0,.37f),P(0,0,.49f),.065f,Hide);
            Beam(m,P(0,0,.405f),P(0,0,.433f),.068f,Cord);
            Beam(m,P(0,0,.67f),P(0,0,1),.093f,cloth);
            Beam(m,P(0,0,.64f),P(0,0,.707f),.096f,Gold);
            return m;
        }

        public static Model Chip(bool axe)
        {
            var m=new Model();
            if(axe) m.Box(0,0,0,.033f,.017f,.125f,0xFBD283);
            else RiverFlora.Clump(m,Vector3.zero,.044f,.054f,0xC4CCC6,5);
            return m;
        }
    }
}
