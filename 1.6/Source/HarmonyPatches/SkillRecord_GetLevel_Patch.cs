using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(SkillRecord), nameof(SkillRecord.GetLevel))]
    public static class SkillRecord_GetLevel_Patch
    {
        public static void Postfix(SkillRecord __instance, ref int __result)
        {
            if (__result <= 0)
            {
                return;
            }

            Pawn pawn = __instance.Pawn;
            if (pawn.HasPheromoneWithdrawal())
            {
                if (__instance.def == SkillDefOf.Social)
                {
                    __result -= 12;
                }
                else
                {
                    __result -= 6;
                }
                if (__result < 0)
                {
                    __result = 0;
                }
            }
        }
    }
}
