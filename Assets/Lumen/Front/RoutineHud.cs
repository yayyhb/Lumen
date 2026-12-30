using Lumen.Simulation;
using UnityEngine;

namespace Lumen
{
    public sealed partial class ValleyFront
    {
        string PeriodName()
        {
            switch(Zone.Period)
            {
                case VillagePeriod.Morning: return T("Morgen","Morning");
                case VillagePeriod.Midday: return T("Mittag","Midday");
                case VillagePeriod.Afternoon: return T("Nachmittag","Afternoon");
                default: return T("Abend","Evening");
            }
        }

        string ResidentStatus(CivilianEntity c)
        {
            switch(c.Task)
            {
                case CivilianJob.Out: return T("Zum Vorkommen","Heading to source");
                case CivilianJob.Gather: return c.Item==0?T("Fällt Holz","Cutting timber"):
                    c.Item==1?T("Bricht Stein","Quarrying stone"):T("Sammelt Nahrung","Gathering food");
                case CivilianJob.Deliver: return T("Liefert ans Lager","Delivering goods");
                case CivilianJob.Collect: return T("Holt Material","Fetching materials");
                case CivilianJob.Supply: return T("Zur Werkstatt","To the workshop");
                case CivilianJob.Craft: return T("Fertigt Werkzeug","Making tools");
                case CivilianJob.Return: return T("Bringt Werkzeug","Delivering tools");
            }
            switch(Zone.ActivityOf(c))
            {
                case VillageActivity.AtStore: return T("Am Lager","At the store");
                case VillageActivity.AtHome: return T("An der Hütte","At home");
                case VillageActivity.ReturningHome: return T("Auf dem Heimweg","Heading home");
                case VillageActivity.Resting: return T("Ruht sich aus","Resting");
                case VillageActivity.Meeting: return T("Am Treffpunkt","At the meeting place");
                case VillageActivity.Talking:
                    var other=Zone.ConversationPartner(c);
                    return T("Spricht mit ","Talking to ")+World.Person(other.Id).Name;
                case VillageActivity.Walking: return T("Im Dorf unterwegs","Walking in the village");
                default: return T("Bereit","Ready");
            }
        }

        string LoadName(CivilianEntity c)
        {
            string goods="";
            for(int i=0;i<World.Camp.Stock.Length;i++)
                if(c.Cargo(i)>0) goods+=(goods.Length==0?"":" + ")+c.Cargo(i)+" "+L.resources[i];
            return goods.Length==0?"–":goods;
        }

        void RoutinePanel()
        {
            float x=W*.5f-455,y=H*.5f-316;
            Box(x,y,910,632,Ink,16);
            Text(x+26,y+16,375,38,T("Dorfleben","Village life"),25,Paper,true);
            Text(x+394,y+16,292,38,T("Tag ","Day ")+Zone.VillageDay+"   /   "+PeriodName(),18,Amber);
            if(Button(x+724,y+14,162,"L    "+L.languageButton)) English=!English;
            Text(x+26,y+62,855,29,T("Eine Person wählen, um ihre Arbeit zuzuweisen. Laufende Lieferungen werden abgeschlossen.",
                "Choose a resident to assign work. Current deliveries will be completed."),16,Mint,true,false);
            void Columns(float top,string a,string b,string d,string e,Color ink)
            {
                Text(x+36,top,148,34,a,16,ink,true);
                Text(x+194,top,241,34,b,16,ink,true);
                Text(x+442,top,236,34,d,16,ink,true);
                Text(x+690,top,187,34,e,16,ink,true);
            }
            Columns(y+99,T("Name","Name"),T("Tätigkeit","Activity"),T("Ladung","Carrying"),T("Arbeitsauftrag","Assignment"),Mint);
            int index=0;
            foreach(var c in Zone.Civilians)
            {
                if(c.Owner!=Own || !c.IsActive) continue;
                float top=y+138+index++*41;
                var area=new Rect(x+22,top,866,37);
                bool highlight=worker==c.Id || area.Contains(Event.current.mousePosition);
                Box(area.x,top,area.width,37,highlight?Mint:Field,6);
                Columns(top+1,World.Person(c.Id).Name,ResidentStatus(c),LoadName(c),
                    c.PreferredResource<0?T("Automatisch","Automatic"):L.resources[c.PreferredResource],highlight?Ink:Paper);
                if(GUI.Button(area,GUIContent.none,GUIStyle.none))
                {
                    worker=c.Id;
                    Open(Page.Camp);
                }
            }
            if(Button(x+22,y+569,866,T("Zurück ins Tal    /    N","Return to valley    /    N"))) Open(Page.Field);
        }
    }
}
