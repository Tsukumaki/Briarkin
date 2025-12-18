using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(PawnDiedOrDownedThoughtsUtility), "GetThoughts")]
    public static class PawnDiedOrDownedThoughtsUtility_GetThoughts_Patch
    {
        public static void Postfix(Pawn victim, List<IndividualThoughtToAdd> outIndividualThoughts)
        {
            for (int i = outIndividualThoughts.Count - 1; i >= 0; i--)
            {
                IndividualThoughtToAdd thoughtData = outIndividualThoughts[i];
                Pawn recipient = thoughtData.addTo;
                if (recipient.HasGene(DefsOf.Bri_ParasiticBond))
                {
                    if (victim.IsInParasiticBondWith(recipient))
                    {
                        outIndividualThoughts.RemoveAt(i);
                    }
                }
            }
        }
    }
}
