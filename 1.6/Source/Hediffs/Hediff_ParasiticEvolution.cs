using Verse;

namespace Briarkin
{
    public class Hediff_ParasiticEvolution : HediffWithComps
    {
        public override void Tick()
        {
            base.Tick();
            if (Severity >= 1f && pawn.Spawned)
            {
                Utils.Log($"Twinid {pawn.LabelShort} reached 100% parasitic evolution. Attempting transformation to Briar Beast.");
                var addiction = pawn.GetAddictionHediff();
                if (addiction != null && addiction.master != null)
                {
                    Pawn parasite = addiction.master;
                    Pawn beast = PawnGenerator.GeneratePawn(DefsOf.Bri_BriarBeast, pawn.Faction);
                    GenSpawn.Spawn(beast, pawn.Position, pawn.Map);

                    var newAddiction = (Hediff_PheromoneAddiction)HediffMaker.MakeHediff(DefsOf.Bri_PheromoneAddiction, beast);
                    newAddiction.master = parasite;
                    newAddiction.Severity = 1f;
                    beast.health.AddHediff(newAddiction);

                    if (parasite.HasGene(DefsOf.Bri_ParasiticBond))
                    {
                        beast.relations.AddDirectRelation(DefsOf.Bri_ParasiticBondRel, parasite);
                    }

                    var gene = parasite.genes?.GetGene(DefsOf.Bri_PheromoneSecretion) as Gene_PheromoneSecretion;
                    gene?.RegisterThrall(beast);

                    pawn.Kill(null);
                }
                else
                {
                    pawn.health.RemoveHediff(this);
                }
            }
        }
    }
}
