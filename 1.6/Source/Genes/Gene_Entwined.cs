using RimWorld;
using Verse;

namespace Briarkin
{
    public class Gene_Entwined : Gene
    {
        public override void PostAdd()
        {
            base.PostAdd();
            RemoveNonParasiticBond();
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
