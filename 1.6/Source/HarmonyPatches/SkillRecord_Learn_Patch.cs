using HarmonyLib;
using RimWorld;

namespace Briarkin
{
    [HarmonyPatch(typeof(SkillRecord), "Learn")]
    public static class SkillRecord_Learn_Patch
    {
        public static bool Prefix(SkillRecord __instance)
        {
            return !__instance.Pawn.HasGene(DefsOf.Bri_Entwined) == true;
        }
    }
}
