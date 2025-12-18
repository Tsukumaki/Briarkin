using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace Briarkin
{
    public class Plant_SacredTree : Plant
    {
        public override IEnumerable<FloatMenuOption> GetFloatMenuOptions(Pawn selPawn)
        {
            foreach (var opt in base.GetFloatMenuOptions(selPawn)) yield return opt;

            yield return new FloatMenuOption("Bri_TouchSacredTree".Translate(), () =>
            {
                Job job = JobMaker.MakeJob(DefsOf.Bri_TouchSacredTree, this);
                selPawn.jobs.TryTakeOrderedJob(job);
            });
        }
    }
}
