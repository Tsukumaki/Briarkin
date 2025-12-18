using RimWorld;
using Verse;

namespace Briarkin
{
    public class StatPart_EntwinedSpeed : StatPart
    {
        public override void TransformValue(StatRequest req, ref float val)
        {
            if (req.HasThing && req.Thing is Pawn pawn && pawn.Spawned)
            {
                if (pawn.HasGene(DefsOf.Bri_Entwined))
                {
                    val *= pawn.Map.GetRainMultiplier(1.5f, 2f);
                }
            }
        }

        public override string ExplanationPart(StatRequest req)
        {
            if (req.HasThing && req.Thing is Pawn pawn && pawn.Spawned)
            {
                if (pawn.HasGene(DefsOf.Bri_Entwined))
                {
                    if (pawn.Map.IsRaining())
                    {
                        bool isTorrential = pawn.Map.IsTorrentialRain();
                        return (isTorrential ? "Bri_TorrentialRainBonus" : "Bri_RainBonus").Translate() + $": x{(isTorrential ? 2.0f.ToStringPercent() : 1.5f.ToStringPercent())}";
                    }
                }
            }
            return null;
        }
    }
}
