using RimWorld;
using Verse;

namespace Briarkin
{
    public class ThoughtWorker_ParasiticBondMood : ThoughtWorker
    {
        public override ThoughtState CurrentStateInternal(Pawn p)
        {
            return p.TryGetBondCount(out int bondCount) && bondCount > 0 ? ThoughtState.ActiveAtStage(0) : ThoughtState.Inactive;
        }
    }
}
