using RimWorld;
using System.Linq;
using Verse;

namespace Briarkin
{
    public class ScenPart_StartingBond : ScenPart
    {
        public XenotypeDef parasiteXenotype;
        public XenotypeDef thrallXenotype;

        public override void PostMapGenerate(Map map)
        {
            if (Find.GameInitData == null) return;

            Pawn parasite = Find.GameInitData.startingAndOptionalPawns.FirstOrDefault(p => p.genes?.Xenotype == parasiteXenotype);
            Pawn thrall = Find.GameInitData.startingAndOptionalPawns.FirstOrDefault(p => p.genes?.Xenotype == thrallXenotype);
            if (parasite != null && thrall != null)
            {
                Utils.TryFormParasiticBond(parasite, thrall);

                var addiction = (Hediff_PheromoneAddiction)HediffMaker.MakeHediff(DefsOf.Bri_PheromoneAddiction, thrall);
                addiction.master = parasite;
                addiction.Severity = 1f;
                thrall.health.AddHediff(addiction);

                var gene = parasite.genes?.GetGene(DefsOf.Bri_PheromoneSecretion) as Gene_PheromoneSecretion;
                gene?.RegisterThrall(thrall);
            }
        }
    }
}
