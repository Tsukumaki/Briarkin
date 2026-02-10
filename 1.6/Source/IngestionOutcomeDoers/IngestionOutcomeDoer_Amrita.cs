using RimWorld;
using Verse;

namespace Briarkin
{
    public class IngestionOutcomeDoer_Amrita : IngestionOutcomeDoer
    {
        public override void DoIngestionOutcomeSpecial(Pawn pawn, Thing ingested, int ingestedCount)
        {
            var exhaustion = pawn.health.hediffSet.GetFirstHediffOfDef(DefsOf.Bri_ArchiteExhaustion);
            if (exhaustion != null)
            {
                pawn.health.RemoveHediff(exhaustion);
            }

            var existing = pawn.health.hediffSet.GetFirstHediffOfDef(DefsOf.Bri_Hearthbloom);
            if (existing != null)
            {
                existing.Severity = 1f;
            }
            else
            {
                pawn.health.AddHediff(DefsOf.Bri_Hearthbloom);
            }
        }
    }
}
