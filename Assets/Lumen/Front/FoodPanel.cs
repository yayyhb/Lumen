using Lumen.Simulation;
using UnityEngine;

namespace Lumen
{
    public sealed partial class ValleyFront
    {
        int foodWaypoint=-1;

        int KnownSource(FoodKind kind)
        {
            int best=-1,bestRank=int.MaxValue;
            float distance=float.MaxValue;
            foreach(var d in Zone.Deposits)
            {
                if(d.ResourceIndex!=2 || Zone.FoodAt(d.Cell)!=kind) continue;
                var sight=Zone.VisibilityAt(Own,d.Cell);
                if(sight==VisibilityState.Unexplored) continue;
                // Explored terrain remembers the place, never its current supply or owner.
                int rank=4;
                if(sight==VisibilityState.Visible)
                {
                    var owner=Zone.OwnerAt(d.Cell);
                    rank=owner==Own?(d.Remaining==0?2:d.ReservedByWorkerId==-1?0:1):owner==FactionId.None?3:5;
                }
                float range=(Point(d.Cell)-FrontView.Feet(World)).sqrMagnitude;
                if(rank>bestRank || rank==bestRank && (range>distance || range==distance && d.Cell>best)) continue;
                best=d.Cell;
                bestRank=rank;
                distance=range;
            }
            return best;
        }

        string SourceState(int cell)
        {
            if(!World.Visible(cell)) return T("Außer Sicht","Out of sight");
            var d=Zone.DepositAt(cell);
            var area=Zone.Sectors[d.SectorId];
            if(area.PendingOutpost?.Owner==Own) return T("Außenposten im Bau","Outpost under construction");
            if(Zone.OwnerAt(cell)!=Own) return Zone.OwnerAt(cell)==FactionId.None?T("Neutral","Neutral"):T("Gegner","Enemy");
            if(d.Remaining==0)
            {
                int left=(Zone.DayTicks-(Zone.Tick-d.LastHarvest)+rules.tickHz-1)/rules.tickHz;
                return T("Erholt sich in ","Refills in ")+left+" s";
            }
            if(d.ReservedByWorkerId!=-1) return T("Belegt","Busy");
            return d.Remaining+T(" verfügbar"," available");
        }

        void FoodBearing(string[] compass)
        {
            bool carrying=World.Load==2;
            int destination=foodWaypoint;
            if(carrying)
            {
                destination=-1;
                float nearest=float.MaxValue;
                foreach(var b in Zone.Buildings)
                {
                    if(b.Owner!=Own || b.Kind!=BuildingKind.Store) continue;
                    float dist=(Point(b.Cell)-FrontView.Feet(World)).sqrMagnitude;
                    if(dist>=nearest) continue;
                    nearest=dist;
                    destination=b.Cell;
                }
            }
            string text=T("I   Nahrung und Fundorte","I   Food and sources");
            if(destination>=0)
            {
                var delta=Point(destination)-FrontView.Feet(World);
                int bearing=Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg,360)/45)%8;
                string place=carrying?FoodLabel(World.FoodCargo)+T(" zum Lager"," to store"):
                    FoodName(destination)+"   ·   "+SourceState(destination);
                text=place+"     "+compass[bearing]+"   "+Mathf.RoundToInt(delta.magnitude)+" m     /     I";
            }
            Box(W-542,147,518,32,Ink);
            Text(W-535,149,504,28,text,16,Amber);
        }

        void FoodPanel(float x,float y)
        {
            if(Application.isBatchMode && Event.current.type==EventType.Repaint)
                checkedFoodLocales|=English?2:1;
            var camp=World.Camp;
            int capacity=Zone.CapacityOf(Own);
            int room=capacity-camp.Stock[2]-camp.Incoming[2];
            Text(x+26,y+16,382,35,T("Nahrung und Fundorte","Food and sources"),24,Paper,true);
            Text(x+409,y+18,285,32,T("Freie Lagerplätze   ","Storage space left   ")+room+" / "+capacity,
                17,room>0?Mint:Amber);
            Box(x+26,y+63,668,8,Field,4);
            float scale=668f/capacity;
            if(camp.Incoming[2]>0) Box(x+26,y+63,(capacity-room)*scale,8,Amber,4);
            if(camp.Stock[2]>0) Box(x+26,y+63,camp.Stock[2]*scale,8,Mint,4);
            Text(x+25,y+84,194,30,T("Vorrat","Food"),16,Mint,true);
            Text(x+226,y+84,140,30,T("Frei","Available"),16,Mint);
            Text(x+368,y+84,160,30,T("Reserviert","Reserved"),16,Mint);
            Text(x+530,y+84,162,30,T("Eingehend","Incoming"),16,Amber);
            for(int i=0;i<3;i++)
            {
                var kind=(FoodKind)i;
                int available=camp.AvailableFood(kind);
                int incoming=World.IncomingFood(kind);
                if(Campaign!=null)
                    foreach(var parcel in Campaign.Parcels)
                        if(parcel.resource==2 && parcel.foodCargo==i) incoming++;
                float row=y+115+37*i;
                Box(x+22,row,676,34,Field,5);
                Text(x+36,row,180,34,FoodLabel(kind),17,Paper,true);
                Text(x+226,row,140,34,available.ToString(),18,Paper);
                Text(x+368,row,160,34,(camp.Food(kind)-available).ToString(),17,Paper);
                Text(x+530,row,162,34,incoming.ToString(),17,incoming>0?Amber:Paper);
            }
            string next=camp.NextFood.HasValue?FoodLabel(camp.NextFood.Value):T("Keine freie Nahrung","No food available");
            Text(x+26,y+227,666,31,T("Nächste Entnahme   ·   ","Next to use   ·   ")+next,17,Mint,true);
            Text(x+26,y+268,668,29,T("Ziel wählen   ·   Richtung und Luftlinie","Choose a location   ·   Bearing and distance"),17,Paper,true);
            for(int i=0;i<3;i++)
            {
                var kind=(FoodKind)i;
                int cell=KnownSource(kind);
                float row=y+304+51*i;
                if(cell<0)
                {
                    Box(x+21,row,678,42,Field);
                    Text(x+21,row,678,42,FoodLabel(kind)+T("   ·   Noch nicht entdeckt","   ·   Not discovered yet"),17,Mint);
                    continue;
                }
                bool selected=foodWaypoint==cell;
                string place=FoodName(cell)+"   ·   "+SourceState(cell)+"   ·   "+
                    Mathf.RoundToInt((Point(cell)-FrontView.Feet(World)).magnitude)+" m";
                if(selected) place+=T("     /     Ziel löschen","     /     Clear");
                if(Button(x+21,row,678,place,selected))
                {
                    foodWaypoint=selected?-1:cell;
                    Open(Page.Field);
                }
            }
            Text(x+22,y+459,676,32,T("Mit Nahrung in der Hand weist der Kompass zum Lager.",
                "While carrying food the compass points to the store."),16,Mint);
            if(Button(x+16,y+510,500,T("I    Zurück ins Tal","I    Return to valley"))) Open(Page.Field);
        }
    }
}
