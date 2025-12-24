using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(JoyUtility), nameof(JoyUtility.JoyTickCheckEnd))]
    public class JoyUtility_JoyTickCheckEnd_Patch
    {
        public static void Prefix(Pawn pawn, int delta, ref float extraJoyGainFactor)
        {
            if (pawn.CurJob?.def == JobDefOf.GoSwimming && pawn.HasGene(DefsOf.Bri_Hydrophilic))
            {
                extraJoyGainFactor *= 2f;
            }
        }
    }
}
