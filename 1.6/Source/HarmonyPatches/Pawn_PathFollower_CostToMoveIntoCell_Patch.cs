using System;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace Briarkin
{
    [HarmonyPatch(typeof(Pawn_PathFollower), "CostToMoveIntoCell", new[] { typeof(Pawn), typeof(IntVec3) })]
    public static class Pawn_PathFollower_CostToMoveIntoCell_Patch
    {
        public static void Postfix(Pawn pawn, IntVec3 c, ref float __result)
        {
            if (pawn.HasGene(DefsOf.Bri_Hydrophilic))
            {
                TerrainDef terrain = c.GetTerrain(pawn.Map);
                if (terrain == TerrainDefOf.Mud || terrain.IsWater)
                {
                    if (__result > 0)
                    {
                        int costReduction = terrain.pathCost;
                        if (costReduction > 0) __result = Math.Max(__result - costReduction, 0);
                    }
                }
            }
        }
    }
}
