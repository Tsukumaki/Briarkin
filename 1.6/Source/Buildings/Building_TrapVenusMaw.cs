using RimWorld;
using Verse;
using Verse.Sound;

namespace Briarkin
{
    public class Building_TrapVenusMaw : Building_Trap
    {
        private static readonly FloatRange DamageRandomFactorRange = new FloatRange(0.8f, 1.2f);

        public override float SpringChance(Pawn p)
        {
            if (p.Faction == Faction.OfPlayer || p.HostFaction == Faction.OfPlayer)
            {
                return 0f;
            }
            return base.SpringChance(p);
        }

        public override void SpringSub(Pawn p)
        {
            if (base.Spawned)
            {
                SoundDefOf.TrapSpring.PlayOneShot(new TargetInfo(base.Position, base.Map));
            }
            if (p == null)
            {
                return;
            }
            float num = this.GetStatValue(StatDefOf.TrapMeleeDamage) * DamageRandomFactorRange.RandomInRange;
            float armorPenetration = num * 0.015f;
            for (int i = 0; (float)i < 5f; i++)
            {
                DamageInfo dinfo = new DamageInfo(DamageDefOf.Stab, num, armorPenetration, -1f, this);
                DamageWorker.DamageResult damageResult = p.TakeDamage(dinfo);
                if (i == 0)
                {
                    BattleLogEntry_DamageTaken battleLogEntry_DamageTaken = new BattleLogEntry_DamageTaken(p, RulePackDefOf.DamageEvent_TrapSpike);
                    Find.BattleLog.Add(battleLogEntry_DamageTaken);
                    damageResult.AssociateWithLog(battleLogEntry_DamageTaken);
                    p.health.AddHediff(DefsOf.Bri_ExcessiveBleeding);
                }
            }
        }
    }
}
