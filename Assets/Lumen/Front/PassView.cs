using UnityEngine;
using Lumen.Simulation;
using Lumen.Campaign;
using Model=Lumen.Space.OrbitMesh;

namespace Lumen
{
    public sealed partial class FrontView
    {
        Transform passSign;
        public void SyncPass()
        {
            if(passSign!=null) return;
            var m=new Model();
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*1.25f;
                for(int i=0;i<5;i++)
                    m.Drum(x,i*.23f,0,.62f-i*.07f,.55f-i*.07f,.24f,i%2==0?0x766B5E:0xAF9E83,7);
                m.Drum(x,1,0,.11f,.08f,2.4f,0x71442C,7);
                m.Box(x,2.77f,0,.48f,.94f,.18f,0x157A74);
                m.Box(x,2.6f,0,.5f,.12f,.2f,0xFFCE6D);
            }
            m.Box(0,3.38f,0,3.36f,.18f,.22f,0x855536);
            passSign=Shape("Mountain pass",Make(m),Point(run.Zone.Valley.PassCell));
        }
    }

    public sealed partial class ValleyFront
    {
        void PassHint()
        {
            var delta=view.Point(Zone.Valley.PassCell)-FrontView.Feet(World);
            float angle=Mathf.DeltaAngle(heading,Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg);
            string way=Mathf.Abs(angle)<10?T("geradeaus","ahead"):
                Mathf.RoundToInt(Mathf.Abs(angle))+"° "+(angle>0?T("rechts","right"):T("links","left"));
            string info=Campaign.AtPass?T("E   Reise auswählen","E   Choose journey"):
                Mathf.RoundToInt(delta.magnitude)+" m   ·   "+way;
            float x=W*.5f-256;
            Box(x,119,342,32,Ink);
            Text(x,119,342,32,T("Pass   /   ","Pass   /   ")+info,16,Amber);
        }

        void PassPanel()
        {
            if(page==Page.Field)
            {
                Box(24,22,360,68,Ink);
                Text(24,22,360,34,T("Flusstal   /   Rückbesuch","Valley   /   Visit"),20,Mint);
                Text(24,56,360,34,T("J   Dorf und Exporte","J   Village and exports"),16,Paper);
                return;
            }
            float x=W*.5f-407,y=H*.5f-165;
            Box(x,y,814,330,Ink);
            if(page==Page.Legacy)
            {
                Text(x,y+20,814,40,World.People.leaderName+"   /   "+T("Flusstal","Valley"),22,Paper);
                LegacyPanel(x,y);
            }
            else
            {
                Text(x,y+28,814,42,T("Reise am Pass","Travel at the pass"),24,Mint);
                if(Campaign.Region==0)
                {
                    var gate=Campaign.Gate();
                    if(gate!=TravelStatus.Ready) Text(x,y+110,814,40,Reason(gate),19,Paper);
                    else if(Button(x+94,y+110,626,T("Hochland   /   Expedition vorbereiten","Highland   /   Prepare expedition"),true)) BeginTravel();
                }
                else if(!Campaign.World.Peaceful)
                    Text(x,y+110,814,40,T("Gewinne zuerst im Hochland.","Win in the highland first."),19,Paper);
                else if(Campaign.World.Load>=0 || Campaign.World.GatherLeft>0)
                    Text(x,y+110,814,40,T("Schließe deine Lieferung ab.","Finish your delivery first."),19,Paper);
                else if(Button(x+94,y+110,626,Campaign.Visiting?T("Zurück ins Hochland","Return to highland"):
                    T("Flusstal besuchen","Visit the valley"),true))
                {
                    var next=Campaign.PrepareVisit();
                    if(next!=null) Commit(next);
                    return;
                }
            }
            if(Button(x+94,y+262,626,T("Schließen","Close"))) Open(Page.Field);
        }
    }
}
