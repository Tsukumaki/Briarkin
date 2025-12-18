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

    public class CompPlantTransformer : CompPlantTransformerBase
    {
        private CompProperties_PlantTransformer Props => props as CompProperties_PlantTransformer;

        public override void TryTransform()
        {
            var group = CollectGroup();
            if (group.Count >= Props.minNeighbors + 1)
            {
                TransformGroup(group);
            }
        }

        private List<Plant> CollectGroup()
        {
            List<Plant> group = new List<Plant>();

            if (parent is Plant thisPlant && thisPlant.Growth >= 1f)
            {
                group.Add(thisPlant);
            }
            else
            {
                return group;
            }

            if (Props.checkCondition == TransformationCheckType.Square)
            {
                CellRect rect = CellRect.CenteredOn(parent.Position, 1);
                foreach (IntVec3 c in rect)
                {
                    if (c != parent.Position && c.InBounds(parent.Map))
                    {
                        Plant p = c.GetPlant(parent.Map);
                        if (p is Plant plant && plant.def == parent.def && plant.Growth >= 1f)
                        {
                            group.Add(plant);
                        }
                    }
                }
            }
            else if (Props.checkCondition == TransformationCheckType.Line)
            {
                foreach (IntVec3 dir in GenAdj.CardinalDirections)
                {
                    IntVec3 cur = parent.Position + dir;
                    int plantsInDirection = 0;
                    while (cur.InBounds(parent.Map))
                    {
                        Plant p = cur.GetPlant(parent.Map);
                        if (p is Plant plant && plant.def == parent.def && plant.Growth >= 1f)
                        {
                            group.Add(plant);
                            plantsInDirection++;
                            cur += dir;
                        }
                        else break;
                    }
                }
            }

            var distinctGroup = group.Distinct().ToList();
            return distinctGroup;
        }

        private void TransformGroup(List<Plant> plants)
        {
            var map = parent.Map;
            int minX = plants.Min(p => p.Position.x);
            int maxX = plants.Max(p => p.Position.x);
            int minZ = plants.Min(p => p.Position.z);
            int maxZ = plants.Max(p => p.Position.z);
            IntVec3 formationCenter = new IntVec3(
                (minX + maxX) / 2,
                0,
                (minZ + maxZ) / 2
            );
            Rot4 bestRotation = DetermineBestRotation(Props.resultThingDef, formationCenter, map, plants);

            foreach (var p in plants)
            {
                p.Destroy();
            }

            var thing = GenSpawn.Spawn(Props.resultThingDef, formationCenter, map, bestRotation);

            if (thing.def.CanHaveFaction)
            {
                thing.SetFaction(Faction.OfPlayer);
            }
        }

        private Rot4 DetermineBestRotation(ThingDef def, IntVec3 position, Map map, List<Plant> sourcePlants)
        {
            if (def.rotatable is false)
            {
                return Rot4.North;
            }
            IntVec2 size = def.size;

            List<Rot4> validRotations = GetValidRotationsFromPlantFormation(sourcePlants, def);

            if (validRotations.Count == 0)
            {
                validRotations = new List<Rot4> { Rot4.North, Rot4.East, Rot4.South, Rot4.West };
            }

            Dictionary<Rot4, float> rotationScores = new Dictionary<Rot4, float>();

            foreach (Rot4 rot in validRotations)
            {
                float score = 0f;
                float elongatedScore = ScoreElongatedOrientation(def, rot);
                float interactionScore = ScoreInteractionAccessibility(def, position, rot, map);
                float wallScore = ScoreFacingAwayFromWalls(def, position, rot, map);
                score = elongatedScore + interactionScore + wallScore;
                rotationScores[rot] = score;
            }

            var bestRotation = rotationScores.OrderByDescending(kvp => kvp.Value).First().Key;
            return bestRotation;
        }

        private List<Rot4> GetValidRotationsFromPlantFormation(List<Plant> plants, ThingDef buildingDef)
        {
            List<Rot4> validRotations = new List<Rot4>();

            if (plants.Count <= 1 || (buildingDef.size.x == 1 && buildingDef.size.z == 1))
            {
                return validRotations;
            }

            if (Props.checkCondition == TransformationCheckType.Line)
            {
                bool hasHorizontalSpread = false;
                bool hasVerticalSpread = false;

                IntVec3 firstPos = plants[0].Position;

                foreach (Plant plant in plants)
                {
                    if (plant.Position.x != firstPos.x)
                    {
                        hasHorizontalSpread = true;
                    }
                    if (plant.Position.z != firstPos.z)
                    {
                        hasVerticalSpread = true;
                    }
                }
                if (hasHorizontalSpread && !hasVerticalSpread)
                {
                    validRotations.Add(Rot4.North);
                    validRotations.Add(Rot4.South);
                }
                else if (hasVerticalSpread && !hasHorizontalSpread)
                {
                    validRotations.Add(Rot4.East);
                    validRotations.Add(Rot4.West);
                }
            }
            return validRotations;
        }

        private float ScoreElongatedOrientation(ThingDef def, Rot4 rot)
        {
            IntVec2 size = def.size;
            IntVec2 rotatedSize;

            if (rot == Rot4.North || rot == Rot4.South)
            {
                rotatedSize = size;
            }
            else
            {
                rotatedSize = new IntVec2(size.z, size.x);
            }


            if (rotatedSize.x > rotatedSize.z)
            {
                return 10f;
            }
            else if (rotatedSize.x < rotatedSize.z)
            {
                return 0f;
            }

            return 5f;
        }

        private float ScoreInteractionAccessibility(ThingDef def, IntVec3 position, Rot4 rot, Map map)
        {
            float score = 0f;

            if (def.hasInteractionCell)
            {
                IntVec3 interactionCell = ThingUtility.InteractionCellWhenAt(def, position, rot, map);

                if (interactionCell.InBounds(map))
                {
                    Building edifice = interactionCell.GetEdifice(map);
                    bool isBlocked = interactionCell.Filled(map) ||
                                   (edifice != null && !(edifice is Building_Door));

                    if (!isBlocked)
                    {
                        IntVec3 beyondCell = interactionCell + rot.FacingCell;
                        if (beyondCell.InBounds(map) && beyondCell.Standable(map))
                        {
                            score += 25f;
                        }
                        else
                        {
                            score += 15f;
                        }
                    }
                    else
                    {
                        score -= 100f;
                    }
                }
            }
            return score;
        }

        private float ScoreFacingAwayFromWalls(ThingDef def, IntVec3 position, Rot4 rot, Map map)
        {
            float score = 0f;
            IntVec3 facingDirection = rot.FacingCell;
            int wallsInFront = 0;
            int wallsBehind = 0;
            int openSpaceInFront = 0;
            int checkDepth = Mathf.Max(def.size.x, def.size.z) + 2;

            for (int i = 1; i <= checkDepth; i++)
            {
                IntVec3 frontCell = position + (facingDirection * i);
                IntVec3 backCell = position - (facingDirection * i);

                if (frontCell.InBounds(map))
                {
                    if (IsWallOrEdge(frontCell, map))
                    {
                        wallsInFront++;
                    }
                    else if (frontCell.Standable(map))
                    {
                        openSpaceInFront++;
                    }
                }
                else
                {
                    wallsInFront++;
                }

                if (backCell.InBounds(map) && IsWallOrEdge(backCell, map))
                {
                    wallsBehind++;
                }
            }


            score += openSpaceInFront * 8f;
            score += wallsBehind * 5f;
            score -= wallsInFront * 12f;

            CellRect occupiedRect = GenAdj.OccupiedRect(position, rot, def.size);

            foreach (IntVec3 cell in occupiedRect.AdjacentCells)
            {
                if (!cell.InBounds(map)) continue;

                if (IsWallOrEdge(cell, map))
                {
                    IntVec3 dirToWall = cell - position;
                    float alignment = Vector3.Dot(facingDirection.ToVector3(), dirToWall.ToVector3().normalized);

                    if (alignment > 0.3f)
                    {
                        score -= 8f;
                    }
                    else if (alignment < -0.3f)
                    {
                        score += 4f;
                    }
                }
            }

            return score;
        }

        private bool IsWallOrEdge(IntVec3 cell, Map map)
        {
            if (!cell.InBounds(map)) return true;

            Building edifice = cell.GetEdifice(map);
            if (edifice != null)
            {
                return true;
            }
            return false;
        }
    }
}
