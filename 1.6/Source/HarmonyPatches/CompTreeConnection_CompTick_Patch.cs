using HarmonyLib;
using RimWorld;

namespace Briarkin
{
    [HarmonyPatch(typeof(CompTreeConnection), "CompTick")]
    public static class CompTreeConnection_CompTick_Patch
    {
        public static void Postfix(CompTreeConnection __instance)
        {
            if (__instance.parent.def == DefsOf.Bri_GauranlenBlossom)
            {
                __instance.ConnectionStrength = 1.0f;
                __instance.DesiredConnectionStrength = 1.0f;
            }
        }
    }
}
