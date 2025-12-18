using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace Briarkin
{
    public class JobDriver_TouchSacredTree : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed);
        }

        public override IEnumerable<Toil> MakeNewToils()
        {
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            yield return Toils_General.Wait(60);
            yield return new Toil
            {
                initAction = () =>
                {
                    var bulb = GenSpawn.Spawn(DefsOf.Bri_BriarBulb, pawn.Position, pawn.Map);
                    var bulbComp = bulb.TryGetComp<CompBriarBulb>();
                    bulbComp.SetSkills(pawn);
                    bulb.SetFaction(pawn.Faction);
                    Lord lord = TargetA.Thing.Map.lordManager.lords.Find(l => l.LordJob is LordJob_SacredTreeWorship);
                    if (lord != null)
                    {
                        lord.ReceiveMemo("SacredTreeLost");
                    }
                    TargetA.Thing.Destroy();
                    pawn.Destroy();
                },
                defaultCompleteMode = ToilCompleteMode.Instant
            };
        }
    }
}
