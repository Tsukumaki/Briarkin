using RimWorld;
using Verse;

namespace Briarkin
{
    public class IngestionOutcomeDoer_SeedOfYouth : IngestionOutcomeDoer
    {
        public override void DoIngestionOutcomeSpecial(Pawn pawn, Thing ingested, int ingestedCount)
        {
            if (pawn.HasGene(DefsOf.Bri_Photogenic) == true)
            {
                pawn.ageTracker.AgeBiologicalTicks = (long)(20 * 3600000);
                pawn.health.hediffSet.hediffs.RemoveAll(h => h.def.chronic);
                Messages.Message("Bri_SeedOfYouthUsed".Translate(pawn.LabelShort), pawn, MessageTypeDefOf.PositiveEvent);
            }
            else
            {
                pawn.health.AddHediff(HediffDefOf.ToxicBuildup, null, new DamageInfo?(new DamageInfo(DamageDefOf.Deterioration, 1.0f)));
                Messages.Message("Bri_SeedOfYouthFailed".Translate(pawn.LabelShort), pawn, MessageTypeDefOf.NegativeEvent);
            }
        }
    }
}
