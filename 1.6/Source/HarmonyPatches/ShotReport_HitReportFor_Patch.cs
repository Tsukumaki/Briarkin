using HarmonyLib;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(ShotReport), "HitReportFor")]
    public static class ShotReport_HitReportFor_Patch
    {
        public static void Postfix(Thing caster, LocalTargetInfo target, ref ShotReport __result)
        {
            if (caster is Pawn attacker && target.Thing is Pawn defender)
            {
                if (attacker.IsInParasiticBondWith(defender))
                {
                    __result.factorFromShooterAndDist *= 0.15f;
                }
            }
        }
    }
}
