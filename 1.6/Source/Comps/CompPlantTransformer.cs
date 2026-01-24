using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace Briarkin
{
    public enum TransformationCheckType { None, Square, Line }

    public class CompProperties_PlantTransformer : CompProperties
    {
        public ThingDef resultThingDef;
        public TransformationCheckType checkCondition = TransformationCheckType.None;
        public int minNeighbors = 0;

        public CompProperties_PlantTransformer()
        {
            compClass = typeof(CompPlantTransformer);
        }
    }

    [HotSwappable]
    public class CompPlantTransformer : CompPlantTransformerBase
    {
        private CompProperties_PlantTransformer Props => props as CompProperties_PlantTransformer;

        private static int lastTickTransformed = -1;
        private static readonly HashSet<int> transformedPlantIds = new HashSet<int>();

        public override void TryTransform()
        {
            if (lastTickTransformed != Find.TickManager.TicksGame)
            {
                transformedPlantIds.Clear();
                lastTickTransformed = Find.TickManager.TicksGame;
            }
            var thisPlant = parent as Plant;
            if (transformedPlantIds.Contains(thisPlant.thingIDNumber))
            {
                return;
            }

            var group = CollectGroup(thisPlant);
            if (group.Any())
            {
                foreach (var plant in group)
                {
                    transformedPlantIds.Add(plant.thingIDNumber);
                }
                TransformGroup(group);
            }
        }

        public const float TransformationGrowthThreshold = 0.999f;

        private List<Plant> CollectGroup(Plant thisPlant)
        {
            if (Props.checkCondition == TransformationCheckType.Square)
            {
                int sideLength = Props.minNeighbors;
                int requiredCount = sideLength * sideLength;

                for (int dx = 0; dx < sideLength; dx++)
                {
                    for (int dz = 0; dz < sideLength; dz++)
                    {
                        IntVec3 corner = thisPlant.Position - new IntVec3(dx, 0, dz);
                        CellRect rect = new CellRect(corner.x, corner.z, sideLength, sideLength);
                        
                        var potentialGroup = new List<Plant>();
                        bool fit = true;

                        foreach (IntVec3 cell in rect)
                        {
                            if (!cell.InBounds(parent.Map)) { fit = false; break; }
                            
                            Plant p = cell.GetPlant(parent.Map);
                            if (p != null && p.def == parent.def && p.Growth >= TransformationGrowthThreshold)
                            {
                                potentialGroup.Add(p);
                            }
                        }

                        if (fit && potentialGroup.Count == requiredCount)
                        {
                            return potentialGroup;
                        }
                        
                        if (fit && potentialGroup.Count >= requiredCount - 1 && potentialGroup.Contains(thisPlant))
                        {
                             return potentialGroup;
                        }
                    }
                }
            }
            else if (Props.checkCondition == TransformationCheckType.Line)
            {
                int length = Props.minNeighbors + 1;

                for (int i = 0; i < length; i++)
                {
                    IntVec3 start = thisPlant.Position - new IntVec3(i, 0, 0);
                    var potentialGroup = new List<Plant>();
                    bool fit = true;
                    for (int j = 0; j < length; j++)
                    {
                        IntVec3 cell = start + new IntVec3(j, 0, 0);
                        Plant p = cell.GetPlant(parent.Map);
                        if (p != null && p.def == parent.def && p.Growth >= TransformationGrowthThreshold) potentialGroup.Add(p);
                        else { fit = false; break; }
                    }
                    if (fit) return potentialGroup;
                }

                for (int i = 0; i < length; i++)
                {
                    IntVec3 start = thisPlant.Position - new IntVec3(0, 0, i);
                    var potentialGroup = new List<Plant>();
                    bool fit = true;
                    for (int j = 0; j < length; j++)
                    {
                        IntVec3 cell = start + new IntVec3(0, 0, j);
                        Plant p = cell.GetPlant(parent.Map);
                        if (p != null && p.def == parent.def && p.Growth >= TransformationGrowthThreshold) potentialGroup.Add(p);
                        else { fit = false; break; }
                    }
                    if (fit) return potentialGroup;
                }
            }
            else
            {
                return new List<Plant> { thisPlant };
            }

            return new List<Plant>();
        }

        private void TransformGroup(List<Plant> plants)
        {
            Map map = parent.Map;
            ThingDef resultDef = Props.resultThingDef;

            int minX = int.MaxValue, minZ = int.MaxValue;
            int maxX = int.MinValue, maxZ = int.MinValue;

            foreach (var p in plants)
            {
                if (p.Position.x < minX) minX = p.Position.x;
                if (p.Position.z < minZ) minZ = p.Position.z;
                if (p.Position.x > maxX) maxX = p.Position.x;
                if (p.Position.z > maxZ) maxZ = p.Position.z;
            }

            CellRect plantBounds = new CellRect(minX, minZ, (maxX - minX) + 1, (maxZ - minZ) + 1);

            if (GetBestRotationAndPosition(resultDef, plantBounds, map, plants, out Rot4 bestRot, out IntVec3 bestPos))
            {
                foreach (var p in plants)
                {
                    if (!p.Destroyed) p.Destroy();
                }

                var thing = GenSpawn.Spawn(resultDef, bestPos, map, bestRot);
                if (thing.def.CanHaveFaction)
                {
                    thing.SetFaction(Faction.OfPlayer);
                }
            }
            else
            {
                Log.Warning($"[PlantTransformer] Could not fit {resultDef.defName} into the plant shape.");
            }
        }

        private bool GetBestRotationAndPosition(ThingDef def, CellRect plantBounds, Map map, List<Plant> plants, out Rot4 finalRot, out IntVec3 finalPos)
        {
            var candidates = new List<PlacementCandidate>();
            bool hasInteractionCell = def.hasInteractionCell;

            for (int i = 0; i < 4; i++)
            {
                Rot4 rot = new Rot4(i);
                IntVec2 rotatedSize = rot.IsHorizontal ? new IntVec2(def.size.z, def.size.x) : def.size;

                if (rotatedSize.x == plantBounds.Width && rotatedSize.z == plantBounds.Height)
                {
                    foreach (IntVec3 cell in plantBounds)
                    {
                        if (GenAdj.OccupiedRect(cell, rot, def.size) == plantBounds)
                        {
                            candidates.Add(new PlacementCandidate { Rotation = rot, Position = cell });
                            break;
                        }
                    }
                }
            }

            if (candidates.Count == 0)
            {
                finalRot = Rot4.North;
                finalPos = plantBounds.CenterCell;
                return false;
            }

            if (hasInteractionCell)
            {
                for (int i = candidates.Count - 1; i >= 0; i--)
                {
                    var cand = candidates[i];
                    IntVec3 interactCell = ThingUtility.InteractionCellWhenAt(def, cand.Position, cand.Rotation, map);
                    
                    if (!interactCell.InBounds(map) || !interactCell.Standable(map))
                    {
                        candidates.RemoveAt(i);
                    }
                }
            }

            if (candidates.Count == 0)
            {
                return GetBestRotationAndPosition_GeometricOnly(def, plantBounds, out finalRot, out finalPos);
            }

            var plantPositions = new HashSet<IntVec3>(plants.Select(p => p.Position));
            IntVec3? internalGapCell = null;
            foreach (var cell in plantBounds)
            {
                if (!plantPositions.Contains(cell))
                {
                    internalGapCell = cell;
                    break; 
                }
            }

            foreach (var cand in candidates)
            {
                cand.Score = 0;

                if (!hasInteractionCell && internalGapCell.HasValue)
                {
                    IntVec3 faceCell = cand.Position + cand.Rotation.FacingCell; 
                    IntVec3 fictionalInteraction = ThingUtility.InteractionCellWhenAt(def, cand.Position, cand.Rotation, map);
                    if (fictionalInteraction == internalGapCell.Value)
                    {
                        cand.Score += 1000;
                    }
                }

                CellRect rect = GenAdj.OccupiedRect(cand.Position, cand.Rotation, def.size);
                int freeCells = 0;
                
                IEnumerable<IntVec3> frontEdge = GetEdgeCells(rect, cand.Rotation);
                
                foreach (var cell in frontEdge)
                {
                    IntVec3 frontCell = cell + cand.Rotation.FacingCell;
                    if (frontCell.InBounds(map) && frontCell.Standable(map) && map.thingGrid.ThingsListAt(frontCell).Count == 0)
                    {
                        freeCells++;
                    }
                }
                cand.Score += freeCells;
            }

            var bestCandidate = candidates.OrderByDescending(x => x.Score).ThenBy(x => Rand.Value).First();
            finalRot = bestCandidate.Rotation;
            finalPos = bestCandidate.Position;
            return true;
        }

        private bool GetBestRotationAndPosition_GeometricOnly(ThingDef def, CellRect plantBounds, out Rot4 rot, out IntVec3 pos)
        {
            for (int i = 0; i < 4; i++)
            {
                Rot4 r = new Rot4(i);
                IntVec2 rotatedSize = r.IsHorizontal ? new IntVec2(def.size.z, def.size.x) : def.size;
                if (rotatedSize.x == plantBounds.Width && rotatedSize.z == plantBounds.Height)
                {
                    foreach (IntVec3 cell in plantBounds)
                    {
                        if (GenAdj.OccupiedRect(cell, r, def.size) == plantBounds)
                        {
                            rot = r;
                            pos = cell;
                            return true;
                        }
                    }
                }
            }
            rot = Rot4.North;
            pos = plantBounds.CenterCell;
            return false;
        }

        private IEnumerable<IntVec3> GetEdgeCells(CellRect rect, Rot4 side)
        {
            if (side == Rot4.North)
            {
                for (int x = rect.minX; x <= rect.maxX; x++) yield return new IntVec3(x, 0, rect.maxZ);
            }
            else if (side == Rot4.South)
            {
                for (int x = rect.minX; x <= rect.maxX; x++) yield return new IntVec3(x, 0, rect.minZ);
            }
            else if (side == Rot4.East)
            {
                for (int z = rect.minZ; z <= rect.maxZ; z++) yield return new IntVec3(rect.maxX, 0, z);
            }
            else
            {
                for (int z = rect.minZ; z <= rect.maxZ; z++) yield return new IntVec3(rect.minX, 0, z);
            }
        }

        private class PlacementCandidate
        {
            public Rot4 Rotation;
            public IntVec3 Position;
            public int Score;
        }
    }
}
