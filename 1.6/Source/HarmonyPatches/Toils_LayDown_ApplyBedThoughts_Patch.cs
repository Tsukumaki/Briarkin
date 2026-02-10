using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(Toils_LayDown), "ApplyBedThoughts")]
    public static class Toils_LayDown_ApplyBedThoughts_Patch
    {
        public static void Postfix(Pawn actor, Building_Bed bed)
        {
            if (bed?.def == DefsOf.Bri_WaterBed)
            {
                actor.needs?.mood?.thoughts?.memories?.RemoveMemoriesOfDef(ThoughtDefOf.SleptOnGround);
            }
        }
    }
}
