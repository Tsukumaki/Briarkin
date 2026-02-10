using RimWorld;
using Verse;

namespace Briarkin
{
    [HotSwappable]
    public class JobGiver_FollowMaster : JobGiver_AIFollowPawn
    {
        public override int FollowJobExpireInterval => 60;
        public override Pawn GetFollowee(Pawn pawn)
        {
            return pawn.GetAddictionHediff()?.master;
        }
        public override float GetRadius(Pawn pawn)
        {
            return 3f;
        }
    }
}
