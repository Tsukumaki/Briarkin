using RimWorld;
using Verse;

namespace Briarkin;

public class StatPart_UnnaturalBeautyMarketValue : StatPart
{
	public override void TransformValue(StatRequest req, ref float val)
	{
		if (!req.HasThing || !(req.Thing is Pawn pawn))
		{
			return;
		}

		if (pawn.genes?.GetGene(DefsOf.Bri_UnnaturalBeauty)?.Active == true)
		{
			val += 2000f;
		}
	}

	public override string ExplanationPart(StatRequest req)
	{
		if (!req.HasThing || !(req.Thing is Pawn pawn))
		{
			return null;
		}

		if (pawn.genes?.GetGene(DefsOf.Bri_UnnaturalBeauty)?.Active == true)
		{
			return "Bri_UnnaturalBeauty".Translate() + ": +" + 2000f.ToStringMoney();
		}

		return null;
	}
}
