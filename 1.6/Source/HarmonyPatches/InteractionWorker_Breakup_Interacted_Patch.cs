using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(InteractionWorker_Breakup), nameof(InteractionWorker_Breakup.Interacted))]
    public static class InteractionWorker_Breakup_Interacted_Patch
    {
        public static bool Prefix(Pawn initiator, Pawn recipient)
        {
            if (initiator.IsInParasiticBondWith(recipient) || recipient.IsInParasiticBondWith(initiator))
            {
                return false;
            }
            return true;
        }
    }
}
