using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(Ability), "QueueCastingJob", new Type[] { typeof(LocalTargetInfo), typeof(LocalTargetInfo) })]
    public static class Ability_QueueCastingJob_Patch
    {
        public static bool Prefix(Ability __instance, LocalTargetInfo target, LocalTargetInfo destination)
        {
            if (__instance.def == DefsOf.Bri_Shatterspleen && __instance.pawn.Downed)
            {
                __instance.verb.TryStartCastOn(__instance.pawn);
                return false;
            }
            return true;
        }
    }
}
