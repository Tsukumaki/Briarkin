using HarmonyLib;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(PawnGenerator), "GeneratePawnRelations")]
    public static class PawnGenerator_GeneratePawnRelations_Patch
    {
        public static bool Prefix(Pawn pawn, PawnGenerationRequest request)
        {
            if (pawn.HasGene(DefsOf.Bri_Entwined) || request.ForcedXenotype == DefsOf.Bri_EntwinedThrall)
            {
                return false;
            }
            return true;
        }
    }
}
