using Lumen.Space;
using UnityEngine;

namespace Lumen
{
    public sealed partial class ZonePrototype
    {
        static readonly Color32 Navy=new Color32(15,26,52,239), Slate=new Color32(40,61,92,245),
            Aqua=new Color32(95,235,209,255), Honey=new Color32(255,191,102,255);
        static void OrbitBox(Rect r,Color color,float radius=8)
        {
            GUI.color=color;
            GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,Color.white,0,radius);
            GUI.color=Color.white;
        }

        bool OrbitTile(Rect r,string text,Color color,bool button=false,int size=15)
        {
            OrbitBox(r,color);
            style.normal.textColor=color==Aqua || color==Honey?Navy:Color.white;
            style.fontSize=size;
            if(button) return GUI.Button(r,text,style);
            GUI.Label(r,text,style);
            return false;
        }

        string OrbitResource(int i) => i==0?TextFor("Erz","Ore"):TextFor("Eis","Ice");
        string OrbitJob(out OrbitAction command)
        {
            var r=Orbit.Rules;
            var s=Orbit.Live;
            if(targetSite==2)
            {
                command=OrbitAction.BuildFactory;
                return s.factory?TextFor("Fertigung aktiv","Factory online"):
                    TextFor("Fabrik bauen","Build factory")+"  ·  "+r.stationCost+TextFor(" Erz + "," ore + ")+r.stationCost+TextFor(" Eis"," ice");
            }
            var p=s.colonies[targetSite];
            if(!p.surveyed)
            {
                command=OrbitAction.Survey;
                return TextFor("Vorkommen untersuchen","Survey deposit");
            }
            if(!p.mine)
            {
                command=OrbitAction.BuildMine;
                return TextFor("Mine bauen","Build mine")+"  ·  "+r.mineCost+TextFor(" Bausätze"," kits");
            }
            if(!p.route)
            {
                command=OrbitAction.EnableRoute;
                return TextFor("Handelsroute eröffnen","Open trade route");
            }
            command=OrbitAction.BuildHabitat;
            return p.habitat?TextFor("Habitat errichtet","Habitat built"):
                TextFor("Habitat bauen","Build habitat")+"  ·  "+r.habitatCost+TextFor(" Module"," modules");
        }

        void DrawOrbit()
        {
            var s=Orbit.Live;
            var r=Orbit.Rules;
            var dest=r.sites[targetSite];
            if(OrbitTile(new Rect(10,9,92,44),TextFor("Zurück","Back"),Slate,true) && CloseOrbit()) return;
            if(OrbitTile(new Rect(W-68,9,58,44),L.languageButton,Slate,true)) ToggleLanguage();
            if(OrbitTile(new Rect(W-238,9,162,44),OrbitFirstPerson?TextFor("Strategie","Strategy"):
                s.flying?TextFor("Cockpit","Cockpit"):TextFor("Ich-Perspektive","First person"),Aqua,true)) ToggleOrbitView();
            if(!OrbitFirstPerson && OrbitTile(new Rect(W-374,9,128,44),orbitClose?TextFor("Übersicht","Overview"):
                TextFor("Nahansicht","Zoom in"),Slate,true))
            {
                BlendOrbit();
                orbitClose=!orbitClose;
            }
            float w=(W-496)/3;
            for(int i=0;i<3;i++)
            {
                string name=r.sites[i].name+(i<2?"  /  "+OrbitResource(i):"");
                if(OrbitTile(new Rect(110+i*w,9,w-6,44),name,i==targetSite?Honey:Slate,true))
                {
                    if(!OrbitFirstPerson && orbitClose) BlendOrbit();
                    targetSite=i;
                }
            }
            string objective=TextFor("Habitate","Habitats")+"  "+((s.colonies[0].habitat?1:0)+(s.colonies[1].habitat?1:0))+" / 2";
            if(orbitError) objective=TextFor("Speichern fehlgeschlagen","Save failed");
            else if(Orbit.Complete) objective=TextFor("Beide Habitate gebaut","Both habitats built");
            OrbitTile(new Rect(10,59,208,32),objective,orbitError?Honey:Orbit.Complete?Aqua:Navy,false,14);
            string stock="Meridian    "+OrbitResource(0)+"  "+s.stores[0]+"     "+OrbitResource(1)+"  "+s.stores[1]+
                TextFor("     Module  ","     Modules  ")+s.modules;
            OrbitTile(new Rect(W-342,59,332,32),stock,Navy,false,14);
            if(!OrbitFirstPerson)
            {
                for(int i=0;i<3;i++)
                {
                    if(orbitClose && i!=targetSite) continue;
                    var point=cam.WorldToScreenPoint(orbitView.Location(i)+Vector3.up*4.6f);
                    var xy=Local(point);
                    if(point.z>0 && xy.y>108 && xy.y<H-119 && blend>=1)
                        OrbitTile(new Rect(xy.x-60,xy.y-14,120,28),r.sites[i].name,i==targetSite?Honey:Navy,false,14);
                }
            }
            if(s.flying)
            {
                OrbitTile(ThrottleUp,"+  E",Slate);
                OrbitTile(ThrottleDown,"−  Q",Slate);
                if(OrbitFirstPerson)
                {
                    float x=W*.5f,y=H*.5f;
                    for(int sign=-1;sign<=1;sign+=2)
                    {
                        OrbitBox(new Rect(x+sign*25-14,y,28,2),Aqua);
                        OrbitBox(new Rect(x+sign*13-1,y,2,7),Aqua);
                        OrbitBox(new Rect(x+sign*127-32,H-117,64,3),Aqua);
                    }
                    OrbitBox(new Rect(x-2,y-2,4,4),Honey);
                    OrbitTile(new Rect(x-92,H-146,184,39),
                        TextFor("Höhe  ","Altitude  ")+(s.altitude*.01f).ToString("0.0")+" m",Navy);
                }
            }

            var c=StickCenter;
            OrbitBox(new Rect(c.x-64,c.y-64,128,128),new Color32(35,58,91,178),64);
            OrbitBox(new Rect(c.x-24+stick.x*40,c.y-24-stick.y*40,48,48),Aqua,24);
            string nav=s.flying?TextFor("Flug","Flight")+"   /   "+dest.name+"   "+(Orbit.Range(targetSite)*.01f).ToString("0.0")+" m":
                r.sites[s.site].name+"   /   "+TextFor("zu Fuß","on foot");
            OrbitTile(new Rect(10,H-96,225,34),nav,Navy);
            int next=s.flying?targetSite:s.site;
            OrbitAction move;
            string label;
            if(s.course>=0)
            {
                move=OrbitAction.CancelCourse;
                label=TextFor("Kurs abbrechen","Cancel course");
            }
            else if(Orbit.Can(OrbitAction.Land,next))
            {
                move=OrbitAction.Land;
                label=TextFor("Landen","Land");
            }
            else if(s.flying)
            {
                move=OrbitAction.Approach;
                label=TextFor("Anflug","Fly to")+"  "+dest.name;
            }
            else if(next!=2 && !s.colonies[next].surveyed && next==targetSite && !Orbit.Can(OrbitAction.Survey,next))
            {
                move=OrbitAction.Approach;
                label=TextFor("Zum Vorkommen","Walk to deposit");
            }
            else if(Orbit.Can(OrbitAction.Launch,next))
            {
                move=OrbitAction.Launch;
                label=TextFor("Schiff starten","Launch ship");
            }
            else
            {
                move=OrbitAction.Approach;
                label=next!=2 && !s.colonies[next].surveyed?TextFor("Zum Vorkommen","Walk to deposit"):TextFor("Zum Schiff","Walk to ship");
            }
            if(OrbitTile(new Rect(10,H-56,225,46),label,Aqua,true))
            {
                Orbit.Execute(move,next);
                if(move==OrbitAction.Land) { heading=35; tilt=12; }
            }
            string info=TextFor("1 Erz + 1 Eis pro Modul","1 ore + 1 ice per module");
            string detail=s.factory?TextFor("Gefertigt  ","Produced  ")+s.produced:TextFor("Eröffne beide Handelsrouten","Open both trade routes");
            if(targetSite!=2)
            {
                var p=s.colonies[targetSite];
                info=dest.name+"    /    "+OrbitResource(targetSite)+"   "+p.stock+TextFor(" im Lager   ·   "," stored   ·   ")+p.remaining+TextFor(" im Boden"," left");
                detail=TextFor("Module  ","Modules  ")+p.modules+"     /     "+(p.route?
                    (p.flight==0?TextFor("Am Dock","Docked"):p.cargo+"  "+(p.flight>0?OrbitResource(targetSite)+"  >  Meridian":TextFor("Module","Modules")+"  >  "+dest.name)):
                    TextFor("Bausätze  ","Kits  ")+p.kits);
            }
            OrbitTile(new Rect(242,H-96,W-558,86),info+"\n"+detail,Navy,false,16);
            var job=OrbitJob(out var action);
            bool ready=Orbit.Can(action,targetSite);
            string tip=ready?TextFor("Befehl verfügbar","Ready"):TextFor("Ziehen zum Umsehen","Drag to look around");
            if(!ready && action==OrbitAction.Survey) tip=TextFor("Zu Fuß ans Vorkommen","Walk up to the deposit");
            if(!ready && action==OrbitAction.BuildHabitat && !s.factory) tip=TextFor("Fabrik auf Meridian bauen","Build a factory on Meridian");
            OrbitTile(new Rect(W-309,H-96,299,34),tip,Navy,false,14);
            if(OrbitTile(new Rect(W-309,H-56,299,46),job,ready?Honey:Slate,ready))
                Orbit.Execute(action,targetSite);
        }
    }
}
