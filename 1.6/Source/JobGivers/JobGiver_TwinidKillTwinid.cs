using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace Briarkin
{
    public class JobGiver_TwinidKillTwinid : ThinkNode_JobGiver
    {
        public override Job TryGiveJob(Pawn pawn)
        {
            var otherTwinids = pawn.Map.mapPawns.AllPawnsSpawned
                .Where(p => p.def == pawn.def && p != pawn && !p.Dead && pawn.CanReach(p, PathEndMode.Touch, Danger.Deadly))
                .ToList();

            if (otherTwinids.Any())
            {
                Pawn closest = otherTwinids.OrderBy(p => p.Position.DistanceTo(pawn.Position)).First();
                Job job = JobMaker.MakeJob(JobDefOf.AttackMelee, closest);
                job.maxNumMeleeAttacks = 1;
                job.expiryInterval = 500;
                job.killIncappedTarget = true;
                return job;
            }

            return null;
        }
    }
}
