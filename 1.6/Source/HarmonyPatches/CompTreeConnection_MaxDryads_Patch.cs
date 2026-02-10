using HarmonyLib;
using RimWorld;

namespace Briarkin
{
    [HarmonyPatch(typeof(CompTreeConnection), "MaxDryads", MethodType.Getter)]
    public static class CompTreeConnection_MaxDryads_Patch
    {
        public static bool Prefix(CompTreeConnection __instance, ref int __result)
        {
            if (__instance.parent.def == DefsOf.Bri_GauranlenBlossom)
            {
                __result = 4;
                return false;
            }

            return true;
        }
    }
}
