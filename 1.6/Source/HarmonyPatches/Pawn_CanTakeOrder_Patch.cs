using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(Pawn), "CanTakeOrder", MethodType.Getter)]
    public static class Pawn_CanTakeOrder_Patch
    {
        public static void Postfix(Pawn __instance, ref bool __result)
        {
            if (!__result && __instance.kindDef == DefsOf.Bri_BriarBeast && __instance.Faction == Faction.OfPlayer)
            {
                __result = true;
            }
        }
    }
}
