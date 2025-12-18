using RimWorld;
using Verse;

namespace Briarkin
{
    public class Plant_BriarkinBase : Plant
    {
        public override float GrowthRate
        {
            get
            {
                float rate = base.GrowthRate;
                if (rate > 0f)
                {
                    rate *= Map.GetRainMultiplier(2f, 3f);
                }
                return rate;
            }
        }

        public override void TickLong()
        {
            base.TickLong();
            if (Growth >= 1f)
            {
                var comp = GetComp<CompPlantTransformerBase>();
                comp?.TryTransform();
            }
        }
    }
}
