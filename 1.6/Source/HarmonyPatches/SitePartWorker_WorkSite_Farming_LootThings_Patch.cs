using HarmonyLib;
using RimWorld;
using System.Collections.Generic;

namespace Briarkin
{
    [HarmonyPatch(typeof(SitePartWorker_WorkSite_Farming), "LootThings")]
    public static class SitePartWorker_WorkSite_Farming_LootThings_Patch
    {
        public static IEnumerable<SitePartWorker_WorkSite.CampLootThingStruct> Postfix(IEnumerable<SitePartWorker_WorkSite.CampLootThingStruct> __result)
        {
            foreach (var v in __result)
            {
                if (v.thing != DefsOf.Bri_Amrita)
                {
                    yield return v;
                }
            }
        }
    }
}
