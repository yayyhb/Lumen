using Lumen.Simulation;
using UnityEngine;

namespace Lumen
{
    public sealed partial class ValleyFront
    {
        bool WorkingMaterial=>Zone.Trails!=null && (World.GatherItem==0 || World.GatherItem==1);

        string HarvestHint(ResourceDeposit d)
        {
            string label=L.resources[d.ResourceIndex]+"   "+d.Remaining+"    /    ";
            if(World.Load>=0) return label+T("Erst die Ladung abliefern","Deliver your load first");
            switch(World.CheckCollect(d.Cell))
            {
                case ZoneResult.Ok:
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
                T("Stein abbauen","Mining stone"),18,Paper,true);
            Text(x+312,y+5,76,28,Mathf.Min(99,Mathf.FloorToInt(progress*100))+" %",18,Amber);
            Box(x+16,y+39,372,7,Field,3);
            if(progress>0) Box(x+16,y+39,372*progress,7,Mint,3);
        }
    }
}
