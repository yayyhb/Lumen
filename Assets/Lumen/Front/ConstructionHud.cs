using Lumen.Simulation;
using UnityEngine;

namespace Lumen
{
    public sealed partial class ValleyFront
    {
        BuildingEntity AimedSite()
        {
            if(Zone.Trails==null) return null;
            BuildingEntity building=null;
            if(aim==Aim.Building) building=Zone.BuildingAt(target);
            else if(aim==Aim.Worker)
            {
                var c=Zone.CivilianById(target);
                if(c!=null && c.Task==CivilianJob.BuildSite)
                {
                    var site=Zone.BuildingById(c.TargetBuildingId);
                    if(Zone.BuilderPresent(site)) building=site;
                }
            }
            return building!=null && building.Owner==Own && building.UnderConstruction && World.Visible(building.Cell)?building:null;
        }

        string SitePrompt(BuildingEntity b)
        {
            switch(b.ConstructionState)
            {
                case ConstructionState.NeedsStock: return T("Im Lager benötigt","Needed at the store")+Cost(rules.BuildingCost(b.Kind));
                case ConstructionState.Reserved: return b.WorkerId<0?T("Material reserviert. Wartet auf einen Erwachsenen.",
                    "Supplies reserved. Waiting for an adult."):T("Baumaterial wird am Lager abgeholt.","Picking up supplies at the store.");
                case ConstructionState.InTransit: return T("Baumaterial ist unterwegs.","Supplies on the way.");
            }
            if(!Zone.BuilderPresent(b)) return T("Material vor Ort. Wartet auf die Baukraft.","Supplies on site. Waiting for the builder.");
            if(World.Load>=0) return T("Erst die Ladung abliefern","Deliver your load first");
            if(World.Cooldown>0) return T("Nach dem Schlag kannst du mithelfen.","Finish your strike before helping.");
            if(World.CheckHelp(b.Id)!=ZoneResult.Ok) return T("Zum Mitbauen näher herangehen","Move closer to help build");
            return World.HelpingSite==b.Id?T("Du baust mit   ·   E loslassen zum Aufhören","Building together   ·   Release E to stop"):
                T("E halten zum Mitbauen   ·   Doppeltes Bautempo","Hold E to help   ·   Double building speed");
        }

        void SiteProgress(BuildingEntity b)
        {
            float x=W*.5f-238,y=H-206;
            int stage=Zone.ConstructionStage(b);
            string title=stage==0?T("Bauplatz","Site"):stage==1?T("Fundament","Foundation"):
                stage==2?T("Holzgerüst","Timber frame"):b.IsOutpost?T("Plattform","Platform"):T("Wände und Dach","Walls and roof");
            int percent=100*b.BuildWork/Zone.BuildWorkTicks;
            Box(x,y,476,83,Ink,12);
            Text(x+16,y+7,347,27,L.buildings[(int)b.Kind]+"   /   "+title,18,Paper,true);
            Text(x+380,y+7,80,27,percent+" %",18,Amber);
            for(int i=0;i<3;i++)
            {
                float fill=Mathf.Clamp01(3f*b.BuildWork/Zone.BuildWorkTicks-i);
                Box(x+16+i*150,y+38,144,6,Field,3);
                if(fill>0) Box(x+16+i*150,y+38,144*fill,6,World.HelpingSite==b.Id?Amber:Mint,3);
            }
            string workerName=b.WorkerId<0?T("Noch niemand eingeteilt","Waiting for a worker"):World.Person(b.WorkerId).Name;
            string result=Zone.Borders && b.IsOutpost?(b.Kind==BuildingKind.CivilOutpost?
                T("Pioniere doppelt schnell · 18 m","Double pioneer speed · 18 m"):T("Grenze erweitern · 24 m","Extend border · 24 m")):
                Zone.Sectors[b.SectorId].PendingOutpost==b?
                T("Erschließt Sektor ","Opens sector ")+(b.SectorId+1):
                b.Kind==BuildingKind.Workshop?T("Danach Werkzeugbau","Then toolmaking"):
                b.Kind==BuildingKind.Barracks?T("Danach Ausbildung","Then training"):
                b.Kind==BuildingKind.CivilOutpost?T("Danach Ausblick","Then lookout"):
                b.Kind==BuildingKind.MilitaryOutpost?T("Danach Militärstützpunkt","Then military post"):
                T("2 Plätze nach Fertigstellung","2 beds when complete");
            Text(x+16,y+48,444,27,workerName+"    ·    "+result,15,Mint,true,false);
        }
    }
}
