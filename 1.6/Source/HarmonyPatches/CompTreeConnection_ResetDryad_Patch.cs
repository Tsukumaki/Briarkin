using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(CompTreeConnection), "ResetDryad")]
    public static class CompTreeConnection_ResetDryad_Patch
    {
        public static void Postfix(CompTreeConnection __instance, Pawn dryad)
        {
            if (__instance.parent.def == DefsOf.Bri_GauranlenBlossom && !__instance.Connected)
            {
                var blossomComp = __instance.parent.GetComp<CompGauranlenBlossom>();
                if (blossomComp != null)
                {
                    Faction targetFaction = blossomComp.GetDryadFaction();
                    if (dryad.Faction != targetFaction)
                    {
                        dryad.SetFaction(targetFaction);
                    }
                }
            }
        }
    }
}
