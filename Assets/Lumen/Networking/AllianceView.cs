using System;
using Lumen.AI;
using Lumen.Simulation;
using Lumen.Campaign;

namespace Lumen.Networking
{
    // Private district only. This snapshot is for presentation, never a command or a saved game.
    [Serializable]
    public sealed class AllianceView
    {
        public AllianceBoard board;
        public DynastyState district;
        public int error;
        // Connection-only data, excluded from game state and saves.
        public int probe,responseMs,waitingSeat,connected,total;

        public static AllianceView For(Alliance team,int seat)
        {
            var state=team.District(seat).Export();
            Filter(state.active);
            Filter(state.entry);
            foreach(var old in state.road.settlements)
            {
                old.lastAiSnapshot=new ZoneAiDto();
                old.lastSimSnapshot=new ZoneSimulationDto{outcome=(int)ZoneOutcome.Victory};
            }
            return new AllianceView{board=team.Board(seat),district=state};
        }

        static void Filter(FrontState state)
        {
            var z=state.zone;
            bool Seen(int cell)=>(uint)cell<ZoneSimulation.CellCount &&
                z.visibilityMaps[0][cell]=='0'+(int)VisibilityState.Visible;
            z.rngStateHex="000000000000002A";
            z.visibilityMaps[1]=new string('0',ZoneSimulation.CellCount);
            // Bronze adds copper and tin. Preserve the format without disclosing enemy balances.
            int slots=z.factions[1].stock.Length;
            z.factions[1]=new FactionStateDto{id=1,stock=new int[slots],reserved=new int[slots],
                incoming=new int[slots],spent=new int[slots],fledCargo=new int[slots]};
            state.ai=new ZoneAiDto{faction=1,personality=z.enemyPersonality};
            z.fighters=Array.FindAll(z.fighters,u=>u.owner==0 || Seen(u.cell));
            z.civilians=Array.FindAll(z.civilians,c=>c.owner==0 || Seen(c.cell));
            z.buildings=Array.FindAll(z.buildings,b=>b.owner==0 || Seen(b.cell) || b.id==state.people.store);
            foreach(var u in z.fighters)
                if(u.owner!=0) { u.targetCell=u.anchorCell=u.cell; u.targetUnitId=-1; u.order=0; if(!Seen(u.from)) u.from=u.cell; }
            foreach(var c in z.civilians)
                if(c.owner!=0) { c.target=c.cell; c.targetBuildingId=c.targetDepositCell=-1; if(!Seen(c.from)) c.from=c.cell; }
            foreach(var b in z.buildings)
                if(b.owner!=0) { b.trainingTicksLeft=0; b.workerId=-1; }
            foreach(var d in z.deposits)
                if(!Seen(d.cell)) { d.remaining=0; d.reservedByWorkerId=-1; }
            for(int i=0;i<z.sectorOwners.Length;i++)
                if(z.sectorOwners[i]==1 && !Array.Exists(z.buildings,b=>b.sectorId==i && Seen(b.cell)))
                    z.sectorOwners[i]=-1;
        }
    }
}
