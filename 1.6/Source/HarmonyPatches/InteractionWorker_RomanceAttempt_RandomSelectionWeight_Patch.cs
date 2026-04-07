using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(InteractionWorker_RomanceAttempt), "RandomSelectionWeight")]
    public static class InteractionWorker_RomanceAttempt_RandomSelectionWeight_Patch
    {
        public static void Postfix(Pawn initiator, Pawn recipient, ref float __result)
        {
            if (__result > 0f && !initiator.IsInParasiticBondWith(recipient) && initiator.GetParasite() != null)
            {
                __result = 0f;
            }
        }
    }
}
