using HarmonyLib;
using RimWorld;

namespace Briarkin
{
    [HarmonyPatch(typeof(Pawn_NeedsTracker), "ShouldHaveNeed")]
    public static class Pawn_NeedsTracker_ShouldHaveNeed_Patch
    {
        public static bool Prefix(Pawn_NeedsTracker __instance, ref bool __result)
        {
            if (__instance.pawn.HasGene(DefsOf.Bri_Entwined) == true)
            {
                __result = false;
                return false;
            }
            return true;
        }
    }
}
