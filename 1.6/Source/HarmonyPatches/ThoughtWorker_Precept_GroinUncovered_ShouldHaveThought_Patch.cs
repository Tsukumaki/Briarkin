using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(ThoughtWorker_Precept_GroinUncovered), nameof(ThoughtWorker_Precept_GroinUncovered.ShouldHaveThought))]
    public static class ThoughtWorker_Precept_GroinUncovered_ShouldHaveThought_Patch
    {
        public static void Postfix(Pawn p, ref ThoughtState __result)
        {
            if (__result.Active && p.HasGene(DefsOf.Bri_UnnaturalBeauty))
            {
                __result = ThoughtState.Inactive;
            }
        }
    }
}
