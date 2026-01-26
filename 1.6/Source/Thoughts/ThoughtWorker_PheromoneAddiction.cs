using RimWorld;
using Verse;

namespace Briarkin
{
    public class ThoughtWorker_PheromoneAddiction : ThoughtWorker
    {
        public override ThoughtState CurrentStateInternal(Pawn p)
        {
            var addiction = p.GetAddictionHediff();
            if (addiction == null || addiction.master == null) return ThoughtState.Inactive;

            int ticksSinceChat = (addiction.lastChatTick < 0) ? 99999 : (Find.TickManager.TicksGame - addiction.lastChatTick);
            if (!addiction.IsThrall)
            {
                if (p.Spawned && addiction.master.Map == p.Map) return ThoughtState.ActiveAtStage(0);
            }
            else if (addiction.IsInWithdrawalPhase)
            {
                if (ticksSinceChat > 30000) return ThoughtState.ActiveAtStage(1);
            }
            else if (addiction.IsPermanent)
            {
                if (ticksSinceChat > 600000) return ThoughtState.ActiveAtStage(3);
                return ThoughtState.ActiveAtStage(2);
            }

            return ThoughtState.Inactive;
        }

        public override string PostProcessDescription(Pawn p, string description)
        {
            var addiction = p.GetAddictionHediff();
            if (addiction != null && addiction.master != null)
            {
                return description.Formatted(p.Named("PAWN"), addiction.master.Named("BRIARKIN"));
            }
            return base.PostProcessDescription(p, description);
        }
    }
}
