using RimWorld;
using Verse;
using System.Collections.Generic;
using System.Linq;

namespace Briarkin
{
    [HotSwappable]
    public class Hediff_ParasiticPower : HediffWithComps
    {
        public List<Pawn> bondedPawns = new List<Pawn>();
        private HediffStage cachedStage;
        private int tickCounter = 0;
        public int BondCount
        {
            get
            {
                bondedPawns ??= new List<Pawn>();
                return bondedPawns.Count;
            }
        }
        public override string TipStringExtra => base.TipStringExtra + "\n" + "Bri_BondsCount".Translate(BondCount);
        public override HediffStage CurStage
        {
            get
            {
                if (cachedStage != null)
                {
                    return cachedStage;
                }
                var baseStage = base.CurStage;
                var stage = baseStage.Clone();
                stage.capMods = stage.capMods.ListFullCopy();

                if (BondCount > 0)
                {
                    float consciousnessBonus = BondCount * 0.02f;
                    var consciousnessModifier = stage.capMods.FirstOrDefault(cm => cm.capacity == PawnCapacityDefOf.Consciousness);
                    if (consciousnessModifier != null)
                    {
                        consciousnessBonus += consciousnessModifier.offset;
                        stage.capMods.Remove(consciousnessModifier);
                    }
                    stage.capMods.Add(new PawnCapacityModifier
                    {
                        capacity = PawnCapacityDefOf.Consciousness,
                        offset = consciousnessBonus
                    });
                }
                cachedStage = stage;
                return stage;
            }
        }

        public override void Tick()
        {
            base.Tick();
            tickCounter++;
            if (tickCounter >= 60)
            {
                tickCounter = 0;
                RefreshBondedPawns();
            }
        }

        private void RefreshBondedPawns()
        {
            bondedPawns ??= new List<Pawn>();
            var count = bondedPawns.RemoveAll(x => x == null || x.Destroyed || x.Dead || x.Discarded);
            if (count > 0)
            {
                UpdateHediff();
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Collections.Look(ref bondedPawns, "bondedPawns", LookMode.Reference);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                RefreshBondedPawns();
            }
        }

        public void AddBond(Pawn pawn)
        {
            if (!bondedPawns.Contains(pawn))
            {
                bondedPawns.Add(pawn);
                UpdateHediff();
            }
        }

        public void RemoveBond(Pawn pawn)
        {
            bondedPawns.Remove(pawn);
            UpdateHediff();
        }

        private void UpdateHediff()
        {
            cachedStage = null;
            pawn.health.Notify_HediffChanged(this);
        }
    }
}
