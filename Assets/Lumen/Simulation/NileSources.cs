using System;

namespace Lumen.Simulation
{
    public sealed partial class ZoneSimulation
    {
        public bool NileSources { get; private set; }
        public bool CanGather(int item)=>(uint)item<3 || NileSources && (item==4 || item==5);
        public static int GatherResource(int index)=>index<3?index:index+1; // skip finished tools

        // Only the first-person campaign uses these plots. Keep the archived M6 map intact.
        internal void EnableNileSources(int occupied=-1)
        {
            NileSources=Rules.Metalwork!=null;
            int found=0;
            int count=0;
            foreach(var d in deposits.Values)
            {
                if(!CanGather(d.ResourceIndex)) throw new ArgumentException("Invalid raw material");
                if(!d.Unlimited) continue;
                int side=d.SectorId==0?0:d.SectorId==5?1:-1;
                // A filtered guest snapshot marks a hidden deposit with zero remaining.
                int bit=1<<(side*2+d.ResourceIndex-4);
                if(side<0 || !Plot(d.Cell) || SectorAt(d.Cell)!=d.SectorId || BuildingAt(d.Cell)!=null ||
                   (uint)d.Remaining>1 || (found&bit)!=0)
                    throw new ArgumentException("Invalid metal source");
                found|=bit;
                count++;
            }
            foreach(var worker in civilians)
                if(worker.PreferredResource!=-1 && !CanGather(worker.PreferredResource))
                    throw new ArgumentException("Invalid gathering order");
            if(!NileSources) return;
            if(count!=0 && count!=4) throw new ArgumentException("Incomplete metal sources");
            if(count==0)
            {
                // Upgrading an existing settlement must never displace a building.
                int copper=MetalPlot(0,Id(1,3),occupied,-1);
                int tin=MetalPlot(0,Id(5,1),occupied,copper);
                int rivalCopper=MetalPlot(5,Id(23,11),occupied,-1);
                int rivalTin=MetalPlot(5,Id(19,9),occupied,rivalCopper);
                // A fully built older map remains playable with its original supply.
                if(tin<0 || rivalTin<0) return;
                deposits.Add(copper,new ResourceDeposit(copper,0,4,1));
                deposits.Add(tin,new ResourceDeposit(tin,0,5,1));
                deposits.Add(rivalCopper,new ResourceDeposit(rivalCopper,5,4,1));
                deposits.Add(rivalTin,new ResourceDeposit(rivalTin,5,5,1));
            }
            foreach(var d in deposits.Values) if(d.Unlimited) rocks.Remove(d.Cell);
        }

        int MetalPlot(int sector,int preferred,int occupied,int other)
        {
            if(preferred!=occupied && preferred!=other && IsPlotFree(preferred)) return preferred;
            for(int i=0;i<CellCount;i++)
                if(i!=occupied && i!=other && Plot(i) && SectorAt(i)==sector &&
                    BuildingAt(i)==null && !deposits.ContainsKey(i)) return i;
            return -1;
        }
    }
}
