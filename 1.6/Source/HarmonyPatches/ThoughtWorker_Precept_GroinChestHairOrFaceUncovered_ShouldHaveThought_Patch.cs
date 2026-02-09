using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(ThoughtWorker_Precept_GroinChestHairOrFaceUncovered), nameof(ThoughtWorker_Precept_GroinChestHairOrFaceUncovered.ShouldHaveThought))]
    public static class ThoughtWorker_Precept_GroinChestHairOrFaceUncovered_ShouldHaveThought_Patch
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
