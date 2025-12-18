using System;
using HarmonyLib;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(Pawn_HealthTracker), "AddHediff", new Type[]
    {
        typeof(Hediff), typeof(BodyPartRecord), typeof(DamageInfo?), typeof(DamageWorker.DamageResult)
    })]
    public static class Pawn_HealthTracker_AddHediff_Patch
    {
        [HarmonyPriority(int.MaxValue)]
        private static bool Prefix(Pawn_HealthTracker __instance, Hediff hediff)
        {
            if (__instance.pawn.IsImmuneTo(hediff.def))
            {
                return false;
            }
            return true;
        }

        public static void Postfix(Pawn_HealthTracker __instance, Hediff hediff)
        {
            Pawn pawn = __instance.pawn;
            if (hediff is Hediff_MissingPart missing && missing.Part.IsWaterBubble())
            {
                Utils.DoWaterExplosion(pawn);
                if (pawn.kindDef == DefsOf.Bri_Twinid)
                {
                    pawn.Kill(null, exactCulprit: hediff);
                }
            }
        }
    }
}
