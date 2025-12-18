using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(Pawn_RelationsTracker), "AddDirectRelation")]
    public static class Pawn_RelationsTracker_AddDirectRelation_Patch
    {
        public static bool Prefix(Pawn_RelationsTracker __instance, PawnRelationDef def, Pawn otherPawn)
        {
            Pawn pawn = __instance.pawn;
            if (pawn.HasGene(DefsOf.Bri_Entwined) == true)
            {
                if (def == DefsOf.Bri_ParasiticBondRel)
                {
                    var hostHediff = otherPawn.health.hediffSet.GetFirstHediffOfDef(DefsOf.Bri_ParasiticBondHediff) as Hediff_ParasiticBondHost;
                    if (hostHediff != null && hostHediff.master == pawn) return true;
                }

                return false;
            }
            return true;
        }
    }
}
