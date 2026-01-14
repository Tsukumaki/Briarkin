using RimWorld;
using Verse;

namespace Briarkin
{
    public class Graphic_BriarkinPlant : Verse.Graphic_Collection
    {
        public Verse.Graphic SubGraphicFor(Thing thing)
        {
            if (thing == null)
            {
                return subGraphics[0];
            }
            Plant plant = thing as Plant;
            float growth = plant.Growth;
            if (growth <= 0f)
            {
                return subGraphics[0];
            }
            int index = (int)(growth * (float)subGraphics.Length);
            if (index >= subGraphics.Length)
            {
                index = subGraphics.Length - 1;
            }
            return subGraphics[index];
        }
    }
}
