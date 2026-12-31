using UnityEngine;
using Model=Lumen.Space.OrbitMesh;
using static Lumen.ValleyView;
using static Lumen.FrontArt;

namespace Lumen
{
    internal static class VillagerArt
    {
        const int Leather=0x6C4131,Wrap=0xCA9656,Dark=0x382928;
        static int Skin(int v)=>LeaderStudio.Skin[1+v%5];
        static void Ball(Model m,Vector3 center,float size,int color)
        {
            m.Globe(center.x,center.y,center.z,size,new[]{color,color,color,color,color,color},9);
        }

        internal static Model Heart()
        {
            var m=new Model();
            Vector3 Edge(float t)
            {
                float s=Mathf.Sin(t);
                return P(16*s*s*s,13*Mathf.Cos(t)-5*Mathf.Cos(2*t)-2*Mathf.Cos(3*t)-Mathf.Cos(4*t),0)*.013f;
            }
            for(int i=0;i<32;i++)
            {
                var a=Edge(i*Mathf.PI/16);
                var b=Edge((i+1)*Mathf.PI/16);
                var front=P(0,0,-.074f);
                m.Face(front,a,b,front,i>=24?0xFF8894:0xFF3155);
                m.Face(-front,b,a,-front,0xF63650);
            }
            return m;
        }

        // All pieces are authored around their anatomical joint, with forward along local +Z.
        internal static Model Torso(int team,int variant)
        {
            var m=new Model();
            int trim=LeaderStudio.Cloth[(variant+2)%5],skin=Skin(variant);
            m.Drum(0,-.16f,0,.269f,.196f,.37f,team);
            m.Drum(0,-.15f,0,.272f,.267f,.041f,trim);
            m.Drum(0,-.095f,0,.26f,.257f,.012f,Cream);
            for(int n=0;n<20;n++)
            {
                float a=n*Mathf.PI/10;
                m.Box(.27f*Mathf.Sin(a),-.13f,.27f*Mathf.Cos(a),.04f,.04f,.012f,
                    n%2==0?Cream:Gold,n*18,45);
            }
            for(int j=0;j<4;j++)
                Ball(m,P(0,.24f+j*.043f,.213f+j*.007f),.014f,Wrap);
            m.Drum(0,.17f,0,.194f,.252f,.34f,team);
            m.Drum(0,.47f,0,.26f,.124f,.126f,team);
            m.Drum(0,.53f,0,.215f,.125f,.084f,trim);
            m.Drum(0,.118f,0,.227f,.212f,.081f,Leather);
            m.Box(.018f,.16f,.22f,.078f,.062f,.022f,Wrap);
            m.Box(-.216f,.103f,.07f,.127f,.174f,.123f,Leather);
            m.Box(-.216f,.142f,.081f,.132f,.041f,.131f,Wrap);
            m.Drum(0,.542f,0,.089f,.091f,.147f,skin);
            for(int s=-1;s<=1;s+=2)
                Beam(m,P(s*.125f,.584f,.121f),P(0,.403f,.236f),.012f,Cream);
            Ball(m,P(0,.401f,.235f),.029f,Gold);
            return m;
        }

        internal static Model Head(int variant)
        {
            var m=new Model();
            int skin=Skin(variant),hair=LeaderStudio.Hair[(variant*3)%5];
            m.Globe(0,.137f,0,.203f,new[]{skin,skin,skin,skin,skin,hair,hair,hair},14);
            m.Globe(0,.171f,-.044f,.2f,new[]{hair,hair,hair,hair,hair,hair},12);
            for(int s=-1;s<=1;s+=2)
            {
                Ball(m,P(s*.193f,.134f,0),.043f,skin);
                Ball(m,P(s*.076f,.158f,.18f),.028f,0xFFF0CC);
                Ball(m,P(s*.076f,.158f,.193f),.021f,Dark);
                for(int n=0;n<3;n++)
                    Ball(m,P(s*(.084f+.013f*n),.117f+.006f*(n%2),.185f-.008f*n),.004f,0x985032);
                Ball(m,P(s*.076f-.005f,.165f,.204f),.006f,Cream);
                Beam(m,P(s*.045f,.205f,.181f),P(s*.106f,.2f,.159f),.009f,hair);
                Beam(m,P(0,.06f,.19f),P(s*.035f,.069f,.189f),.006f,0x844635);
                for(int n=0;n<3;n++)
                    Beam(m,P(s*(.022f+.048f*n),.293f,.098f),P(s*(.058f+.045f*n),
                        .223f+.013f*((variant+n)%3),.172f-.023f*n),.031f,hair);
            }
            Ball(m,P(0,.113f,.2f),.024f,skin);
            m.Drum(0,.232f,0,.20f,.189f,.044f,variant%2==0?Wrap:Cream);
            if(variant%3==0) Ball(m,P(0,.347f,-.071f),.109f,hair);
            if(variant%3==1)
                for(int s=-1;s<=1;s+=2)
                {
                    Beam(m,P(s*.162f,.2f,-.084f),P(s*.185f,-.043f,.074f),.052f,hair);
                    Ball(m,P(s*.185f,-.05f,.074f),.044f,Wrap);
                }
            return m;
        }

        internal static Model Arm(int team,int variant)
        {
            var m=new Model();
            m.Drum(0,-.29f,0,.059f,.077f,.283f,Skin(variant),9);
            Ball(m,Vector3.zero,.087f,team);
            m.Drum(0,-.151f,0,.091f,.084f,.161f,team,9);
            m.Drum(0,-.156f,0,.094f,.092f,.021f,Wrap,9);
            return m;
        }
        internal static Model Forearm(int variant)
        {
            int skin=Skin(variant);
            var m=new Model();
            Ball(m,Vector3.zero,.063f,skin);
            m.Drum(0,-.243f,0,.046f,.064f,.25f,skin,9);
            m.Drum(0,-.218f,0,.054f,.058f,.059f,Leather,9);
            Ball(m,P(0,-.272f,0),.062f,skin);
            return m;
        }
        internal static Model Leg(bool boot)
        {
            var m=new Model();
            if(!boot) m.Drum(0,-.34f,0,.077f,.098f,.35f,0x79543D,9);
            else
            {
                Ball(m,Vector3.zero,.079f,0x79543D);
                m.Drum(0,-.34f,0,.067f,.077f,.34f,Leather,9);
                for(int i=0;i<3;i++) m.Drum(0,-.24f+i*.049f,0,.081f,.08f,.021f,Wrap,9);
                m.Box(0,-.344f,.054f,.155f,.112f,.244f,Leather);
                m.Box(0,-.394f,.054f,.162f,.031f,.249f,Dark);
            }
            return m;
        }
        internal static Model Tool(bool axe)
        {
            var m=new Model();
            Beam(m,P(0,0,-.16f),P(0,0,.44f),.029f,0x976131);
            m.Box(0,.028f,.362f,.119f,axe?.244f:.176f,.117f,0x6D7A7A);
            m.Box(0,axe?.154f:.116f,.362f,.094f,.033f,.129f,0xCAD1CD);
            for(int i=0;i<3;i++) m.Drum(0,-.047f+i*.039f,.362f,.089f,.088f,.024f,Wrap,7);
            return m;
        }
    }
}
