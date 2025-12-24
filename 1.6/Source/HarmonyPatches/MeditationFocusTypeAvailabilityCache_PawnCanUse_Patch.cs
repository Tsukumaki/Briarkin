using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(MeditationFocusTypeAvailabilityCache), "PawnCanUseInt")]
    public static class MeditationFocusTypeAvailabilityCache_PawnCanUse_Patch
    {
        public static void Postfix(Pawn p, MeditationFocusDef type, ref bool __result)
        {
            if (__result is false && p.HasGene(DefsOf.Bri_Photogenic))
            {
                __result = true;
            }
        }

    }

    [HarmonyPatch(typeof(MeditationFocusDef), nameof(MeditationFocusDef.EnablingThingsExplanation))]
    public static class MeditationFocusDef_EnablingThingsExplanation_Patch
    {
        public static void Postfix(Pawn pawn, MeditationFocusDef __instance, ref string __result)
        {
            if (pawn.HasGene(DefsOf.Bri_Photogenic))
            {
                if (__result.Length > 0)
                {
                    __result += "\n";
                }
                __result += "  - " + "Bri_PhotogenicGene".Translate();
            }
        }
    }
}
