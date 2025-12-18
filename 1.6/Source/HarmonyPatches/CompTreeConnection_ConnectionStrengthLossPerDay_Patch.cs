using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(CompTreeConnection), "ConnectionStrengthLossPerDay", MethodType.Getter)]
    public static class CompTreeConnection_ConnectionStrengthLossPerDay_Patch
    {
        public static bool Prefix(CompTreeConnection __instance, ref float __result)
        {
            Pawn connector = __instance.ConnectedPawn;
            if (connector != null && connector.HasGene(DefsOf.Bri_ParasiticBond) == true)
            {
                __result = 0f;
                return false;
            }
            return true;
        }
    }
}
