using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(Thought_SituationalSocial), nameof(Thought_SituationalSocial.OpinionOffset))]
    public static class Thought_SituationalSocial_OpinionOffset_Patch
    {
        public static void Postfix(Thought_SituationalSocial __instance, ref float __result)
        {
            if (__instance.def == DefsOf.Pretty && __instance.otherPawn?.genes != null && __instance.otherPawn.genes.HasActiveGene(DefsOf.Bri_UnnaturalBeauty))
            {
                float beauty = __instance.otherPawn.GetStatValue(StatDefOf.PawnBeauty);
                if (beauty > 2f)
                {
                    __result += (beauty - 2f) * 20f;
                }
            }
        }
    }
}
