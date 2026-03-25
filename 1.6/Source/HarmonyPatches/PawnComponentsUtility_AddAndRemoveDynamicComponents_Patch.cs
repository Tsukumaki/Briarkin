using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(PawnComponentsUtility), "AddAndRemoveDynamicComponents")]
    public static class PawnComponentsUtility_AddAndRemoveDynamicComponents_Patch
    {
        public static void Postfix(Pawn pawn)
        {
            if (pawn.kindDef == DefsOf.Bri_BriarBeast && pawn.Faction == Faction.OfPlayer)
            {
                pawn.drafter ??= new Pawn_DraftController(pawn);
                pawn.equipment ??= new Pawn_EquipmentTracker(pawn);
            }
        }
    }
}
