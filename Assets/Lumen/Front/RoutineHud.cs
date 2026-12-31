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
            if(c.Dependent)
            {
                int left=(c.BornAt+Zone.ChildhoodTicks-Zone.Tick+rules.tickHz-1)/rules.tickHz;
                return T("Kind   ·   noch ","Child   ·   ")+left+T(" s"," s left");
            }
            switch(c.Task)
            {
                case CivilianJob.Pioneer: return c.Cargo(1)==0?T("Holt Grenzstein","Fetching border stone"):T("Setzt Grenzstein","Placing border stone");
                case CivilianJob.FetchMaterials: return T("Holt Baumaterial","Fetching building materials");
                case CivilianJob.SupplySite: return T("Liefert zur Baustelle","Delivering to the site");
                case CivilianJob.BuildSite: return Zone.BuilderPresent(Zone.BuildingById(c.TargetBuildingId))?
                    T("Baut ","Building ")+L.buildings[(int)Zone.BuildingById(c.TargetBuildingId).Kind]+" "+c.TargetBuildingId:T("Zur Baustelle","Going to the site");
                case CivilianJob.Out: return c.Item==2 && Zone.Trails!=null?
                    T("Unterwegs","Heading out")+" · "+FoodLabel(Zone.FoodAt(c.TargetDepositCell)):
                    T("Zum Vorkommen","Heading to source");
                case CivilianJob.Gather: return c.Item==0?T("Fällt Holz","Cutting timber"):
                    c.Item==1?T("Bricht Stein","Quarrying stone"):c.Item==2 && Zone.Trails!=null?FoodAction(c.TargetDepositCell):T("Sammelt Nahrung","Gathering food");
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
            if(c.Task==CivilianJob.SupplySite) return (c.Cargo(2)>0?T("Bau","Site")+" + "+FoodLabel(c.FoodCargo):
                T("Baumaterial","Building materials"));
            if(Zone.Trails!=null && c.Cargo(2)>0) return c.Cargo(2)+" "+FoodLabel(c.FoodCargo);
            string goods="";
            for(int i=0;i<World.Camp.Stock.Length;i++)
                if(c.Cargo(i)>0) goods+=(goods.Length==0?"":" + ")+c.Cargo(i)+" "+L.resources[i];
            return goods.Length==0?"–":goods;
        }

        int rosterPage,workPage,visitorPage;

        string Population()
        {
            int adults=Zone.ActiveCivilianCount(Own),children=Zone.Children(Own);
            return T("Erwachsene  ","Adults  ")+adults+"    /    "+T("Kinder  ","Children  ")+children+
                T("      ·      Wohnplätze  ","      ·      Beds  ")+(adults+children)+" / "+Zone.AdultCapacity(Own)+
                T("   (davon reserviert  ","   (reserved  ")+children+")";
        }

        string FamilyNames(CivilianEntity c)
        {
            if(c.PartnerId!=0) return T("Mit ","With ")+World.Person(c.PartnerId).Name;
            if(c.Id==World.Companion) return World.People.leaderName;
            if(c.ParentA!=0) return World.Person(c.ParentA).Name+" + "+World.Person(c.ParentB).Name;
            return "–";
        }

        void RoutinePanel()
        {
            float x=W*.5f-564,y=H*.5f-320;
            Box(x,y,1128,640,Ink,16);
            Text(x+26,y+16,375,38,T("Dorfleben","Village life"),25,Paper,true);
            Text(x+380,y+16,335,38,T("Tag ","Day ")+Zone.VillageDay+"   /   "+PeriodName(),18,Amber);
            if(Button(x+942,y+14,162,"L    "+L.languageButton)) English=!English;
            Text(x+27,y+62,1075,29,Population(),17,Mint,true);
            void Columns(float top,string name,string activity,string load,string job,string family,string home,Color ink)
            {
                Text(x+32,top,111,34,name,16,ink,true);
                Text(x+145,top,234,34,activity,16,ink,true);
                Text(x+381,top,182,34,load,16,ink,true);
                Text(x+565,top,170,34,job,16,ink,true);
                Text(x+737,top,197,34,family,16,ink,true);
                Text(x+936,top,160,34,home,16,ink,true);
            }
            Columns(y+99,T("Name","Name"),T("Tätigkeit","Activity"),T("Ladung","Carrying"),T("Arbeitsauftrag","Assignment"),
                T("Paar / Eltern","Partner / Parents"),T("Wohnort","Home"),Mint);
            int index=0, pages=(Zone.ActiveCivilianCount(Own)+Zone.Children(Own)+9)/10;
            rosterPage=Mathf.Clamp(rosterPage,0,Mathf.Max(0,pages-1));
            foreach(var c in Zone.Civilians)
            {
                if(c.Owner!=Own || !c.IsActive) continue;
                int row=index++-rosterPage*10;
                if(row<0 || row>=10) continue;
                float top=y+138+row*41;
                var area=new Rect(x+22,top,1084,37);
                bool highlight=c.CanWork && (worker==c.Id || area.Contains(Event.current.mousePosition));
                Box(area.x,top,area.width,37,highlight?Mint:Field,6);
                string home=Zone.HomeOf(c)==null?T("Lager","Store"):T("Hütte ","Hut ")+c.HomeId;
                if(c.Dependent) home+="  >  "+c.ReservedHomeId;
                Columns(top+1,World.Person(c.Id).Name,ResidentStatus(c),LoadName(c),
                    c.Dependent?"–":c.PreferredResource<0?T("Automatisch","Automatic"):L.resources[c.PreferredResource],
                    FamilyNames(c),home,highlight?Ink:c.Dependent?Amber:Paper);
                if(c.CanWork && GUI.Button(area,GUIContent.none,GUIStyle.none))
                {
                    worker=c.Id;
                    Open(Page.Camp);
                }
            }
            Text(x+30,y+552,1068,25,T("Erwachsene anklicken, um Arbeit zu vergeben. Bei Kindern steht rechts der reservierte Wohnplatz.",
                "Select an adult to assign work. A child’s reserved home is shown on the right."),15,Mint,true,false);
            if(rosterPage>0 && Button(x+22,y+584,140,"<")) rosterPage--;
            if(Button(x+172,y+584,784,T("Zurück ins Tal    /    N","Return to valley    /    N")+
                (pages>1?"      ·      "+(rosterPage+1)+" / "+pages:""))) Open(Page.Field);
            if(rosterPage+1<pages && Button(x+966,y+584,140,">")) rosterPage++;
        }
    }
}
