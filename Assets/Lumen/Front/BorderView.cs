using System.Collections.Generic;
using UnityEngine;
using Lumen.Simulation;
using Model=Lumen.Space.OrbitMesh;
using static Lumen.FrontArt;
using static Lumen.Simulation.ZoneSimulation;

namespace Lumen
{
    public sealed partial class FrontView
    {
        readonly List<Transform> stones=new List<Transform>();
        public bool HighlightBorders;
        public int MarkedCell=-1;
        static Model BoundaryStone(bool own,bool highlight,bool plan)
        {
            var m=new Model();
            int color=plan?0xFFBD43:own?0x178D86:0xC34932;
            m.Drum(0,-.08f,0,.26f,.19f,.64f,0x948A78,7);
            m.Drum(0,.52f,0,.215f,.21f,.18f,color,7);
            m.Drum(0,.7f,0,.21f,.08f,.1f,0xD5C9AE,7);
            // A forked river and a crossbar distinguish the crests without relying on colour.
            foreach(int sign in new[]{-1,1})
            {
                float z=sign*.205f;
                m.Box(0,.38f,z,.30f,.29f,.055f,color);
                m.Box(0,.36f,z,.045f,.19f,.074f,0xFFF0CB);
                if(own)
                    foreach(int arm in new[]{-1,1})
                        ValleyView.Beam(m,P(0,.39f,z*1.2f),P(arm*.09f,.48f,z*1.2f),.022f,0xFFF0CB);
                else m.Box(0,.42f,z,.21f,.045f,.075f,0xFFF0CB);
            }
            if(highlight) m.Box(0,.22f,0,3.02f,.075f,.105f,color);
            if(plan) m.Drum(0,.8f,0,.08f,.06f,1.05f,color,6);
            return m;
        }

        void SyncBorders(bool building)
        {
            var zone=run.Zone;
            int count=0,x=CellX(run.Cell),z=CellZ(run.Cell);
            bool highlight=HighlightBorders || building;
            void Place(Vector3 p,int angle,int key,bool own,bool plan)
            {
                if(count==stones.Count) stones.Add(Shape("Boundary",null,Vector3.zero));
                var stone=stones[count++];
                stone.gameObject.SetActive(true);
                stone.SetPositionAndRotation(RiverLandscape.OnGround(p,zone.Valley),Quaternion.Euler(0,angle,0));
                Change(stone,key,()=>BoundaryStone(own,highlight,plan));
            }
            for(int j=Mathf.Max(0,z-12);j<=Mathf.Min(zone.MapHeight-1,z+12);j++)
            for(int i=0;i<Width;i++)
            {
                int cell=Id(i,j);
                var side=zone.OwnerAt(cell);
                bool own=side==FactionId.Player;
                if(side==FactionId.None || !own && !run.Visible(cell)) continue;
                void Edge(int next,int dx,int dz)
                {
                    if(zone.OwnerAt(next)==side || !own && zone.OwnerAt(next)==FactionId.Player) return;
                    Place(Point(cell)+P(1.5f*dx,0,1.5f*dz),dx==0?0:90,
                        6600+(own?1:0)+(highlight?2:0),own,false);
                }
                Edge(i==0?-1:cell-1,-1,0);
                Edge(i==Width-1?-1:cell+1,1,0);
                Edge(cell-Width,0,-1);
                Edge(cell+Width,0,1);
            }
            int target=zone.PioneerTarget(FactionId.Player);
            if(target<0 && HighlightBorders) target=MarkedCell;
            if(target>=0) Place(Point(target),0,6610,true,true);
            for(int i=count;i<stones.Count;i++) stones[i].gameObject.SetActive(false);
        }
    }

    public sealed partial class ValleyFront
    {
        int FrontierDirection=>new[]{Width,1,-Width,-1}[Mathf.RoundToInt(heading/90)&3];
        void BorderHint(float center)
        {
            int target=Zone.PioneerTarget(Own);
            string hint=T("U   Grenze und Pioniere","U   Borders and pioneers");
            if(target>=0)
            {
                int metres=Mathf.RoundToInt(Vector3.Distance(view.Point(target),FrontView.Feet(World)));
                hint=T("Pionier  ","Pioneer  ")+metres+" m   ·   "+(100*Zone.PioneerWork(Own)/Zone.StoneTicks)+" %"+
                    (World.CanHelpPioneer?T("   E halten","   Hold E"):"");
            }
            else if(view.HighlightBorders)
                hint=view.MarkedCell<0?T("U   Am Rand nach außen blicken","U   Face outwards at your border"):
                    T("X   3 m   /   Y   bis 18 m   ·   1 Stein je 3 m","X   3 m   /   Y   up to 18 m   ·   1 stone per 3 m");
            Box(center-171,114,342,32,Ink);
            Text(center-168,117,336,25,hint,15,Mint);
        }
    }
}
