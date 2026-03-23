using RimWorld;
using UnityEngine;
using Verse;

namespace Briarkin
{
    public class CompProperties_AbilityReleasePheromones : CompProperties_AbilityEffect
    {
        public CompProperties_AbilityReleasePheromones()
        {
            compClass = typeof(CompAbilityEffect_ReleasePheromones);
        }
    }

    [HotSwappable]
    public class CompAbilityEffect_ReleasePheromones : CompAbilityEffect
    {
        public new CompProperties_AbilityReleasePheromones Props => (CompProperties_AbilityReleasePheromones)props;

        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            Pawn caster = parent.pawn;
            Map map = caster.Map;

            var radius = parent.verb.verbProps.range;
            for (float x = -radius; x <= radius; x += 1f)
            {
                for (float z = -radius; z <= radius; z += 1f)
                {
                    float distance = Mathf.Sqrt(x * x + z * z);
                    if (distance > radius) continue;

                    IntVec3 cell = caster.Position + new IntVec3(Mathf.RoundToInt(x), 0, Mathf.RoundToInt(z));
                    if (!cell.InBounds(map)) continue;
                    Vector3 pos = cell.ToVector3Shifted() + new Vector3(
                        Rand.Range(-0.3f, 0.3f),
                        0f,
                        Rand.Range(-0.3f, 0.3f)
                    );

                    var fleckData = FleckMaker.GetDataStatic(pos, map, FleckDefOf.DustPuffThick, 3f);
                    fleckData.rotationRate = Rand.Range(-30f, 30f);
                    fleckData.instanceColor = new ColorInt(255, 20, 147).ToColor;
                    fleckData.solidTimeOverride = 60f;
                    map.flecks.CreateFleck(fleckData);
                }
            }
            Utils.Log($"Release Pheromones ability activated by {caster.LabelShort} at {caster.Position} with radius {radius}.");

            foreach (Thing thing in GenRadial.RadialDistinctThingsAround(caster.Position, map, radius, true))
            {
                if (thing is Pawn pawn && pawn != caster && !pawn.HasGene(DefsOf.Bri_Photogenic))
                {
                    Utils.Log($"Applying pheromone addiction to {pawn.LabelShort} from {caster.LabelShort}.");

                    if (pawn.HasPermanentPheromoneAddiction())
                    {
                        Utils.Log($"{pawn.LabelShort} already has a permanent pheromone addiction. Skipping.");
                        continue;
                    }

                    if (!pawn.CanReceivePheromoneAddictionFrom(caster))
                    {
                        Utils.Log($"{pawn.LabelShort} cannot receive pheromone addiction from {caster.LabelShort} due to existing parasite.");
                        continue;
                    }

                    if (pawn.IsPheromoneAddictedTo(caster))
                    {
                        Utils.Log($"{pawn.LabelShort} is already addicted to {caster.LabelShort}. Skipping.");
                        continue;
                    }

                    Hediff_PheromoneAddiction addiction = (Hediff_PheromoneAddiction)HediffMaker.MakeHediff(DefsOf.Bri_PheromoneAddiction, pawn);
                    addiction.master = caster;
                    pawn.health.AddHediff(addiction);

                    if (pawn.Faction != null && pawn.Faction != caster.Faction)
                    {
                        int opinionOffset = -30;
                        pawn.Faction.TryAffectGoodwillWith(caster.Faction, opinionOffset, canSendMessage: true, canSendHostilityLetter: true);
                        Utils.Log($"Applied -30 goodwill to {pawn.Faction.Name} from {caster.Faction.Name} due to pheromone exposure on {pawn.LabelShort}.");
                    }

                    if (caster.HasGene(DefsOf.Bri_ParasiticBond) && pawn.RaceProps.Humanlike)
                    {
                        Utils.TryFormParasiticBond(caster, pawn);
                    }
                }
            }

            Messages.Message("Bri_ReleasePheromonesActivated".Translate(caster.LabelShort), caster, MessageTypeDefOf.NeutralEvent);
        }
    }
}
