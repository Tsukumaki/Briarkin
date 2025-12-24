using RimWorld;
using Verse;

namespace Briarkin
{
    public class ThoughtWorker_SoakingWetPositive : ThoughtWorker
    {
        public override ThoughtState CurrentStateInternal(Pawn p)
        {
            return p.health.hediffSet.HasHediff(DefsOf.Bri_Drenched) && p.HasGene(DefsOf.Bri_Hydrophilic) && p.needs.mood.thoughts.memories.GetFirstMemoryOfDef(DefsOf.Bri_SoakingWetWeather) is null;
        }
    }
}
