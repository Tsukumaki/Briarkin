using RimWorld;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace Briarkin
{
    public class CompProperties_BriarBulb : CompProperties
    {
        public int ticksToBirth = 300000;

        public CompProperties_BriarBulb()
        {
            compClass = typeof(CompBriarBulb);
        }
    }

    public class CompBriarBulb : ThingComp
    {
        public CompProperties_BriarBulb Props => (CompProperties_BriarBulb)props;
        public Pawn parasite;
        public int ticksLeft;
        private Dictionary<SkillDef, int> skillsToGrant = new Dictionary<SkillDef, int>();

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);
            if (!respawningAfterLoad)
            {
                ticksLeft = Props.ticksToBirth;
            }
        }

        public override void CompTick()
        {
            base.CompTick();
            if (ticksLeft > 0)
            {
                ticksLeft--;
                if (ticksLeft <= 0)
                {
                    Birth();
                }
            }
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            if (DebugSettings.ShowDevGizmos)
            {
                Command_Action command_Action = new Command_Action();
                command_Action.defaultLabel = "DEV: Birth now";
                command_Action.action = delegate
                {
                    ticksLeft = 0;
                    Birth();
                };
                yield return command_Action;
            }
        }

        public override string CompInspectStringExtra()
        {
            if (ticksLeft > 0)
            {
                return "Bri_BirthIn".Translate(ticksLeft.ToStringTicksToPeriod());
            }
            return null;
        }

        private void Birth()
        {
            PawnGenerationRequest request = new PawnGenerationRequest(
                kind: PawnKindDefOf.Colonist,
                faction: Faction.OfPlayer,
                context: PawnGenerationContext.NonPlayer,
                canGeneratePawnRelations: false,
                fixedBiologicalAge: 20f,
                fixedGender: Gender.Female,
                forcedXenotype: DefsOf.Bri_Briarkin
            );

            Pawn newPawn = PawnGenerator.GeneratePawn(request);
            GenSpawn.Spawn(newPawn, parent.Position, parent.Map);
            foreach (var skillPair in skillsToGrant)
            {
                Log.Message($"Setting skill {skillPair.Key.defName} to level {skillPair.Value} for newborn briarkin.");
                newPawn.skills.GetSkill(skillPair.Key).Level = skillPair.Value;
            }

            if (parasite != null)
            {
                newPawn.relations.AddDirectRelation(PawnRelationDefOf.Parent, parasite);
            }

            Messages.Message("Bri_BriarBirth".Translate(newPawn.LabelShort), newPawn, MessageTypeDefOf.PositiveEvent);
            parent.Destroy();
        }

        public void SetSkills(Pawn sourcePawn)
        {
            skillsToGrant = new Dictionary<SkillDef, int>();
            foreach (SkillRecord skill in sourcePawn.skills.skills)
            {
                var level = skill.GetLevel(includeAptitudes: false);
                skillsToGrant[skill.def] = Mathf.RoundToInt(level / 2f);
            }
        }
        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_References.Look(ref parasite, "parasite");
            Scribe_Values.Look(ref ticksLeft, "ticksLeft", 300000);
            Scribe_Collections.Look(ref skillsToGrant, "skillsToGrant", LookMode.Def, LookMode.Value);
        }
    }
}
