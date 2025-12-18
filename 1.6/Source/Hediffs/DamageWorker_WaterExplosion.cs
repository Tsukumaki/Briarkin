using RimWorld;
using Verse;

namespace Briarkin
{
    public class DamageWorker_WaterExplosion : DamageWorker
    {
        private const float DamageAmountToFireSizeRatio = 0.01f;

        public override DamageResult Apply(DamageInfo dinfo, Thing victim)
        {
            DamageResult result = new DamageResult();
            Fire fire = victim as Fire;
            if (fire == null || fire.Destroyed)
            {
                Thing thing = victim?.GetAttachment(ThingDefOf.Fire);
                if (thing != null)
                {
                    fire = (Fire)thing;
                }
            }
            if (fire != null && !fire.Destroyed)
            {
                base.Apply(dinfo, victim);
                fire.fireSize -= dinfo.Amount * 0.01f;
                if (fire.fireSize < 0.1f)
                {
                    fire.Destroy();
                }
            }
            return result;
        }
    }
}
