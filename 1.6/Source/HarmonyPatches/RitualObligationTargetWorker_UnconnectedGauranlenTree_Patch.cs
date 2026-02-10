using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
	[HarmonyPatch(typeof(RitualObligationTargetWorker_UnconnectedGauranlenTree), "CanUseTargetInternal")]
	public static class RitualObligationTargetWorker_UnconnectedGauranlenTree_CanUseTargetInternal_Patch
	{
		public static bool Prefix(TargetInfo target, RitualObligation obligation, ref RitualTargetUseReport __result)
		{
			if (target.Thing?.def == DefsOf.Bri_GauranlenBlossom)
			{
				__result = false;
				return false;
			}
			return true;
		}
	}
}
