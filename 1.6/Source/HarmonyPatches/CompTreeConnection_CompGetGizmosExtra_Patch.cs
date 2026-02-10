using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(CompTreeConnection), "CompGetGizmosExtra")]
    public static class CompTreeConnection_CompGetGizmosExtra_Patch
    {
        public static IEnumerable<Gizmo> Postfix(IEnumerable<Gizmo> values, CompTreeConnection __instance)
        {
            foreach (Gizmo gizmo in values)
            {
                if (__instance.parent.def == DefsOf.Bri_GauranlenBlossom && gizmo is Gizmo_PruningConfig)
                {
                    continue;
                }
                yield return gizmo;
            }
        }
    }
}
