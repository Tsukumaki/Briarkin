using Verse;

namespace Briarkin
{
    public class Gene_ParasiticBond : Gene
    {
        public override void PostAdd()
        {
            base.PostAdd();
            if (!pawn.health.hediffSet.HasHediff(DefsOf.Bri_ParasiticPower))
            {
                pawn.health.AddHediff(DefsOf.Bri_ParasiticPower);
            }
        }
    }
}
