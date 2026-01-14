using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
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
