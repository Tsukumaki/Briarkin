using HarmonyLib;
using RimWorld;

namespace Briarkin
{
    [HarmonyPatch(typeof(SkillRecord), "Interval")]
    public static class SkillRecord_Interval_Patch
    {
        public static bool Prefix(SkillRecord __instance)
        {
            return !__instance.Pawn.HasGene(DefsOf.Bri_Entwined);
        }
    }
}
