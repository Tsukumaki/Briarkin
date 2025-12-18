using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(Ability), "StartCooldown")]
    public static class Ability_StartCooldown_Patch
    {
        public static void Prefix(Ability __instance, ref int ticks)
        {
            var extension = __instance.def.GetModExtension<AbilityExtension>();
            if (extension?.isPhotogenicAbility != true) return;

            Pawn pawn = __instance.pawn;
            if (pawn.Spawned && pawn.HasGene(DefsOf.Bri_Photogenic) == true)
            {
                if (pawn.Map.IsRaining())
                {
                    ticks = (int)(ticks * pawn.Map.GetRainMultiplier(0.75f, 0.5f));
                }
            }
        }
    }
}
