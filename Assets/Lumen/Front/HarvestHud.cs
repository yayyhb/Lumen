using Lumen.Simulation;
using UnityEngine;

namespace Lumen
{
    public sealed partial class ValleyFront
    {
        bool WorkingMaterial=>Zone.Trails!=null && World.GatherItem>=0;

        string FoodLabel(FoodKind kind)=>kind==FoodKind.Berries?T("Beeren","Berries"):
            kind==FoodKind.Fish?T("Fisch","Fish"):T("Fleisch","Meat");

        string CargoLabel(int item)=>item==2 && Zone.Trails!=null?FoodLabel(World.FoodCargo):L.resources[item];

        void FoodBreakdown(float x,float y,float width,bool detail)
        {
            for(int i=0;i<3;i++)
            {
                var kind=(FoodKind)i;
                int available=World.Camp.AvailableFood(kind);
                int reserved=World.Camp.Food(kind)-available;
                string amount=available.ToString();
                if(detail && reserved>0) amount+="   (−"+reserved+T(" reserviert)"," reserved)");
                Text(x+i*width,y,width,28,FoodLabel(kind)+"   "+amount,16,Paper);
            }
        }

        string FoodName(int cell)
        {
            switch(RiverMap.FoodAt(cell))
            {
                case FoodKind.Fish: return T("Fischgrund","Fishing spot");
                case FoodKind.Meat: return T("Wildwechsel","Deer trail");
                default: return T("Beerenstrauch","Berry bush");
            }
        }

        string FoodAction(int cell)
        {
            switch(RiverMap.FoodAt(cell))
            {
                case FoodKind.Fish: return T("Fischen","Fishing");
                case FoodKind.Meat: return T("Jagen","Hunting");
                default: return T("Beeren pflücken","Picking berries");
            }
        }

        string HarvestTool()
        {
            if(World.GatherItem==0) return T("Steinaxt","Stone axe");
            if(World.GatherItem==1) return T("Steinpickel","Stone pick");
            switch(RiverMap.FoodAt(World.Gathering))
            {
                case FoodKind.Fish: return T("Fischspeer","Fishing spear");
                case FoodKind.Meat: return T("Jagdbogen","Hunting bow");
                default: return T("Sammelkorb","Gathering basket");
            }
        }

        string HarvestHint(ResourceDeposit d)
        {
            string label=(d.ResourceIndex==2?FoodName(d.Cell):L.resources[d.ResourceIndex])+"   "+d.Remaining+"    /    ";
            if(d.Remaining==0 && d.ResourceIndex==2)
            {
                int seconds=(Zone.DayTicks-(Zone.Tick-d.LastHarvest)+rules.tickHz-1)/rules.tickHz;
                return label+T("Wieder verfügbar in ","Available again in ")+seconds+" s";
            }
            if(World.Load>=0) return label+T("Erst die Ladung abliefern","Deliver your load first");
            switch(World.CheckCollect(d.Cell))
            {
                case ZoneResult.Ok:
                    if(d.ResourceIndex==2)
                    {
                        if(!English) return label+"E   "+FoodAction(d.Cell);
                        var source=RiverMap.FoodAt(d.Cell);
                        return label+"E   "+(source==FoodKind.Fish?"Fish":source==FoodKind.Meat?"Hunt":"Pick berries");
                    }
                    return label+(d.ResourceIndex==0?T("E   Holz schlagen","E   Chop wood"):
                        T("E   Stein abbauen","E   Mine stone"));
                case ZoneResult.BadSite: return label+T("Näher herangehen","Move closer");
                case ZoneResult.WrongTerritory: return label+T("Außerhalb des eigenen Gebiets","Outside your territory");
                case ZoneResult.Limit: return label+T("Lager voll oder Plätze reserviert","Store full or space reserved");
                case ZoneResult.Occupied:
                    var worker=Zone.CivilianById(d.ReservedByWorkerId);
                    if(worker!=null && worker.Owner==Own && World.HasPeople)
                        return label+T("Reserviert für ","Reserved for ")+World.Person(worker.Id).Name;
                    return label+T("Bereits reserviert","Already reserved");
                default: return label+T("Zurzeit nicht verfügbar","Unavailable");
            }
        }

        void HarvestProgress()
        {
            float x=W*.5f-202,y=H-230;
            float progress=FrontView.HarvestFraction(World,accumulator/rules.TickDuration);
            Box(x,y,404,58,Ink,10);
            Text(x+16,y+5,275,28,World.GatherItem==0?T("Holz schlagen","Chopping wood"):
                World.GatherItem==1?T("Stein abbauen","Mining stone"):FoodAction(World.Gathering),18,Paper,true);
            Text(x+312,y+5,76,28,Mathf.Min(99,Mathf.FloorToInt(progress*100))+" %",18,Amber);
            Box(x+16,y+39,372,7,Field,3);
            if(progress>0) Box(x+16,y+39,372*progress,7,Mint,3);
        }
    }
}
