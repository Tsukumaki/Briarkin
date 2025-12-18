using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace Briarkin
{
    [HarmonyPatch(typeof(WorkGiver_GrowerSow), "JobOnCell")]
    public static class WorkGiver_GrowerSow_JobOnCell_Patch
    {
        public static bool Prefix(Pawn pawn, IntVec3 c, ref Job __result)
        {
            ThingDef plantDef = WorkGiver_Grower.CalculateWantedPlantDef(c, pawn.Map);
            if (plantDef != null && plantDef.plant.sowTags.Contains("BriarkinPlant"))
            {
                if (!pawn.HasGene(DefsOf.Bri_GreenThumb))
                {
                    JobFailReason.Is("Bri_RequiresGreenThumb".Translate(pawn.LabelShort, pawn));
                    __result = null;
                    return false;
                }
            }
            return true;
        }
    }
}
