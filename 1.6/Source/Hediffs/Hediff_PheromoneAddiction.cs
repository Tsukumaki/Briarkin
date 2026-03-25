using System.Collections.Generic;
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

        public override void PostAdd(DamageInfo? dinfo)
        {
            base.PostAdd(dinfo);
            if (pawn.kindDef == DefsOf.Bri_Twinid && !pawn.health.hediffSet.HasHediff(DefsOf.Bri_ParasiticEvolution))
            {
                Hediff evolutionHediff = HediffMaker.MakeHediff(DefsOf.Bri_ParasiticEvolution, pawn);
                pawn.health.AddHediff(evolutionHediff);
            }
        }

        public override string TipStringExtra
        {
            get
            {
                var baseTip = base.TipStringExtra;
                if (IsInWithdrawalPhase)
                {
                    baseTip += "\n" + "Bri_PheromoneAddictionPenalty".Translate(pawn.Named("PAWN"), master.Named("BRIARKIN"));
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
        public override string Label => "Bri_PheromoneAddiction".Translate(master?.LabelShort ?? "unknown", Severity.ToStringPercent());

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
                var severityPerDayHuman = 0.01f;
                var severityPerDayAnimal = 0.25f;
                var interval = 600;
                if (pawn.IsHashIntervalTick(interval))
                {
                    if (pawn.RaceProps.Humanlike)
                    {
                        if (!pawn.health.hediffSet.HasHediff(DefsOf.Bri_ParasiticBondHediff))
                        {
                            var severityChange = severityPerDayHuman * (interval / (float)GenDate.TicksPerDay);
                            Severity = Mathf.Max(0f, Severity - severityChange);
                        }
                    }
                    else
                    {
                        var severityChange = severityPerDayAnimal * (interval / (float)GenDate.TicksPerDay);
                        Severity += GetRainAdjustedSeverity(severityChange);
                    }
                }
            }
            else if (Severity < 1f)
            {
                Severity = Mathf.Max(1f, Severity);
            }
            if (pawn.IsHashIntervalTick(60) && Severity >= 0.4f && Severity <= 0.99f && Rand.MTBEventOccurs(3f, 60000f, 60f))
            {
                var result = pawn.mindState.mentalStateHandler.TryStartMentalState(DefsOf.Bri_DistractedWander, forced: true, forceWake: true, otherPawn: master);
                Utils.Log("Trying to give distracted wander to " + pawn + " result = " + result);
            }
        }

        private bool ShouldJoinColony()
        {
            return (pawn.Faction != Faction.OfPlayer &&
                   (pawn.IsPrisoner || pawn.HostFaction == Faction.OfPlayer ||
                    (pawn.guest != null && pawn.guest.GuestStatus == GuestStatus.Guest))) || pawn.IsSlave;
        }

        public void NotifyInteraction(bool lovin = false)
        {
            lastChatTick = Find.TickManager.TicksGame;
            float baseIncrease = lovin ? 0.03f : 0.01f;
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
            bool joined = false;
            if (ShouldJoinColony())
            {
                if (pawn.IsSlave)
                {
                    pawn.guest?.SetGuestStatus(null);
                }
                if (pawn.Faction != Faction.OfPlayer)
                {
                    pawn.SetFaction(Faction.OfPlayer);
                }
                joined = true;
            }
            if (joined)
            {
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

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (var gizmo in base.GetGizmos())
            {
                yield return gizmo;
            }
            if (IsThrall && master != null && pawn.RaceProps.Humanlike)
            {
                var gene = master.genes?.GetGene(DefsOf.Bri_PheromoneSecretion) as Gene_PheromoneSecretion;
                if (gene != null)
                {
                    for (int i = 0; i < gene.ControlGroups.Count; i++)
                    {
                        if (gene.ControlGroups[i].thralls.Contains(pawn))
                        {
                            yield return new Gizmo_PheromoneGroup(gene.ControlGroups[i]);
                            break;
                        }
                    }
                }
            }
        }
    }
}
