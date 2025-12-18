using HarmonyLib;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(Pawn_HealthTracker), nameof(Pawn_HealthTracker.RemoveHediff))]
    public static class Pawn_HealthTracker_RemoveHediff_Patch
    {
        [HarmonyPriority(Priority.High)]
        public static bool Prefix(Pawn_HealthTracker __instance, Hediff hediff)
        {
            if (hediff is Hediff_PheromoneAddiction addiction && addiction.IsPermanent)
            {
                return false;
            }
            return true;
        }
    }
}
