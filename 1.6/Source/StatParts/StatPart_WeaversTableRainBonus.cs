using RimWorld;
using Verse;

namespace Briarkin
{
    public class StatPart_WeaversTableRainBonus : StatPart
    {
        public override void TransformValue(StatRequest req, ref float val)
        {
            if (req.HasThing && req.Thing.def == DefsOf.Bri_WeaversTable && req.Thing.Spawned)
            {
                val *= req.Thing.Map.GetRainMultiplier(3f, 5f);
            }
        }

        public override string ExplanationPart(StatRequest req)
        {
            if (req.HasThing && req.Thing.def == DefsOf.Bri_WeaversTable && req.Thing.Spawned)
            {
                if (req.Thing.Map.IsRaining())
                {
                    bool isTorrential = req.Thing.Map.IsTorrentialRain();
                    return (isTorrential ? "Bri_TorrentialRainBonus" : "Bri_RainBonus").Translate() + $": x{(isTorrential ? 5.0f.ToStringPercent() : 3.0f.ToStringPercent())}";
                }
            }
            return null;
        }
    }
}
