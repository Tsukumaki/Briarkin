using RimWorld;
using Verse;

namespace Briarkin
{
    public class CompProperties_AbilityShatterspleen : CompProperties_AbilityEffect
    {
        public CompProperties_AbilityShatterspleen()
        {
            compClass = typeof(CompAbilityEffect_Shatterspleen);
        }
    }

    public class CompAbilityEffect_Shatterspleen : CompAbilityEffect
    {
        public new CompProperties_AbilityShatterspleen Props => (CompProperties_AbilityShatterspleen)props;

        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            Pawn caster = parent.pawn;
            Messages.Message("Bri_ShatterspleenActivated".Translate(caster.LabelShort), caster, MessageTypeDefOf.NegativeEvent);
            caster.DoShatterspleenExplosion();
            caster.Kill(null);
            caster.MakeDessicatedCorpse();
        }
    }
}
