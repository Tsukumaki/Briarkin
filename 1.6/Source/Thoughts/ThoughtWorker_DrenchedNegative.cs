using RimWorld;
using Verse;

namespace Briarkin
{
    public class ThoughtWorker_DrenchedNegative : ThoughtWorker
    {
        public override ThoughtState CurrentStateInternal(Pawn p)
        {
            bool isDrenched = p.health.hediffSet.HasHediff(DefsOf.Bri_Drenched);
            bool isHydrophilic = p.HasGene(DefsOf.Bri_Hydrophilic);

            if (isDrenched && !isHydrophilic)
            {
                return ThoughtState.ActiveAtStage(0);
            }

            return ThoughtState.Inactive;
        }
    }
}
