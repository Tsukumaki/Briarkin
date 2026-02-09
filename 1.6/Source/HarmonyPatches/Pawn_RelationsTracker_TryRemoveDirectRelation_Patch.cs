using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(Pawn_RelationsTracker), "TryRemoveDirectRelation")]
    public static class Pawn_RelationsTracker_TryRemoveDirectRelation_Patch
    {
        public static bool Prefix(Pawn_RelationsTracker __instance, PawnRelationDef def, Pawn otherPawn)
        {
            if (def == PawnRelationDefOf.Lover || def == PawnRelationDefOf.Fiance || def == PawnRelationDefOf.Spouse)
            {
                if (__instance.pawn.IsInParasiticBondWith(otherPawn) || otherPawn.IsInParasiticBondWith(__instance.pawn))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
