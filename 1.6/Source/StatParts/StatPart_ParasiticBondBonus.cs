using RimWorld;
using Verse;

namespace Briarkin
{
    public class StatPart_ParasiticBondBonus : StatPart
    {
        public float offsetPerBond = 0f;
        public float factorPerBond = 0f;

        public override void TransformValue(StatRequest req, ref float val)
        {
            if (req.HasThing && req.Thing is Pawn pawn && pawn.TryGetBondCount(out int bondCount) && bondCount > 0)
            {
                val += offsetPerBond * bondCount;
                val *= 1f + (factorPerBond * bondCount);
            }
        }

        public override string ExplanationPart(StatRequest req)
        {
            if (req.HasThing && req.Thing is Pawn pawn && pawn.TryGetBondCount(out int bondCount) && bondCount > 0)
            {
                string explanation = $"{"Bri_ParasiticBonds".Translate()} ({bondCount}): ";
                if (offsetPerBond != 0f)
                {
                    explanation += (offsetPerBond * bondCount).ToStringByStyle(ToStringStyle.PercentZero, ToStringNumberSense.Offset);
                }
                if (factorPerBond != 0f)
                {
                    explanation += $"x{(1f + factorPerBond * bondCount).ToStringByStyle(ToStringStyle.PercentZero, ToStringNumberSense.Factor)}";
                }
                return explanation;
            }
            return null;
        }
    }
}
