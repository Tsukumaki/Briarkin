using HarmonyLib;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(HediffSet), "AddDirect")]
    public static class HediffSet_AddDirect_Patch
    {
        [HarmonyPriority(int.MaxValue)]
        private static bool Prefix(HediffSet __instance, Pawn ___pawn, Hediff hediff)
        {
            if (___pawn.IsImmuneTo(hediff.def))
            {
                return false;
            }
            return true;
        }
    }
}
