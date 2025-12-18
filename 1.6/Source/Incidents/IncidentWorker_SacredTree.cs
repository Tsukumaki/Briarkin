using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI.Group;

namespace Briarkin
{
    public class IncidentWorker_SacredTree : IncidentWorker
    {
        public override bool TryExecuteWorker(IncidentParms parms)
        {
            Map map = (Map)parms.target;
            if (!CellFinder.TryFindRandomCell(map, (IntVec3 x) => IsValidSacredTreeCell(x, map, checkFertility: true), out IntVec3 cell))
            {
                if (!CellFinder.TryFindRandomCell(map, (IntVec3 x) => IsValidSacredTreeCell(x, map, checkFertility: false), out cell))
                {
                    return false;
                }
            }

            var tree = GenSpawn.Spawn(DefsOf.Bri_SacredTree, cell, map) as Plant_SacredTree;
            tree.Growth = 1f;
            List<Pawn> pawns = new List<Pawn>();
            for (int i = 0; i < 6; i++)
            {
                IntVec3 spawnLoc = CellFinder.RandomClosewalkCellNear(cell, map, 4);
                Pawn p = PawnGenerator.GeneratePawn(PawnKindDefOf.AncientSoldier, Faction.OfAncients);

                p.genes.SetXenotype(DefsOf.Bri_EntwinedThrall);

                EquipHood(p);
                GenSpawn.Spawn(p, spawnLoc, map);
                pawns.Add(p);
            }

            LordMaker.MakeNewLord(Faction.OfAncients, new LordJob_SacredTreeWorship(tree), map, pawns);
            SendStandardLetter(parms, tree);
            return true;
        }

        private bool IsValidSacredTreeCell(IntVec3 x, Map map, bool checkFertility)
        {
            if (!x.Standable(map))
            {
                return false;
            }
            int distToEdge = x.DistanceToEdge(map);
            if (distToEdge < 6 || distToEdge > 10)
            {
                return false;
            }
            if (!GenRadial.RadialCellsAround(x, 3f, useCenter: true).All((IntVec3 c) => c.Standable(map)))
            {
                return false;
            }
            if (!checkFertility)
            {
                return true;
            }
            return x.GetFertility(map) >= 0.5f;
        }

        private void EquipHood(Pawn pawn)
        {
            for (int i = pawn.apparel.WornApparel.Count - 1; i >= 0; i--)
            {
                Apparel apparel = pawn.apparel.WornApparel[i];
                if (PawnApparelGenerator.IsHeadgear(apparel.def))
                {
                    pawn.apparel.Remove(apparel);
                    apparel.Destroy();
                }
            }
            Apparel hood = (Apparel)ThingMaker.MakeThing(DefsOf.Apparel_HatHood, ThingDefOf.Cloth);
            if (ApparelUtility.HasPartsToWear(pawn, hood.def) && hood.PawnCanWear(pawn))
            {
                pawn.apparel.Wear(hood, dropReplacedApparel: false);
            }
        }
    }
}
