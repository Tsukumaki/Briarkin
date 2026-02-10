using HarmonyLib;
using RimWorld;
using Verse;
using Verse.Sound;

namespace Briarkin
{
	[HarmonyPatch(typeof(CompTreeConnection), "TearConnection")]
	public static class CompTreeConnection_TearConnection_Patch
	{
		[HarmonyPrefix]
		public static bool Prefix(CompTreeConnection __instance)
		{
			if (__instance.parent?.def == DefsOf.Bri_GauranlenBlossom)
			{
				if (__instance.Mode != DefsOf.Clawer)
				{
					for (int i = 0; i < __instance.dryads.Count; i++)
					{
						__instance.ResetDryad(__instance.dryads[i]);
					}
					__instance.currentMode = DefsOf.Clawer;
				}
				SoundDefOf.GauranlenConnectionTorn.PlayOneShot(SoundInfo.InMap(__instance.parent));
				__instance.connectedPawn = null;
				return false;
			}
			return true;
		}
	}
}
