using HarmonyLib;
using UnityEngine;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(HediffSet), "CalculatePain")]
    public static class HediffSet_CalculatePain_Patch
    {
        public static void Postfix(HediffSet __instance, ref float __result)
        {
            if (__instance.pawn.kindDef == DefsOf.Bri_BriarBeast)
            {
                __result = 0f;
                return;
            }
            if (__result > 0f && __instance.pawn.TryGetBondCount(out int bondCount) && bondCount > 0)
            {
                float reduction = 0.02f * bondCount;
                __result = Mathf.Max(0f, __result - reduction);
            }
        }
    }
}
