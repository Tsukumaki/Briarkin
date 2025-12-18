using RimWorld;
using Verse;

namespace Briarkin
{
    public class CompProperties_AbilityEntwine : CompProperties_AbilityEffect
    {
        public CompProperties_AbilityEntwine()
        {
            compClass = typeof(CompAbilityEffect_Entwine);
        }
    }

    public class CompAbilityEffect_Entwine : CompAbilityEffect
    {
        public new CompProperties_AbilityEntwine Props => (CompProperties_AbilityEntwine)props;

        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            Pawn victim = target.Pawn;
            if (victim.IsInParasiticBondWith(parent.pawn))
            {
                Messages.Message("Bri_EntwineTransform".Translate(victim.LabelShort, parent.pawn.LabelShort), victim, MessageTypeDefOf.PositiveEvent);
                var caster = parent.pawn;
                victim.genes.SetXenotype(DefsOf.Bri_EntwinedThrall);
                victim.genes.xenotypeName = caster.genes.xenotypeName;
                victim.genes.iconDef = caster.genes.iconDef;
            }
            else
            {
                victim.health.AddHediff(DefsOf.Bri_EntwineHediff);
            }
        }
    }
}
