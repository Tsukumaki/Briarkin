using RimWorld;
using Verse;

namespace Briarkin
{
    public class Gene_Entwined : Gene
    {
        public override void PostAdd()
        {
            base.PostAdd();

            pawn.story.bodyType = BodyTypeDefOf.Male;

            if (pawn.style != null)
            {
                pawn.story.hairDef = HairDefOf.Bald;
                pawn.style.beardDef = BeardDefOf.NoBeard;
            }

            RemoveNonParasiticBond();
            pawn.Drawer.renderer.SetAllGraphicsDirty();
        }

        private void RemoveNonParasiticBond()
        {
            for (int i = pawn.relations.DirectRelations.Count - 1; i >= 0; i--)
            {
                DirectPawnRelation rel = pawn.relations.DirectRelations[i];
                if (rel.def != DefsOf.Bri_ParasiticBondRel)
                {
                    pawn.relations.RemoveDirectRelation(rel.def, rel.otherPawn);
                    Log.Message($"[DEBUG] Removed non-parasitic bond relation '{rel.def.defName}' between {pawn.Name} and {rel.otherPawn.Name}");
                }
            }
        }
    }
}
