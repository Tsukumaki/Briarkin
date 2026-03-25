using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(Pawn), "IsColonySubhumanPlayerControlled", MethodType.Getter)]
    public static class Pawn_IsColonySubhumanPlayerControlled_Patch
    {
        public static void Postfix(Pawn __instance, ref bool __result)
        {
            if (!__result && __instance.Spawned && __instance.kindDef == DefsOf.Bri_BriarBeast && __instance.Faction == Faction.OfPlayer)
            {
                __result = true;
            }
        }
    }
}
