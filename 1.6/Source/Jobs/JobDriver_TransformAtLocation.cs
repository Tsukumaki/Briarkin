using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace Briarkin
{
    public class JobDriver_TransformAtLocation : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return true;
        }

        public override IEnumerable<Toil> MakeNewToils()
        {
            yield return Toils_Goto.GotoCell(TargetIndex.A, PathEndMode.OnCell);
            yield return Toils_General.Wait(60);
            yield return new Toil
            {
                initAction = () =>
                {
                    Pawn actor = GetActor();
                    
                    if (job.verbToUse is Verb_CastAbility_Transform transformVerb)
                    {
                        transformVerb.Transform();
                    }
                    else
                    {
                        EndJobWith(JobCondition.Errored);
                    }
                },
                defaultCompleteMode = ToilCompleteMode.Instant
            };
        }
    }
}
