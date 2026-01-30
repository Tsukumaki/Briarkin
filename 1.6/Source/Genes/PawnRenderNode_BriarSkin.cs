using UnityEngine;
using Verse;

namespace Briarkin
{
    [HotSwappable]
    public class PawnRenderNode_BriarSkin : PawnRenderNode_Fur
    {
        public PawnRenderNode_BriarSkin(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree) 
            : base(pawn, props, tree)
        {
        }

        public override Color ColorFor(Pawn pawn)
        {
            if (pawn.DevelopmentalStage == DevelopmentalStage.Child || 
                pawn.DevelopmentalStage == DevelopmentalStage.Baby)
            {
                return gene.def.skinColorOverride.Value;
            }
            return Color.white;
        }
    }
}
