using Verse;

namespace Briarkin
{
    public class Gene_Gender : Gene
    {
        public override void PostAdd()
        {
            base.PostAdd();
            if (def == DefsOf.Bri_Female && pawn.gender != Gender.Female)
            {
                pawn.gender = Gender.Female;
                pawn.Drawer.renderer.SetAllGraphicsDirty();
            }
            else if (def == DefsOf.Bri_Male && pawn.gender != Gender.Male)
            {
                pawn.gender = Gender.Male;
                pawn.Drawer.renderer.SetAllGraphicsDirty();
            }
        }
    }
}
