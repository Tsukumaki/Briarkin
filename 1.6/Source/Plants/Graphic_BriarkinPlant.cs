using RimWorld;
using UnityEngine;
using Verse;

namespace Briarkin
{
    public class Graphic_BriarkinPlant : Graphic_Collection
    {
        public override Material MatSingle => subGraphics[subGraphics.Length - 1].MatSingle;

        public override Material MatAt(Rot4 rot, Thing thing = null)
        {
            if (thing == null)
            {
                return MatSingle;
            }
            return MatSingleFor(thing);
        }

        public override Material MatSingleFor(Thing thing)
        {
            if (thing == null)
            {
                return MatSingle;
            }
            return SubGraphicFor(thing).MatSingle;
        }

        public override void DrawWorker(Vector3 loc, Rot4 rot, ThingDef thingDef, Thing thing, float extraRotation)
        {
            Graphic graphic = (thing == null) ? subGraphics[subGraphics.Length - 1] : SubGraphicFor(thing);
            graphic.DrawWorker(loc, rot, thingDef, thing, extraRotation);
            if (ShadowGraphic != null)
            {
                ShadowGraphic.DrawWorker(loc, rot, thingDef, thing, extraRotation);
            }
        }

        public Graphic SubGraphicFor(Thing thing)
        {
            if (thing == null || subGraphics == null || subGraphics.Length == 0)
            {
                return subGraphics[subGraphics.Length - 1];
            }

            Plant plant = thing as Plant;
            if (plant == null)
            {
                return subGraphics[subGraphics.Length - 1];
            }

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

        public override string ToString()
        {
            return "BriarkinPlant(path=" + path + ", count=" + subGraphics.Length + ")";
        }
    }
}
