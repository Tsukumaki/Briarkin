using RimWorld;
using Verse;

namespace Briarkin
{
    public class CompProperties_GauranlenPod : CompProperties
    {
        public CompProperties_GauranlenPod()
        {
            compClass = typeof(CompBriarGauranlenPod);
        }
    }
    public class CompBriarGauranlenPod : CompPlantTransformerBase
    {
        public Pawn parasite;
        public override void TryTransform()
        {
            Map map = parent.Map;
            IntVec3 loc = parent.Position;
            parent.Destroy();

            Thing tree = GenSpawn.Spawn(ThingDefOf.Plant_TreeGauranlen, loc, map);

            if (parasite != null && !parasite.Dead)
            {
                var conn = tree.TryGetComp<CompTreeConnection>();
                conn.ConnectToPawn(parasite, 1.0f);
                conn.ConnectionStrength = 1.0f;
                conn.DesiredConnectionStrength = 1.0f;
            }
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_References.Look(ref parasite, "parasite");
        }
    }
}
