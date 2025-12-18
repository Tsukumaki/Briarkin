using RimWorld;

namespace Briarkin
{
    public class Thought_ParasiticBond : Thought_Situational
    {
        public override float MoodOffset()
        {
            if (pawn.TryGetBondCount(out int bondCount))
            {
                return bondCount * 1f;
            }
            return 0f;
        }
    }
}
