using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace Briarkin
{
    public class Verb_CastAbility_Transform : Verb_CastAbility
    {
        public ThingDef transformationDef;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Defs.Look(ref transformationDef, "transformationDef");
        }

        public override bool TryCastShot()
        {
            Pawn pawn = CasterPawn;
            List<FloatMenuOption> options = new List<FloatMenuOption>();
            void AddTargetedOption(string label, ThingDef def)
            {
                options.Add(new FloatMenuOption(label, () =>
                {
                    TargetingParameters targetingParameters = new TargetingParameters
                    {
                        canTargetLocations = true,
                        canTargetSelf = false,
                        validator = t => t.Cell.Walkable(pawn.Map) &&
                                                      pawn.CanReach(t.Cell, PathEndMode.OnCell, Danger.Deadly) &&
                                                      GenConstruct.CanPlaceBlueprintAt(def, t.Cell, Rot4.North, pawn.Map).Accepted
                    };
                    Find.Targeter.BeginTargeting(targetingParameters, delegate (LocalTargetInfo target)
                    {
                        TakeJob(def, target);
                    }, pawn);
                }));
            }
            void AddImmediateOption(string label, ThingDef def)
            {
                options.Add(new FloatMenuOption(label, () =>
                {
                    TakeJob(def, pawn.Position);
                }));
            }
            AddTargetedOption("Bri_TransformBriarBulb".Translate(), DefsOf.Bri_BriarBulb);
            AddImmediateOption("Bri_TransformSeedOfYouth".Translate(), DefsOf.Bri_SeedOfYouth);
            AddTargetedOption("Bri_TransformRainCaller".Translate(), DefsOf.Bri_RainCaller);

            if (ModsConfig.IdeologyActive)
                AddTargetedOption("Bri_TransformGauranlenPod".Translate(), DefsOf.Bri_GauranlenPod);

            AddImmediateOption("Bri_TransformPoluxSeed".Translate(), DefsOf.PoluxSeed);

            if (ModsConfig.OdysseyActive)
                AddImmediateOption("Bri_TransformArcheanSeed".Translate(), DefsOf.ArcheanSeed);

            Find.WindowStack.Add(new FloatMenu(options));
            return true;
        }

        private void TakeJob(ThingDef def, LocalTargetInfo target)
        {
            var pawn = CasterPawn;
            Job job = JobMaker.MakeJob(DefsOf.Bri_TransformAtLocation, target.Cell);
            transformationDef = def;
            job.verbToUse = this;
            pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
        }

        public void Transform()
        {
            Pawn pawn = CasterPawn;
            ThingDef def = transformationDef;
            var result = GenSpawn.Spawn(def, pawn.Position, pawn.Map);
            if (result.def.CanHaveFaction && pawn.Faction != null)
            {
                result.SetFaction(pawn.Faction);
            }
            Pawn master = pawn.GetParasite();
            if (master != null)
            {
                var gauranlenComp = result.TryGetComp<CompBriarGauranlenPod>();
                if (gauranlenComp != null) gauranlenComp.parasite = master;

                var bulbComp = result.TryGetComp<CompBriarBulb>();
                if (bulbComp != null)
                {
                    bulbComp.SetSkills(pawn);
                    bulbComp.parasite = master;
                }
            }
            pawn.Destroy();
        }
    }
}
