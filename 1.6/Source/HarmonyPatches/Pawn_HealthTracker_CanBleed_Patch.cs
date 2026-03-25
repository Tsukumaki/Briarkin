using HarmonyLib;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(Pawn_HealthTracker), "CanBleed", MethodType.Getter)]
    public static class Pawn_HealthTracker_CanBleed_Patch
    {
        public static void Postfix(Pawn_HealthTracker __instance, ref bool __result)
        {
            if (__result && __instance.pawn.kindDef == DefsOf.Bri_BriarBeast)
            {
                __result = false;
            }
        }
    }
}
