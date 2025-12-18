using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(MemoryThoughtHandler), "TryGainMemory", new[] { typeof(ThoughtDef), typeof(Pawn), typeof(Precept) })]
    public static class MemoryThoughtHandler_TryGainMemory_Patch
    {
        public static bool Prefix(ref ThoughtDef def, Pawn ___pawn)
        {
            if (def == ThoughtDefOf.SoakingWet && ___pawn.HasGene(DefsOf.Bri_Hydrophilic) == true)
            {
                return false;
            }
            return true;
        }
    }
}
