using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(RestUtility), "BedOwnerWillShare")]
    public static class RestUtility_BedOwnerWillShare_Patch
    {
        public static void Postfix(Building_Bed bed, Pawn sleeper, GuestStatus? guestStatus, ref bool __result)
        {
            if (__result)
            {
                if (sleeper.HasGene(DefsOf.Bri_PheromoneSecretion) == true)
                {
                    foreach (Pawn owner in bed.OwnersForReading)
                    {
                        if (owner != sleeper)
                        {
                            if (owner.IsPheromoneAddictedTo(sleeper))
                            {
                                __result = true;
                                return;
                            }
                        }
                    }
                }
            }
        }
    }
}
