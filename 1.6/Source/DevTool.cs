using Verse;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using LudeonTK;

namespace Briarkin
{
    [HotSwappable]
    public class DevTool
    {
        private const int RotationCount = 4;
        private const int CellCountOffset = 1;
        private const int RectSizeOffset = 1;
        private const int PaddingMultiplier = 2;
        private const int LineCentering = 2;
        private const float FullGrowth = 1f;

        [DebugAction("Briarkin", "Spawn all transformations", actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        private static void SpawnAllTransformations()
        {
            Map map = Find.CurrentMap;
            ClearMapToSoil();

            List<PlantTransformConfig> configs = new List<PlantTransformConfig>();

            foreach (ThingDef plantDef in DefDatabase<ThingDef>.AllDefs.Where(d => d.plant != null))
            {
                var comp = plantDef.comps?.FirstOrDefault(c => c is CompProperties_PlantTransformer) as CompProperties_PlantTransformer;
                if (comp != null)
                {
                    configs.Add(new PlantTransformConfig
                    {
                        plantDef = plantDef,
                        resultDef = comp.resultThingDef,
                        checkType = comp.checkCondition,
                        minNeighbors = comp.minNeighbors
                    });
                }
            }

            IntVec3 mapCenter = map.Center;
            IntVec3 currentPos = mapCenter;
            List<CellRect> usedAreas = new List<CellRect>();
            const int areaPadding = 3;

            foreach (var config in configs)
            {
                if (config.resultDef.rotatable)
                {
                    for (int i = 0; i < RotationCount; i++)
                    {
                        Rot4 rotation = new Rot4(i);
                        CellRect area = CalculateRequiredArea(config, currentPos, rotation);
                        while (usedAreas.Any(used => used.Overlaps(area)))
                        {
                            currentPos.x += areaPadding;
                            area = CalculateRequiredArea(config, currentPos, rotation);
                        }

                        SpawnTransformationTest(map, config, currentPos, rotation);
                        usedAreas.Add(area);
                        currentPos.x += area.Width + areaPadding;
                    }
                }
                else
                {
                    Rot4 rotation = Rot4.North;
                    CellRect area = CalculateRequiredArea(config, currentPos, rotation);

                    while (usedAreas.Any(used => used.Overlaps(area)))
                    {
                        currentPos.x += areaPadding;
                        area = CalculateRequiredArea(config, currentPos, rotation);
                    }

                    SpawnTransformationTest(map, config, currentPos, rotation);
                    usedAreas.Add(area);
                    currentPos.x += area.Width + areaPadding;
                }

                currentPos.x = mapCenter.x;
                currentPos.z += GetMaxHeightForRow(configs, usedAreas) + areaPadding;
            }
        }

        private static void ClearMapToSoil()
        {
            Map map = Find.CurrentMap;

            foreach (IntVec3 cell in map.AllCells)
            {
                map.roofGrid.SetRoof(cell, null);
                map.terrainGrid.SetTerrain(cell, TerrainDefOf.Soil);
            }

            foreach (Thing thing in map.listerThings.AllThings.ToList())
            {
                if (!(thing is Pawn))
                {
                    thing.Destroy(DestroyMode.Vanish);
                }
            }
        }

        private static int GetMaxHeightForRow(List<PlantTransformConfig> configs, List<CellRect> usedAreas)
        {
            if (usedAreas.Count == 0) return configs.Any() ? configs.Max(c => c.resultDef.size.x + c.resultDef.size.z) : CellCountOffset;
            int maxZ = usedAreas.Max(a => a.maxZ);
            int minZ = usedAreas.Where(a => a.maxZ == maxZ).Min(a => a.minZ);
            return maxZ - minZ + CellCountOffset;
        }

        private static CellRect CalculateRequiredArea(PlantTransformConfig config, IntVec3 center, Rot4 rotation)
        {
            List<IntVec3> plantCells = GetPlantCells(config, center, rotation);
            const int padding = 2;

            int minX = plantCells.Min(c => c.x);
            int maxX = plantCells.Max(c => c.x);
            int minZ = plantCells.Min(c => c.z);
            int maxZ = plantCells.Max(c => c.z);

            CellRect contentRect = new CellRect(minX, minZ, maxX - minX + 1, maxZ - minZ + 1).ExpandedBy(1);

            return new CellRect(contentRect.minX - padding, contentRect.minZ - padding,
                contentRect.Width + padding * PaddingMultiplier, contentRect.Height + padding * PaddingMultiplier);
        }

        private static void SpawnTransformationTest(Map map, PlantTransformConfig config, IntVec3 center, Rot4 rotation)
        {
            ThingDef resultDef = config.resultDef;
            CellRect footprint = GenAdj.OccupiedRect(center, rotation, resultDef.size);
            List<IntVec3> plantCells = GetPlantCells(config, center, rotation);

            CellRect clearArea = footprint.ExpandedBy(2);
            foreach (IntVec3 cell in clearArea)
            {
                if (cell.InBounds(map))
                {
                    List<Thing> things = cell.GetThingList(map).ToList();
                    foreach (Thing thing in things)
                    {
                        if (thing is Plant || thing is Building)
                        {
                            thing.Destroy(DestroyMode.Vanish);
                        }
                    }
                }
            }

            IntVec3? wallGapCell = null;
            if (resultDef.hasInteractionCell)
            {
                wallGapCell = ThingUtility.InteractionCellWhenAt(resultDef, center, rotation, map);
            }
            else
            {
                // Fallback: Create a gap in the middle of the "front" wall.
                var frontEdgeCells = GenAdj.OccupiedRect(center, rotation, resultDef.size)
                    .ExpandedBy(1)
                    .EdgeCells.ToList();
                if (frontEdgeCells.Any())
                {
                    wallGapCell = frontEdgeCells.Where(c => c.AdjacentToCardinal(center)).OrderBy(c => c.DistanceTo(center + rotation.FacingCell)).First();
                }
            }

            List<IntVec3> wallCells = new List<IntVec3>();
            foreach (IntVec3 cell in footprint.ExpandedBy(1).EdgeCells)
            {
                if (!wallGapCell.HasValue || cell != wallGapCell.Value)
                {
                    wallCells.Add(cell);
                }
            }

            foreach (IntVec3 wallCell in wallCells)
            {
                if (wallCell.InBounds(map) && wallCell.Standable(map))
                {
                    Plant wall = (Plant)GenSpawn.Spawn(DefsOf.Bri_Plant_CoilingVine, wallCell, map);
                    wall.Growth = FullGrowth;
                }
            }

            Zone_Growing zone = new Zone_Growing(map.zoneManager);
            map.zoneManager.RegisterZone(zone);
            zone.SetPlantDefToGrow(config.plantDef);

            foreach (IntVec3 plantCell in plantCells)
            {
                if (plantCell.InBounds(map) && plantCell.Standable(map))
                {
                    zone.AddCell(plantCell);
                    Plant plant = (Plant)GenSpawn.Spawn(config.plantDef, plantCell, map);
                    plant.Growth = 0.98f;
                }
            }
        }

        private static List<IntVec3> GetPlantCells(PlantTransformConfig config, IntVec3 center, Rot4 rotation)
        {
            List<IntVec3> cells = new List<IntVec3>();

            switch (config.checkType)
            {
                case TransformationCheckType.Square:
                    int sideLength = config.minNeighbors;
                    CellRect plantArea = GenAdj.OccupiedRect(center, rotation, new IntVec2(sideLength, sideLength));

                    foreach (IntVec3 cell in plantArea)
                    {
                        cells.Add(cell);
                    }
                    break;

                case TransformationCheckType.Line:
                    int lineLength = config.minNeighbors + CellCountOffset;

                    if (rotation == Rot4.North || rotation == Rot4.South)
                    {
                        int startX = center.x - lineLength / LineCentering;
                        for (int i = 0; i < lineLength; i++)
                        {
                            cells.Add(new IntVec3(startX + i, 0, center.z));
                        }
                    }
                    else
                    {
                        int startZ = center.z - lineLength / LineCentering;
                        for (int i = 0; i < lineLength; i++)
                        {
                            cells.Add(new IntVec3(center.x, 0, startZ + i));
                        }
                    }
                    break;

                case TransformationCheckType.None:
                default:
                    cells.Add(center);
                    break;
            }

            return cells;
        }

        private class PlantTransformConfig
        {
            public ThingDef plantDef;
            public ThingDef resultDef;
            public TransformationCheckType checkType;
            public int minNeighbors;
        }
    }
}
