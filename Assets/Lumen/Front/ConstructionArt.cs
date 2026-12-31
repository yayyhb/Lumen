using UnityEngine;
using Lumen.Simulation;
using Model=Lumen.Space.OrbitMesh;
using static Lumen.ValleyView;
using static Lumen.FrontArt;

namespace Lumen
{
    internal static class ConstructionArt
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

        internal static Model Bundle(BuildingKind kind)
        {
            var m=new Model();
            for(int s=-1;s<=1;s+=2)
            {
                Beam(m,P(-.1f*s,0,-.46f),P(-.1f*s,0,.46f),.094f,Timber,true);
                Beam(m,P(-.2f,.09f,s*.25f),P(.2f,.09f,s*.25f),.024f,Rope);
            }
            m.Drum(0,.09f,-.12f,.117f,.084f,.12f,0x899391,7);
            if(kind==BuildingKind.Home) m.Drum(0,.09f,.12f,.089f,.059f,.17f,0xAF6537,8);
            else
            {
                m.Drum(0,.09f,.12f,.117f,.084f,.12f,0x758481,7);
                Beam(m,P(-.14f,.15f,-.46f),P(-.14f,.15f,.46f),.073f,Timber,true);
                if(kind==BuildingKind.Workshop || kind==BuildingKind.CivilOutpost) return m;
                m.Drum(0,.19f,0,.1f,.075f,.13f,0x929B98,6);
            }
            Beam(m,P(.14f,.10f,-.29f),P(.14f,.12f,.29f),.024f,Bark);
            m.Box(.14f,.12f,.21f,.14f,.105f,.066f,0x6E7C82);
            return m;
        }

        // Repeat the entrance symbol on the front corner stake until the roof is complete.
        static void Marker(Model m,BuildingKind kind,int team)
        {
            const float x=-1.23f,z=-1.21f;
            m.Drum(x,.62f,z,.045f,.04f,.59f,Bark,7);
            m.Box(x,1.08f,z,.5f,.5f,.108f,team,45);
            for(int s=-1;s<=1;s+=2) m.Box(x,1.08f+.245f*s,z,.55f,.038f,.125f,Timber,45);
            void Mark(float offset,float y,float w,float h,float roll)
            {
                m.Box(x-.05f+offset*.707f,y,z-.05f-offset*.707f,w,h,.032f,Cream,45,roll);
            }
            if(kind==BuildingKind.Workshop)
            {
                Mark(-.025f,1.045f,.05f,.29f,-32);
                Mark(.055f,1.173f,.24f,.09f,-32);
            }
            else if(kind==BuildingKind.CivilOutpost)
            {
                Mark(-.10f,1.08f,.043f,.36f,0);
                Mark(.023f,1.165f,.215f,.147f,0);
            }
            else if(kind==BuildingKind.Barracks || kind==BuildingKind.MilitaryOutpost)
            {
                Mark(0,1.08f,.055f,.39f,-44);
                Mark(0,1.08f,.055f,.39f,44);
                if(kind==BuildingKind.MilitaryOutpost) Mark(0,1.08f,.035f,.37f,0);
            }
            else for(int s=-1;s<=1;s+=2) Mark(s*.082f,1.08f,.25f,.065f,-s*40);
        }

        // The posts, lintel and ridge line up with the completed building.
        internal static Model Site(BuildingKind kind,int stage,int team)
        {
            var m=new Model();
            Oval(m,0,.026f,0,1.73f,1.7f,0x966742);
            Marker(m,kind,team);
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
                if(stage<2 || kind==BuildingKind.CivilOutpost || kind==BuildingKind.MilitaryOutpost) continue;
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
            if((kind==BuildingKind.CivilOutpost || kind==BuildingKind.MilitaryOutpost) && stage>=2)
            {
                Tower(m,kind,stage,team);
                return m;
            }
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
                    if(kind==BuildingKind.Home || i<5)
                        Beam(m,P(s*1.07f,y,-1),P(s*1.07f,y,1),.093f,wood,true);
                    if(kind==BuildingKind.Home) Beam(m,P(s*.51f,y,-1),P(s,y,-1),.093f,wood,true);
                }
            }
            if(kind==BuildingKind.Workshop)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    m.Box(.72f*s,.56f,-.66f,.18f,.64f,.65f,Bark);
                    m.Box(0,.93f,-.66f+.18f*s,1.94f,.13f,.34f,Timber);
                }
                m.Box(0,.45f,-.66f,1.6f,.14f,.12f,Bark);
            }
            if(kind==BuildingKind.Barracks) Rack(m);
            Roof(m);
            return m;
        }

        // The same footings and braced supports stay under the finished lookout.
        internal static void Tower(Model m,BuildingKind kind,int stage,int team)
        {
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*1.06f;
                for(int end=-1;end<=1;end+=2)
                {
                    if(stage==4) m.Drum(x,-.2f,end,.24f,.2f,.41f,0x80766C,7);
                    m.Drum(x,.12f,end,.137f,.109f,1.83f,Bark,8);
                    Beam(m,P(x,.28f,end*.96f),P(x,1.74f,-end*.96f),.063f,Timber,true);
                    for(int i=0;i<3;i++) m.Drum(x,1.53f+i*.052f,end,.132f,.132f,.036f,Rope,8);
                }
                Beam(m,P(-1.25f,1.8f,s),P(1.25f,1.8f,s),.112f,Bark,true);
                Beam(m,P(x,1.8f,-1.23f),P(x,1.8f,1.23f),.1f,Timber,true);
                if(stage!=3) continue;
                Beam(m,P(s*.30f,.02f,-1.16f),P(s*.30f,2,-1.16f),.052f,Bark);
                for(int end=-1;end<=1;end+=2)
                    m.Drum(x,1.9f,end,.114f,.098f,2.1f,Bark);
                for(int i=0;i<3;i++)
                    Beam(m,P(x,2.16f+i*.18f,-1),P(x,2.16f+i*.18f,1),.093f,Timber,true);
                Beam(m,P(-1.26f,3.91f,s),P(1.26f,3.91f,s),.085f,Bark,true);
            }
            if(stage==3)
            {
                for(int i=0;i<9;i++) m.Box(-1.04f+.26f*i,1.965f,0,.251f,.18f,2.37f,i%2==0?Timber:0xB37748);
                for(int i=0;i<6;i++) m.Box(0,.27f+i*.29f,-1.16f,.66f,.082f,.112f,Timber);
            }
            if(stage<3) return;
            // Pennant on the civilian lookout, bound shields on the guard tower.
            if(kind==BuildingKind.CivilOutpost)
            {
                m.Drum(-1.22f,1.76f,-1.15f,.048f,.044f,1.86f,Bark);
                m.Box(-1.60f,3.29f,-1.15f,.76f,.48f,.053f,team);
                m.Box(-1.92f,3.29f,-1.15f,.09f,.48f,.058f,Gold);
            }
            else for(int s=-1;s<=1;s+=2)
            {
                float x=s*.78f;
                Beam(m,P(x,2.29f,-1.07f),P(x,2.29f,-1.19f),.36f,Bark);
                Beam(m,P(x,2.29f,-1.19f),P(x,2.29f,-1.22f),.315f,team);
                Beam(m,P(x,2.29f,-1.22f),P(x,2.29f,-1.30f),.11f,Gold);
            }
        }

        internal static void Rack(Model m)
        {
            for(int s=-1;s<=1;s+=2)
            {
                m.Drum(s*.6f,.24f,-.86f,.071f,.066f,1.12f,Bark,7);
                for(int i=0;i<3;i++) m.Drum(s*.6f,1.02f+i*.052f,-.86f,.083f,.083f,.044f,Rope,7);
            }
            for(int i=0;i<2;i++) m.Box(0,.53f+i*.54f,-.91f,1.62f,.12f,.12f,Timber);
        }

        static void Roof(Model m)
        {
            Beam(m,P(0,3.05f,-1.48f),P(0,3.05f,1.48f),.107f,Bark,true);
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=-2;i<=2;i++)
                    Beam(m,P(0,3.05f,i*.63f),P(s*1.51f,1.86f,i*.63f),.074f,Bark,true);
                for(int i=0;i<3;i++)
                    m.Box(s*(.19f+i*.38f),2.95f-i*.3f,.64f,.52f,.14f,1.48f,0xE4A64A,0,-s*39);
            }
        }
    }
}
