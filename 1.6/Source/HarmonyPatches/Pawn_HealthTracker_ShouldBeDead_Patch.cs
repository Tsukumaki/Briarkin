using HarmonyLib;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(Pawn_HealthTracker), "ShouldBeDead")]
    public static class Pawn_HealthTracker_ShouldBeDead_Patch
    {
        public static void Postfix(Pawn_HealthTracker __instance, Pawn ___pawn, ref bool __result)
        {
            if (!__result || ___pawn.kindDef != DefsOf.Bri_BriarBeast)
            {
                return;
            }

            var corePart = ___pawn.RaceProps.body.corePart;
            if (PawnCapacityUtility.CalculatePartEfficiency(__instance.hediffSet, corePart) > 0.0001f)
            {
                __result = false;
            }
        }
    }
}
