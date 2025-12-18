using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace Briarkin
{
    [HarmonyPatch(typeof(MentalStateHandler), "TryStartMentalState")]
    public static class MentalStateHandler_TryStartMentalState_Patch
    {
        public static bool Prefix(Pawn ___pawn, MentalStateDef stateDef)
        {
            if ((stateDef == MentalStateDefOf.Manhunter || stateDef == MentalStateDefOf.ManhunterPermanent) && ___pawn.RaceProps.Animal)
            {
                if (___pawn.HasPermanentPheromoneAddiction())
                {
                    return false;
                }
            }
            return true;
        }
    }
}
