using Verse;

namespace Briarkin
{
    public class Hediff_ParasiticBondHost : Hediff
    {
        public Pawn master;

        public override string LabelInBrackets => master != null ? master.LabelShort : "";
        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look(ref master, "parasite");
        }
    }
}
