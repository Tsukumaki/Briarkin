using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace Briarkin
{

    [HotSwappable]
    public class Hediff_PheromoneAddiction : HediffWithComps
    {
        public Pawn master;
        public int lastChatTick = -99999;
        public bool IsThrall => CurStageIndex >= 1;
        public bool IsPermanent => CurStageIndex >= 2;
        public bool IsInWithdrawalPhase => CurStageIndex == 1;
        public override string TipStringExtra
        {
            get
            {
                var baseTip = base.TipStringExtra;
                if (IsInWithdrawalPhase)
                {
                    baseTip += "\n" + "Bri_PheromoneAddictionPenalty".Translate();
                }
                return baseTip;
            }
        }
        
        public override float Severity
        {
            get => base.Severity;
            set
            {
                if (IsPermanent && value < 1f)
                {
                    value = 1f;
                }
                base.Severity = value;
            }
        }
        private float GetRainAdjustedSeverity(float baseIncrease)
        {
            if (pawn.Map.IsRaining())
            {
                return baseIncrease * 2f;
            }
            return baseIncrease;
        }

        public float GetAnimalTameBonus()
        {
            switch (CurStageIndex)
            {
                case 0: return 0.2f;
                case 1: return 0.5f;
                case 2: return 0.8f;
                default: return 0f;
            }
        }

        public override string LabelInBrackets
        {
            get
            {
                return "Bri_PheromoneAddiction".Translate(master?.LabelShort ?? "unknown", Severity.ToStringPercent());
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look(ref master, "master");
            Scribe_Values.Look(ref lastChatTick, "lastChatTick", -9999);
        }


        public override void Tick()
        {
            base.Tick();
            if (!IsPermanent)
            {
                var severityPerDay = 0.05f;
                var interval = 600;
                if (pawn.IsHashIntervalTick(interval))
                {
                    var severityChange = severityPerDay * (interval / GenDate.TicksPerDay);
                    if (pawn.RaceProps.Humanlike)
                    {
                        float oldSeverity = Severity;
                        Severity = Mathf.Max(0f, Severity - severityChange);
                        if (Severity != oldSeverity)
                        {
                            Utils.Log($"Pheromone addiction severity decreased for {pawn.LabelShort}. New severity: {Severity}");
                        }
                    }
                    else
                    {
                        float oldSeverity = Severity;
                        Severity += GetRainAdjustedSeverity(severityChange);
                        if (Severity != oldSeverity)
                        {
                            Utils.Log($"Pheromone addiction severity increased for {pawn.LabelShort}. New severity: {Severity}");
                        }
                    }
                }
            }
            else if (Severity < 1f)
            {
                Severity = Mathf.Max(1f, Severity);
            }
        }

        private bool ShouldJoinColony()
        {
            return pawn.Faction != Faction.OfPlayer &&
                   (pawn.IsPrisoner || pawn.HostFaction == Faction.OfPlayer ||
                    (pawn.guest != null && pawn.guest.GuestStatus == GuestStatus.Guest));
        }

        public void NotifyInteraction(bool lovin = false)
        {
            lastChatTick = Find.TickManager.TicksGame;
            float baseIncrease = lovin ? 0.15f : 0.05f;
            Severity = Mathf.Min(1f, Severity + GetRainAdjustedSeverity(baseIncrease));
            Utils.Log($"Pheromone addiction severity increased for {pawn.LabelShort}. New severity: {Severity}");
        }


        public override void OnStageIndexChanged(int stageIndex)
        {
            base.OnStageIndexChanged(stageIndex);
            if (stageIndex == 1)
            {
                BecomeThrall();
            }
            if (stageIndex == 2)
            {
                RemoveOtherPheromoneAddictions();
            }
        }

        private void RemoveOtherPheromoneAddictions()
        {
            var otherAddictions = pawn.health.hediffSet.hediffs
                .Where(h => h is Hediff_PheromoneAddiction && h != this)
                .ToList();

            foreach (var other in otherAddictions)
            {
                var otherAddiction = (Hediff_PheromoneAddiction)other;
                Utils.Log($"Removing pheromone addiction from {otherAddiction.master?.LabelShort ?? "unknown"} on {pawn.LabelShort} as {master.LabelShort}'s addiction reached stage 2.");
                pawn.health.RemoveHediff(other);
            }
        }

        private void BecomeThrall()
        {
            if (ShouldJoinColony())
            {
                pawn.SetFaction(Faction.OfPlayer);
                Messages.Message("Bri_ThrallJoinedColony".Translate(pawn.LabelShort, master.LabelShort), pawn, MessageTypeDefOf.PositiveEvent);
            }

            var gene = master.genes?.GetGene(DefsOf.Bri_PheromoneSecretion) as Gene_PheromoneSecretion;
            if (gene != null)
            {
                Utils.Log($"Pawn {pawn.LabelShort} became a thrall of {master.LabelShort}.");
                gene.RegisterThrall(pawn);
            }
            Find.ColonistBar.MarkColonistsDirty();
        }

        public override bool TryMergeWith(Hediff other)
        {
            return false;
        }
    }
}
