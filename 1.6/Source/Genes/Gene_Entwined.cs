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
            ApplyBaldnessAndNoTattoos();
            RemoveNonParasiticBond();

            pawn.story.headType = def.forcedHeadTypes[0];
            pawn.story.skinColorOverride = def.skinColorOverride;
            pawn.story.furDef = def.fur;

            pawn.Drawer.renderer.SetAllGraphicsDirty();
        }

        public void ApplyBaldnessAndNoTattoos()
        {
            if (pawn.story != null)
            {
                pawn.story.hairDef = HairDefOf.Bald;
            }

            if (pawn.style != null)
            {
                pawn.style.beardDef = BeardDefOf.NoBeard;
                pawn.style.FaceTattoo = TattooDefOf.NoTattoo_Face;
                pawn.style.BodyTattoo = TattooDefOf.NoTattoo_Body;
            }
        }

        private void RemoveNonParasiticBond()
        {
            for (int i = pawn.relations.DirectRelations.Count - 1; i >= 0; i--)
            {
                DirectPawnRelation rel = pawn.relations.DirectRelations[i];
                if (rel.def != DefsOf.Bri_ParasiticBondRel)
                {
                    if (pawn.relations.DirectRelationExists(rel.def, rel.otherPawn))
                    {
                        pawn.relations.RemoveDirectRelation(rel.def, rel.otherPawn);
                        Log.Message($"[DEBUG] Removed non-parasitic bond relation '{rel.def.defName}' between {pawn.Name} and {rel.otherPawn.Name}");
                    }
                }
            }
        }
    }
}
