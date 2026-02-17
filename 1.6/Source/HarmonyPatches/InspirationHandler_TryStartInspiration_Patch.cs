using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(InspirationHandler), "TryStartInspiration")]
    public static class InspirationHandler_TryStartInspiration_Patch
    {
        public static bool Prefix(InspirationHandler __instance, ref bool __result)
        {
            if (__instance.pawn.HasGene(DefsOf.Bri_Entwined))
            {
                __result = false;
                return false;
            }
            return true;
        }
    }
}
