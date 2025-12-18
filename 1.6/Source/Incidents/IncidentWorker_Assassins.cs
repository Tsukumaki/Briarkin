using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI.Group;

namespace Briarkin
{
    public class IncidentWorker_Assassins : IncidentWorker
    {
        public override bool CanFireNowSub(IncidentParms parms)
        {
            if (!base.CanFireNowSub(parms)) return false;
            Map map = (Map)parms.target;
            return map.mapPawns.FreeColonists.Any(p => p.genes?.Xenotype == DefsOf.Bri_Briarkin);
        }

        public override bool TryExecuteWorker(IncidentParms parms)
        {
            Map map = (Map)parms.target;
            if (!RCellFinder.TryFindRandomPawnEntryCell(out IntVec3 spawnCenter, map, CellFinder.EdgeRoadChance_Hostile))
            {
                return false;
            }
            Faction faction = Find.FactionManager.RandomEnemyFaction(false, false, true);
            if (faction == null)
            {
                return false;
            }
            List<Pawn> pawns = new List<Pawn>();
            int points = (int)parms.points;
            int pawnCount = UnityEngine.Mathf.Clamp(points / 300, 3, 10); 

            for (int i = 0; i < pawnCount; i++)
            {
                Pawn p = PawnGenerator.GeneratePawn(new PawnGenerationRequest(DefsOf.Mercenary_Elite, faction, PawnGenerationContext.NonPlayer, -1, true));
                GenSpawn.Spawn(p, spawnCenter, map);
                pawns.Add(p);
            }
            List<Thing> targets = new List<Thing>();
            foreach (Pawn p in map.mapPawns.AllPawns)
            {
                if (p?.genes?.Xenotype == DefsOf.Bri_Briarkin && p.Spawned && !p.Dead && p.Faction == Faction.OfPlayer)
                {
                    targets.Add(p);
                }
            }
            
            LordJob_Assassins lordJob = new LordJob_Assassins(faction, targets);
            LordMaker.MakeNewLord(faction, lordJob, map, pawns);
            return true;
        }
    }

}
