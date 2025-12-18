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
                Pawn parasite = pawn.relations.GetFirstDirectRelationPawn(DefsOf.Bri_ParasiticBondRel);
                if (parasite?.HasGene(DefsOf.Bri_ParasiticBond) == true)
                {
                    Pawn beast = PawnGenerator.GeneratePawn(DefsOf.Bri_BriarBeast, pawn.Faction);
                    GenSpawn.Spawn(beast, pawn.Position, pawn.Map);
                    pawn.relations.RemoveDirectRelation(DefsOf.Bri_ParasiticBondRel, parasite);
                    beast.relations.AddDirectRelation(DefsOf.Bri_ParasiticBondRel, parasite);
                    pawn.Kill(null);
                }
            }
        }
    }
}
