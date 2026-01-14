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

        public override Graphic Graphic
        {
            get
            {
                if (LifeStage == PlantLifeStage.Sowing)
                {
                    return GraphicSowing;
                }
                if (def.plant.pollutedGraphic != null && PositionHeld.IsPolluted(MapHeld))
                {
                    return def.plant.pollutedGraphic;
                }
                if (def.plant.leaflessImmatureGraphic != null && LeaflessNow && !HarvestableNow)
                {
                    return def.plant.leaflessImmatureGraphic;
                }
                if (def.plant.leaflessGraphic != null && LeaflessNow && (!sown || !HarvestableNow))
                {
                    return def.plant.leaflessGraphic;
                }
                if (def.plant.immatureGraphic != null && !HarvestableNow)
                {
                    return def.plant.immatureGraphic;
                }
                if (base.Graphic is Graphic_BriarkinPlant briarkinPlant)
                {
                    return briarkinPlant.SubGraphicFor(this);
                }
                return base.Graphic;
            }
        }
    }
}
