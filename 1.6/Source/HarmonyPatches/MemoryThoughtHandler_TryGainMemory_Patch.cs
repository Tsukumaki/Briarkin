using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(MemoryThoughtHandler), "TryGainMemory", new[] { typeof(ThoughtDef), typeof(Pawn), typeof(Precept) })]
    public static class MemoryThoughtHandler_TryGainMemory_Patch
    {
        public static void Prefix(ref ThoughtDef def, Pawn ___pawn)
        {
            if (def == ThoughtDefOf.SoakingWet && ___pawn.HasGene(DefsOf.Bri_Hydrophilic))
            {
                def = DefsOf.Bri_SoakingWetWeather;
            }
        }
    }
}
