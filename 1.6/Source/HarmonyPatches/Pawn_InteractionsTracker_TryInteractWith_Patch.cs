using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(Pawn_InteractionsTracker), "TryInteractWith")]
    public static class Pawn_InteractionsTracker_TryInteractWith_Patch
    {
        public static void Postfix(Pawn_InteractionsTracker __instance, Pawn recipient, InteractionDef intDef, bool __result)
        {
            if (!__result) return;
            Pawn initiator = __instance.pawn;
            if (intDef == InteractionDefOf.Chitchat || intDef == InteractionDefOf.DeepTalk || intDef == InteractionDefOf.BuildRapport)
            {
                ApplyAddiction(initiator, recipient, false);
                ApplyAddiction(recipient, initiator, false);
            }
        }
        public static void ApplyAddiction(Pawn source, Pawn addict, bool lovin)
        {
            var addiction = addict.GetAddictionHediff();
            if (addiction != null && addiction.master == source)
            {
                addiction.NotifyInteraction(lovin);
            }
        }
    }
}
