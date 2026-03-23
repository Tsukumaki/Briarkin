using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(PawnRenderNodeWorker), nameof(PawnRenderNodeWorker.CanDrawNow))]
    public static class PawnRenderNodeWorker_CanDrawNow_Patch
    {
        public static void Postfix(PawnRenderNode node, PawnDrawParms parms, ref bool __result)
        {
            if (__result && parms.pawn.genes != null && parms.pawn.genes.HasActiveGene(DefsOf.Bri_Entwined) && IsHeadRelated(node))
            {
                __result = false;
            }
        }

        private static bool IsHeadRelated(PawnRenderNode node)
        {
            return HasHeadTagAncestor(node) || HasHeadNodeAncestor(node);
        }

        private static bool HasHeadTagAncestor(PawnRenderNode node)
        {
            for (PawnRenderNode current = node; current != null; current = current.parent)
            {
                if (current.Props.parentTagDef == PawnRenderNodeTagDefOf.Head)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool HasHeadNodeAncestor(PawnRenderNode node)
        {
            for (PawnRenderNode current = node.parent; current != null; current = current.parent)
            {
                if (current is PawnRenderNode_Head)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
