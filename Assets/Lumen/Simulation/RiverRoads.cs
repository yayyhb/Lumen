using System;

namespace Lumen.Simulation
{
    public sealed partial class FrontRun
    {
        public ZoneResult CheckRoad(int dx,int dz)=>RoadOrder(dx,dz,false);
        public ZoneResult BuildRoad(int dx,int dz)=>RoadOrder(dx,dz,true);

        // Orders always start at the actual leader position. The caller supplies only the heading.
        ZoneResult RoadOrder(int dx,int dz,bool commit)
        {
            if(Ended) return ZoneResult.ZoneEnded;
            if(Zone.Trails==null || dx < -300 || dx>300 || dz < -300 || dz>300 ||
               Math.Abs(dx*dx+dz*dz-90000)>440) return ZoneResult.Invalid;
            if(!Camp.Research.IsCompleted("stone_tools")) return ZoneResult.TechLocked;
            int fresh=0;
            for(int j=0;j<=12;j++)
            {
                int x=X+dx*j/12,z=Z+dz*j/12;
                if(!Walkable(x,z)) return ZoneResult.BadSite;
                int cell=CellAt(x,z);
                if(Zone.Valley.OnRiver(ZoneSimulation.CellZ(cell))) return ZoneResult.BadSite;
                if(Zone.Sectors[Zone.SectorAt(cell)].Owner!=Player) return ZoneResult.WrongTerritory;
                if(!Visible(cell)) return ZoneResult.NotVisible;
                int traffic=Zone.Trails.At(x,z);
                if(traffic<Footpaths.PathThreshold) return ZoneResult.BadSite;
                if(traffic<Footpaths.Road) fresh++;
            }
            if(fresh<6) return ZoneResult.Occupied;
            return Zone.SurfaceRoad(X,Z,dx,dz,commit);
        }
    }

    public sealed partial class ZoneSimulation
    {
        static readonly int[] roadCost={1,1,0,0};
        internal ZoneResult SurfaceRoad(int x,int z,int dx,int dz,bool commit)
        {
            const FactionId owner=FactionId.Player;
            if(!HasFreeStock(owner,roadCost)) return ZoneResult.Cost;
            if(commit)
            {
                DebitStock(owner,roadCost);
                Trails.Compact(x,z,dx,dz,this);
                Trails.Observe(visibility[(int)owner]);
                Faction(owner).CommandsExecuted++;
            }
            return ZoneResult.Ok;
        }
    }
}
