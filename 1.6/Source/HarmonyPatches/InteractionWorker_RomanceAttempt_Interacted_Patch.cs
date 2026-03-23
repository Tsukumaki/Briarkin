using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(InteractionWorker_RomanceAttempt), "Interacted")]
    public static class InteractionWorker_RomanceAttempt_Interacted_Patch
    {
        public static void Postfix(Pawn initiator, Pawn recipient, List<RulePackDef> extraSentencePacks)
        {
            if (extraSentencePacks.Contains(RulePackDefOf.Sentence_RomanceAttemptAccepted))
            {
                Utils.HandleRomanceOrLovin(initiator, recipient);
            }
        }
    }
}
