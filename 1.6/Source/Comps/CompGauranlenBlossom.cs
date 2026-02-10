using RimWorld;
using Verse;

namespace Briarkin
{
    public class CompProperties_GauranlenBlossom : CompProperties
    {
        public CompProperties_GauranlenBlossom()
        {
            compClass = typeof(CompGauranlenBlossom);
        }
    }

    public class CompGauranlenBlossom : ThingComp
    {
        private Faction originalFaction;
        public CompProperties_GauranlenBlossom Props => (CompProperties_GauranlenBlossom)props;
        public CompTreeConnection compTreeConnection;
        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);
            compTreeConnection = parent.TryGetComp<CompTreeConnection>();
            if (parent.Faction != null)
            {
                originalFaction = parent.Faction;
            }
        }

        public override void CompTick()
        {
            base.CompTick();
            compTreeConnection.ConnectionStrength = 1.0f;
            if (!compTreeConnection.Connected)
            {
                EnsureClawerMode();
            }
        }

        private void EnsureClawerMode()
        {
            if (compTreeConnection.Mode != DefsOf.Clawer)
            {
                compTreeConnection.desiredMode = DefsOf.Clawer;
                compTreeConnection.FinalizeMode();
            }
        }

        public Faction GetDryadFaction()
        {
            return originalFaction ?? parent.Faction ?? Faction.OfPlayer;
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_References.Look(ref originalFaction, "originalFaction");
        }
    }
}
