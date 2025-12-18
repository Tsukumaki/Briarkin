using RimWorld;
using Verse;
using Verse.AI.Group;

namespace Briarkin
{
    public class DeathActionWorker_Twinid : DeathActionWorker
    {
        public override void PawnDied(Corpse corpse, Lord prevLord)
        {
            FilthMaker.TryMakeFilth(corpse.Position, corpse.Map, ThingDefOf.Filth_Water, 1);
            Thing thing = ThingMaker.MakeThing(ThingDefOf.WoodLog);
            GenPlace.TryPlaceThing(thing, corpse.Position, corpse.Map, ThingPlaceMode.Near);
            corpse.Destroy();
        }
    }
}
