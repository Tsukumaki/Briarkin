using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(Alert_ConnectedPawnNotAssignedToPlantCutting), "GetTargets")]
    public static class Alert_ConnectedPawnNotAssignedToPlantCutting_GetTargets_Patch
    {
        public static void Postfix(Alert_ConnectedPawnNotAssignedToPlantCutting __instance)
        {
            __instance.targets.RemoveAll(t =>
            {
                Pawn pawn = t.Thing as Pawn;
                if (pawn == null) return false;
                return pawn.connections?.ConnectedThings?.Any(
                    c => c?.def == DefsOf.Bri_GauranlenBlossom) ?? false;
            });
        }
    }
}
