using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(WorkGiver_PruneGauranlenTree), "HasJobOnThing")]
    public static class WorkGiver_PruneGauranlenTree_HasJobOnThing_Patch
    {
        public static bool Prefix(Thing t, ref bool __result)
        {
            if (t.def == DefsOf.Bri_GauranlenBlossom)
            {
                __result = false;
                return false;
            }

            return true;
        }
    }
}
