using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(ThoughtWorker_SharedBed), "CurrentStateInternal")]
    public static class ThoughtWorker_SharedBed_Patch
    {
        public static void Postfix(Pawn p, ref ThoughtState __result)
        {
            if (__result.Active)
            {
                if (p.HasGene(DefsOf.Bri_PheromoneSecretion) == true)
                {
                    Pawn partner = GetBedPartner(p);
                    if (partner != null)
                    {
                        if (partner.IsPheromoneAddictedTo(p))
                        {
                            __result = ThoughtState.Inactive;
                        }
                    }
                }
            }
        }

        private static Pawn GetBedPartner(Pawn p)
        {
            Building_Bed bed = p.CurrentBed();
            if (bed == null || !bed.OwnersForReading.Contains(p)) return null;
            foreach (Pawn owner in bed.OwnersForReading)
            {
                if (owner != p) return owner;
            }
            return null;
        }
    }
}
