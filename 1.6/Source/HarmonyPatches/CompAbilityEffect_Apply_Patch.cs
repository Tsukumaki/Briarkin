using HarmonyLib;
using RimWorld;
using System;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(CompAbilityEffect), "Apply", new Type[] { typeof(LocalTargetInfo), typeof(LocalTargetInfo) })]
    public static class CompAbilityEffect_Apply_Patch
    {
        static void Postfix(LocalTargetInfo target, CompAbilityEffect __instance)
        {
            var caster = __instance.parent.pawn;
            var targetPawn = target.Pawn;
            var abilityDef = __instance.parent.def;

            Utils.TryIncreasePheromoneAddictionFromPsycast(caster, targetPawn, abilityDef);
        }
    }
}
