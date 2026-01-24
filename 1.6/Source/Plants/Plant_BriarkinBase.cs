using RimWorld;
using Verse;

namespace Briarkin
{
    [HotSwappable]
    public class Plant_BriarkinBase : Plant
    {
        public override bool Resting
        {
            get
            {
                return false;
            }
        }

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
            if (Growth >= CompPlantTransformer.TransformationGrowthThreshold)
            {
                var comp = GetComp<CompPlantTransformerBase>();
                comp?.TryTransform();
            }
        }

        public override Graphic Graphic
        {
            get
            {
                if (LifeStage == PlantLifeStage.Sowing)
                {
                    return GraphicSowing;
                }
                return base.Graphic;
            }
        }
    }
}
