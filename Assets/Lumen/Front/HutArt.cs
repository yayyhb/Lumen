using UnityEngine;
using Model=Lumen.Space.OrbitMesh;
using static Lumen.ValleyView;
using static Lumen.FrontArt;

namespace Lumen
{
    internal static class HutArt
    {
        const int Bark=0x613923,Timber=0xA56233,Rope=0xE2B36A;

        internal static Model Mallet()
        {
            var m=new Model();
            m.Drum(0,-.055f,0,.026f,.022f,.56f,Timber);
            Beam(m,P(0,.444f,-.135f),P(0,.444f,.135f),.085f,Bark,true);
            for(int i=-1;i<=1;i++)
                Beam(m,P(0,.444f,i*.025f-.01f),P(0,.444f,i*.025f+.01f),.088f,Rope);
            return m;
        }

        internal static Model Bundle()
        {
            var m=new Model();
            for(int s=-1;s<=1;s+=2)
            {
                Beam(m,P(-.1f*s,0,-.46f),P(-.1f*s,0,.46f),.094f,Timber,true);
                Beam(m,P(-.2f,.09f,s*.25f),P(.2f,.09f,s*.25f),.024f,Rope);
            }
            m.Drum(0,.09f,-.12f,.117f,.084f,.12f,0x899391,7);
            m.Drum(0,.09f,.12f,.089f,.059f,.17f,0xAF6537,8);
            Beam(m,P(.14f,.10f,-.29f),P(.14f,.12f,.29f),.024f,Bark);
            m.Box(.14f,.12f,.21f,.14f,.105f,.066f,0x6E7C82);
            return m;
        }

        // The posts, lintel and ridge line up with the completed hut.
        internal static Model Site(int stage,int team)
        {
            var m=new Model();
            Oval(m,0,.026f,0,1.73f,1.7f,0x966742);
            for(int side=-1;side<=1;side+=2)
            {
                for(int end=-1;end<=1;end+=2)
                {
                    float x=1.23f*side,z=end*1.21f;
                    m.Drum(x,-.15f,z,.057f,.044f,.82f,Bark,7);
                    m.Drum(x,.51f,z,.06f,.06f,.11f,team,7);
                    for(int i=0;i<2;i++) m.Drum(x,.41f+i*.042f,z,.06f,.06f,.028f,Rope,7);
                    if(stage>0) m.Drum(side*1.04f,-.2f,end,.24f,.2f,.41f,0x80766C,7);
                }
                Beam(m,P(1.23f*side,.44f,-1.21f),P(1.23f*side,.44f,1.21f),.015f,Rope);
                if(stage==0) Beam(m,P(-1.23f,.44f,1.21f*side),P(1.23f,.44f,1.21f*side),.015f,Rope);
                if(stage<2) continue;
                for(int end=-1;end<=1;end+=2)
                {
                    float x=side*1.06f;
                    m.Drum(x,.1f,end,.118f,.098f,2.1f,Bark);
                    Beam(m,P(x,1.43f,end),P(.47f*side,2.03f,end),.06f,Timber);
                    for(int i=0;i<3;i++) m.Drum(x,1.86f+i*.04f,end,.116f,.116f,.024f,Rope);
                }
                Beam(m,P(side*1.06f,2.04f,-1.28f),P(side*1.06f,2.04f,1.28f),.097f,Bark,true);
                Beam(m,P(-1.21f,2.12f,side),P(1.21f,2.12f,side),.1f,Timber,true);
            }
            if(stage==0) return m;
            for(int i=0;i<9;i++)
                m.Box(-1.04f+.26f*i,.18f,0,.251f,.14f,2.37f,i%2==0?Timber:0xB37748);
            if(stage<3)
            {
                for(int i=0;i<4;i++)
                    Beam(m,P(-.92f,.38f,-.55f+i*.29f),P(.9f,.38f,-.55f+i*.29f),.132f,Bark,true);
                for(int i=-1;i<=1;i+=2)
                    Beam(m,P(.68f*i,.53f,-.68f),P(.68f*i,.53f,.47f),.021f,Rope);
                return m;
            }
            for(int i=0;i<9;i++)
            {
                float y=.32f+i*.18f;
                int wood=i%2==0?Timber:0x8B522F;
                Beam(m,P(-1,y,1),P(1,y,1),.093f,wood);
                for(int s=-1;s<=1;s+=2)
                {
                    Beam(m,P(s*1.07f,y,-1),P(s*1.07f,y,1),.093f,wood,true);
                    Beam(m,P(s*.51f,y,-1),P(s,y,-1),.093f,wood,true);
                }
            }
            Beam(m,P(0,3.05f,-1.48f),P(0,3.05f,1.48f),.107f,Bark,true);
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=-2;i<=2;i++)
                    Beam(m,P(0,3.05f,i*.63f),P(s*1.51f,1.86f,i*.63f),.074f,Bark,true);
                for(int i=0;i<3;i++)
                    m.Box(s*(.19f+i*.38f),2.95f-i*.3f,.64f,.52f,.14f,1.48f,0xE4A64A,0,-s*39);
            }
            return m;
        }
    }
}
