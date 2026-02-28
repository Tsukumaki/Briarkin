using UnityEngine;
using Verse;

namespace Briarkin
{
    public class Gene_BriarHair : Gene
    {
        public override void PostAdd()
        {
            base.PostAdd();
            if (pawn.story != null)
            {
                pawn.story.hairColor = Color.white;
            }
        }
    }
}
