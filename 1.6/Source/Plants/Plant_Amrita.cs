using Verse;

namespace Briarkin
{
    public class Plant_Amrita : Plant_BriarkinBase
    {
        public override void TickLong()
        {
            base.TickLong();
            HitPoints = MaxHitPoints;
        }

        public override void PreApplyDamage(ref DamageInfo dinfo, out bool absorbed)
        {
            base.PreApplyDamage(ref dinfo, out absorbed);
            dinfo.SetAmount(0f);
            absorbed = true;
        }

        public override void PostApplyDamage(DamageInfo dinfo, float totalDamageDealt)
        {
            HitPoints = MaxHitPoints;
        }
    }
}
