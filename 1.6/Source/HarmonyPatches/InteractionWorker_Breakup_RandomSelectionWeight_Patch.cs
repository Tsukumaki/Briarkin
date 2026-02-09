using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(InteractionWorker_Breakup), nameof(InteractionWorker_Breakup.RandomSelectionWeight))]
    public static class InteractionWorker_Breakup_RandomSelectionWeight_Patch
    {
        public static void Postfix(ref float __result, Pawn initiator, Pawn recipient)
        {
            if (__result > 0f && (initiator.IsInParasiticBondWith(recipient) || recipient.IsInParasiticBondWith(initiator)))
            {
                __result = 0f;
            }
        }
    }
}
