using RimWorld;
using Verse;

namespace Briarkin
{
    public class CompProperties_PioneerClover : CompProperties
    {
        public CompProperties_PioneerClover()
        {
            compClass = typeof(CompPioneerClover);
        }
    }

    public class CompPioneerClover : ThingComp
    {
        private int matureTicks;
        private int spreadCooldownTicks;
        private bool terrainConverted;

        private const int TicksToDie = 240000;
        private const int SpreadInterval = 60000;

        public override void CompTickLong()
        {
            base.CompTickLong();
            var plant = (Plant)parent;
            if (plant.Growth >= 0.999f) plant.Growth = 1f;
            if (plant.Growth < 1f) return;

            if (!terrainConverted)
            {
                parent.Map.terrainGrid.SetTerrain(parent.Position, DefsOf.Bri_BuddingSoil);
                terrainConverted = true;
            }

            matureTicks += 2000;
            if (matureTicks >= TicksToDie)
            {
                parent.Destroy(DestroyMode.KillFinalize);
                return;
            }

            spreadCooldownTicks += 2000;
            if (spreadCooldownTicks >= SpreadInterval)
            {
                spreadCooldownTicks = 0;
                TrySpread();
            }
        }

        private void TrySpread()
        {
            var map = parent.Map;
            IntVec3 foundPos = IntVec3.Invalid;

            foreach (var offset in GenAdj.AdjacentCells)
            {
                var pos = parent.Position + offset;

                if (!pos.InBounds(map) || map.terrainGrid.TerrainAt(pos) == DefsOf.Bri_BuddingSoil) continue;

                var terrain = pos.GetTerrain(map);
                if (terrain.layerable || pos.GetPlant(map) != null || !DefsOf.Bri_Plant_PioneerClover.CanEverPlantAt(pos, map)) continue;

                foundPos = pos;
                break;
            }

            if (!foundPos.IsValid) return;

            var newClover = (Plant)ThingMaker.MakeThing(DefsOf.Bri_Plant_PioneerClover);
            GenSpawn.Spawn(newClover, foundPos, map);
            newClover.Growth = 0.0001f;
            newClover.sown = true;
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref matureTicks, "matureTicks", 0);
            Scribe_Values.Look(ref spreadCooldownTicks, "spreadCooldownTicks", 0);
            Scribe_Values.Look(ref terrainConverted, "terrainConverted", false);
        }
    }
}
