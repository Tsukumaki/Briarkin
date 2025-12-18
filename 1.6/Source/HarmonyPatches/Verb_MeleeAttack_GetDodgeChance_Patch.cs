using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(Verb_MeleeAttack), nameof(Verb_MeleeAttack.GetDodgeChance))]
    public static class Verb_MeleeAttack_GetDodgeChance_Patch
    {
        public static void Postfix(Verb_MeleeAttack __instance, LocalTargetInfo target, ref float __result)
        {
            if (__instance.CasterPawn is Pawn attacker && target.Pawn is Pawn defender)
            {
                if (attacker.IsInParasiticBondWith(defender))
                {
                    __result += 0.85f;
                    __result = Mathf.Min(__result, 1f);
                }
            }
        }
    }
}
