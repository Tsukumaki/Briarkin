using RimWorld;
using Verse;

namespace Briarkin
{
    [HotSwappable]
    public class Plant_WaterBulb : Plant_BriarkinBase
    {
        private Map storedMap;
        private IntVec3 storedPosition;
 
        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            storedMap = map;
            storedPosition = Position;
        }
 
        public override void PostApplyDamage(DamageInfo dinfo, float totalDamageDealt)
        {
            if (Spawned)
            {
                storedMap = Map;
                storedPosition = Position;
            }
            if (storedMap != null && dinfo.Def == DamageDefOf.Rotting && !Blighted && LifeStage == PlantLifeStage.Mature && Destroyed)
            {
                SpawnTwinid();
            }
            
            base.PostApplyDamage(dinfo, totalDamageDealt);
        }
 
        private void SpawnTwinid()
        {            
            Pawn twinid = PawnGenerator.GeneratePawn(DefsOf.Bri_Twinid, Faction.OfPlayer);
            GenSpawn.Spawn(twinid, storedPosition, storedMap);
            Messages.Message("Bri_WaterBulbTwinid".Translate(), twinid, MessageTypeDefOf.PositiveEvent);
        }
    }
}
