using RimWorld;
using Verse;

namespace Briarkin
{
    public class Building_RainCaller : Building
    {
        public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
        {
            if (Spawned)
            {
                if (ModsConfig.OdysseyActive)
                {
                    Map.weatherManager.TransitionTo(DefsOf.TorrentialRain);
                    Messages.Message("Bri_RainCallerTriggeredTorrential".Translate(), new TargetInfo(Position, Map), MessageTypeDefOf.PositiveEvent);
                    
                    if (Map.gameConditionManager.ConditionIsActive(GameConditionDefOf.Drought))
                    {
                        Map.gameConditionManager.ActiveConditions.RemoveAll(c => c.def == GameConditionDefOf.Drought);
                        Messages.Message("Bri_RainCallerEndedDrought".Translate(), new TargetInfo(Position, Map), MessageTypeDefOf.PositiveEvent);
                    }
                }
                else
                {
                    Map.weatherManager.TransitionTo(DefsOf.Rain);
                    Messages.Message("Bri_RainCallerTriggered".Translate(), new TargetInfo(Position, Map), MessageTypeDefOf.PositiveEvent);
                }

                for (int i = 0; i < 10; i++)
                {
                    IntVec3 pos = Position + GenRadial.RadialPattern[Rand.Range(0, GenRadial.RadialPattern.Length)];
                    if (pos.InBounds(Map))
                    {
                        FilthMaker.TryMakeFilth(pos, Map, ThingDefOf.Filth_Water, 1);
                    }
                }
            }

            base.Destroy(mode);
        }
    }
}
