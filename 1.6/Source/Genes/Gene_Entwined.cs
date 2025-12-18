using RimWorld;
using Verse;

namespace Briarkin
{
    public class Gene_Entwined : Gene
    {
        public override void PostAdd()
        {
            base.PostAdd();
            RemoveAnimalBonds();
        }

        private void RemoveAnimalBonds()
        {
            for (int i = pawn.relations.DirectRelations.Count - 1; i >= 0; i--)
            {
                DirectPawnRelation rel = pawn.relations.DirectRelations[i];
                if (rel.def != DefsOf.Bri_ParasiticBondRel)
                {
                    pawn.relations.RemoveDirectRelation(rel.def, rel.otherPawn);
                }
            }
        }
    }
}
