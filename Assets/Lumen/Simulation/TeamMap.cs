using System;

namespace Lumen.Simulation
{
    public sealed partial class ZoneSimulation
    {
        public int PlayerCount { get; }
        public int EnemyCount { get; }
        // Keep the original solo identifiers 0 and 1 stable.
        public FactionId PlayerAt(int slot) => slot >= 0 && slot < PlayerCount
            ? (slot == 0 ? FactionId.Player : (FactionId)(slot+1)) : FactionId.None;
        public FactionId EnemyAt(int slot) => slot >= 0 && slot < EnemyCount
            ? (slot == 0 ? FactionId.Enemy : (FactionId)(PlayerCount+slot)) : FactionId.None;
        bool Exists(FactionId id) => (uint)id < factions.Length;
        public bool IsHuman(FactionId id) => Exists(id) && id != FactionId.Enemy && (int)id <= PlayerCount;
        public bool Hostile(FactionId a, FactionId b) => Exists(a) && Exists(b) && IsHuman(a)!=IsHuman(b);
        public bool Eliminated(FactionId id) => ActiveFighterCount(id)==0 && !HasHqOrMilitaryBuilding(id);

        int HomeSector(FactionId id)
        {
            if(factions.Length==2) return id==FactionId.Player?0:sectors.Length-1;
            for(int i=0;i<PlayerCount;i++) if(PlayerAt(i)==id) return 2*i;
            for(int i=0;i<EnemyCount;i++) if(EnemyAt(i)==id) return 7-2*i;
            throw new ArgumentOutOfRangeException(nameof(id));
        }

        void SetupTeamMap()
        {
            for(int col=0;col<4;col++)
            for(int row=0;row<2;row++)
            {
                int x=6*col, z=8*row, s=2*col+row;
                var owner=row==0 ? PlayerAt(col) : EnemyAt(3-col);
                sectors[s]=new SectorState(s,x,col==3?24:x+5,z,row==0?7:14,Id(x+3,z+3),owner);
                AddDeposit(Id(x+1,z+1),0);
                AddDeposit(Id(x+5,z+1),1);
                AddDeposit(Id(x+1,z+5),2);
                if(owner==FactionId.None) continue;
                var store=CreateBuilding(BuildingKind.Store,owner,Id(x+3,z+3));
                for(int n=0;n<Rules.initialPeople;n++) SpawnCivilian(owner,DoorOf(store.Cell));
            }
        }

        void EvaluateTeams()
        {
            FactionId human=FactionId.None, enemy=FactionId.None;
            foreach(var f in factions)
            {
                if(Eliminated(f.Id)) continue;
                if(IsHuman(f.Id)) { if(human==FactionId.None) human=f.Id; }
                else if(enemy==FactionId.None) enemy=f.Id;
            }
            foreach(var f in factions)
            {
                if(!Eliminated(f.Id)) continue;
                var victor=IsHuman(f.Id)?enemy:human;
                if(victor==FactionId.None) continue;
                foreach(var s in sectors) if(s.Owner==f.Id) CaptureSector(s.Id,victor);
                foreach(var c in civilians) if(c.Owner==f.Id && c.IsActive) SendCivilianFleeing(c);
            }
            if(human!=FactionId.None && enemy!=FactionId.None) return;
            Outcome=enemy==FactionId.None?ZoneOutcome.Victory:ZoneOutcome.Defeat;
            OutcomeTick=Tick;
            OutcomeTriggeredCount++;
            Emit("ZoneEnded",enemy==FactionId.None?human:enemy,(int)Outcome,Outcome.ToString());
        }
    }
}
