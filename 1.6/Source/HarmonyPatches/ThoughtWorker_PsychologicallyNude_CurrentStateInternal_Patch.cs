using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(ThoughtWorker_PsychologicallyNude), "CurrentStateInternal")]
    public static class ThoughtWorker_PsychologicallyNude_CurrentStateInternal_Patch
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
