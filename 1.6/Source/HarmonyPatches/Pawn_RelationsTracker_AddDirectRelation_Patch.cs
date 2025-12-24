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
            if (CanHaveRelationship(__instance.pawn, def, otherPawn) == false || CanHaveRelationship(otherPawn, def, __instance.pawn) == false)
            {
                return false;
            }
            return true;
        }

        private static bool CanHaveRelationship(Pawn pawn, PawnRelationDef def, Pawn otherPawn)
        {
            if (pawn.HasGene(DefsOf.Bri_Entwined))
            {
                if (def == DefsOf.Bri_ParasiticBondRel || def == PawnRelationDefOf.Lover)
                {
                    var hostHediff = pawn.health.hediffSet.GetFirstHediffOfDef(DefsOf.Bri_ParasiticBondHediff) as Hediff_ParasiticBondHost;
                    if (hostHediff != null && hostHediff.master == otherPawn)
                    {
                        Utils.Log($"[Briarkin] Allowed {pawn.Name} to form {def.defName} relationship with {otherPawn.Name} because they have the Entwined gene and are bonded.");
                        return true;
                    }
                }
                Utils.Log($"[Briarkin] Prevented {pawn.Name} from forming {def.defName} relationship with {otherPawn.Name} because they have the Entwined gene.");
                return false;
            }
            return true;
        }
    }
}
