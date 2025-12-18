using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(FoodUtility), "IsAcceptablePreyFor")]
    public static class FoodUtility_IsAcceptablePreyFor_Patch
    {
        public static void Postfix(Pawn predator, Pawn prey, ref bool __result)
        {
            if (__result)
            {
                if (predator.HasPermanentPheromoneAddiction())
                {
                    __result = false;
                }
            }
        }
    }
}
