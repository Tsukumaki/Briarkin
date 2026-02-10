using Verse;

namespace Briarkin
{
    public class Hediff_Hearthbloom : HediffWithComps
    {
        public override void PostRemoved()
        {
            base.PostRemoved();
            if (!pawn.health.hediffSet.HasHediff(DefsOf.Bri_Hearthbloom))
            {
                pawn.health.AddHediff(DefsOf.Bri_ArchiteExhaustion);
            }
        }

    }
}
