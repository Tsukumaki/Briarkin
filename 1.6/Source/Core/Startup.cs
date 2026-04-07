using RimWorld;
using System.Linq;
using Verse;

namespace Briarkin
{
    [StaticConstructorOnStartup]
    public static class Startup
    {
        static Startup()
        {
            var waterBedDef = DefsOf.Bri_WaterBed;
            foreach (var title in DefDatabase<RoyalTitleDef>.AllDefs)
            {
                if (title.bedroomRequirements != null)
                {
                    foreach (var req in title.bedroomRequirements.OfType<RoomRequirement_ThingAnyOf>())
                    {
                        if (req.things != null && !req.things.Contains(waterBedDef))
                        {
                            req.things.Add(waterBedDef);
                        }
                    }
                }
            }
        }
    }
}
