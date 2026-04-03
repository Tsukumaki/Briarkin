using HarmonyLib;
using RimWorld;

namespace Briarkin
{
    [HarmonyPatch(typeof(Building_Door), nameof(Building_Door.SlowsPawns), MethodType.Getter)]
    public static class Building_Door_SlowsPawns_Patch
    {
        public static void Postfix(Building_Door __instance, ref bool __result)
        {
            if (__instance.def == DefsOf.Bri_FernCurl)
            {
                __result = false;
            }
        }
    }
}
