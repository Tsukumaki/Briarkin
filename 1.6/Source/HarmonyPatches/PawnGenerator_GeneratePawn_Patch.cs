using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(PawnGenerator), "GeneratePawn", new[] { typeof(PawnGenerationRequest) })]
    public static class PawnGenerator_GeneratePawn_Patch
    {
        public static void Postfix(Pawn __result)
        {
            if (__result?.genes != null)
            {
                var gene = __result.genes.GetGene(DefsOf.Bri_Entwined) as Gene_Entwined;
                if (gene != null)
                {
                    gene.ApplyBaldnessAndNoTattoos();
                }
                if (__result.HasGene(DefsOf.Bri_BriarHair))
                {
                    __result.story.hairColor = Color.white;
                }
            }
        }
    }
}
