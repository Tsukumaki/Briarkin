using RimWorld;
using Verse;
using Verse.AI;

namespace Briarkin
{
    public class CompProperties_RainHealWaterBubble : CompProperties
    {
        public CompProperties_RainHealWaterBubble()
        {
            compClass = typeof(CompRainHealWaterBubble);
        }
    }

    public class CompRainHealWaterBubble : ThingComp
    {
        private int tickCounter;

        public override void CompTick()
        {
            base.CompTick();
            tickCounter++;
            if (tickCounter < 60)
            {
                return;
            }
            tickCounter = 0;
            var pawn = parent as Pawn;
            if (pawn.Map == null || !pawn.Spawned)
            {
                return;
            }

            if (!pawn.Map.IsRaining())
            {
                return;
            }

            var waterBubbleRecord = pawn.health.hediffSet.GetBodyPartRecord(DefsOf.Bri_BeastWaterBubble);
            if (pawn.health.hediffSet.PartIsMissing(waterBubbleRecord))
            {
                pawn.health.RestorePart(waterBubbleRecord);
            }
        }
    }
}
