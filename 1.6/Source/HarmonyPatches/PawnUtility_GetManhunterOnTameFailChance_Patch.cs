using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(PawnUtility), "GetManhunterOnTameFailChance", new[] { typeof(Pawn) })]
    public static class PawnUtility_GetManhunterOnTameFailChance_Patch
    {
        public static void Postfix(Pawn pawn, ref float __result)
        {
            if (__result > 0f)
            {
                if (pawn.HasPermanentPheromoneAddiction())
                {
                    __result = 0f;
                }
            }
        }
    }
}
