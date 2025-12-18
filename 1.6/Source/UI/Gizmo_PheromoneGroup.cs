using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using RimWorld;
using Verse.Sound;

namespace Briarkin
{
    [StaticConstructorOnStartup]
    public class Gizmo_PheromoneGroup : Gizmo
    {
        private PheromoneControlGroup controlGroup;

        public Gizmo_PheromoneGroup(PheromoneControlGroup controlGroup)
        {
            this.controlGroup = controlGroup;
            Order = -80f + controlGroup.index;
        }

        public override float GetWidth(float maxWidth) => 130f;

        public override GizmoResult GizmoOnGUI(Vector2 topLeft, float maxWidth, GizmoRenderParms parms)
        {
            controlGroup.ValidateThralls();

            Rect rect = new Rect(topLeft.x, topLeft.y, GetWidth(maxWidth), 75f);
            Rect inner = rect.ContractedBy(6f);
            Material material = (parms.lowLight || controlGroup.thralls.Count == 0) ? TexUI.GrayscaleGUI : null;
            GUI.color = parms.lowLight ? Command.LowLightBgColor : Color.white;
            GenUI.DrawTextureWithMaterial(rect, parms.shrunk ? Command.BGTexShrunk : Command.BGTex, material);
            GUI.color = Color.white;
            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.UpperLeft;
            string label = "Bri_PheromoneGroup".Translate(controlGroup.index + 1);
            Rect labelRect = inner;
            Vector2 labelSize = Text.CalcSize(label);
            labelRect.width = labelSize.x;
            labelRect.height = labelSize.y;
            Widgets.Label(labelRect, label);
            if (Mouse.IsOver(labelRect))
            {
                Widgets.DrawHighlight(labelRect);
                if (Widgets.ButtonInvisible(labelRect))
                {
                    Find.Selector.ClearSelection();
                    foreach (var t in controlGroup.thralls)
                    {
                        if (t.Spawned && t.Map == Find.CurrentMap) Find.Selector.Select(t);
                    }
                    return new GizmoResult(GizmoState.Interacted, Event.current);
                }
            }
            if (controlGroup.thralls.Count == 0)
            {
                GUI.color = ColoredText.SubtleGrayColor;
                Text.Anchor = TextAnchor.MiddleCenter;
                Widgets.Label(inner, "(" + "Bri_NoThralls".Translate() + ")");
                Text.Anchor = TextAnchor.UpperLeft;
                GUI.color = Color.white;
                if (Event.current.type == EventType.MouseDown && Event.current.button == 1 && Mouse.IsOver(rect))
                {
                    return new GizmoResult(GizmoState.OpenedFloatMenu, Event.current);
                }

                return new GizmoResult(GizmoState.Clear);
            }
            Rect gridRect = new Rect(inner.x, inner.y + 26f + 4f, inner.width, inner.height - 26f - 4f);
            float cellSize = gridRect.height;
            int cols = 0;
            int rows = 0;
            for (float s = cellSize; s >= 0f; s -= 1f)
            {
                cols = Mathf.FloorToInt(gridRect.width / s);
                rows = Mathf.FloorToInt(gridRect.height / s);
                if (cols * rows >= controlGroup.thralls.Count)
                {
                    cellSize = s;
                    break;
                }
            }

            float xOffset = (gridRect.width - (float)cols * cellSize) / 2f;
            float yOffset = (gridRect.height - (float)rows * cellSize) / 2f;
            int drawnCount = 0;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (drawnCount >= controlGroup.thralls.Count) break;

                    Pawn thrall = controlGroup.thralls[drawnCount];
                    Rect cellRect = new Rect(gridRect.x + c * cellSize + xOffset, gridRect.y + r * cellSize + yOffset, cellSize, cellSize);
                    RenderTexture image = PortraitsCache.Get(thrall, new Vector2(cellSize, cellSize), Rot4.South, cameraZoom: 1.5f);
                    GUI.DrawTexture(cellRect, image);
                    if (Mouse.IsOver(cellRect))
                    {
                        Widgets.DrawHighlight(cellRect);
                        MouseoverSounds.DoRegion(cellRect, SoundDefOf.Mouseover_Command);
                        if (Event.current.type == EventType.MouseDown)
                        {
                            if (Event.current.button == 1)
                            {
                                ShowThrallContextMenu(thrall);
                            }
                            else
                            {
                                if (Event.current.shift) Find.Selector.Select(thrall);
                                else CameraJumper.TryJumpAndSelect(thrall);
                            }
                            return new GizmoResult(GizmoState.Interacted, Event.current);
                        }
                    }
                    if (Find.Selector.IsSelected(thrall))
                    {
                        SelectionDrawerUtility.DrawSelectionOverlayOnGUI(thrall, cellRect, 0.8f / (float)cols, 20f);
                    }

                    drawnCount++;
                }
            }
            if (Find.WindowStack.FloatMenu == null)
            {
                TooltipHandler.TipRegion(rect, () =>
                {
                    string text = "Bri_PheromoneGroup".Translate(controlGroup.index + 1).Colorize(ColoredText.TipSectionTitleColor) + "\n\n";
                    text += "Bri_SelectGroupThralls".Translate() + "\n";
                    var entries = controlGroup.thralls.Select(t => t.LabelShortCap).ToList();
                    if (entries.Any()) text += entries.ToLineList(" - ");
                    return text;
                }, 928374);
            }
            if (Event.current.type == EventType.MouseDown && Event.current.button == 1 && Mouse.IsOver(rect))
            {
                return new GizmoResult(GizmoState.OpenedFloatMenu, Event.current);
            }

            return new GizmoResult(GizmoState.Clear);
        }

        private void ShowThrallContextMenu(Pawn thrall)
        {
            List<FloatMenuOption> options = new List<FloatMenuOption>();
            var allGroups = controlGroup.gene.ControlGroups;
            for (int i = 0; i < allGroups.Count; i++)
            {
                int groupIndex = i;
                var group = allGroups[i];

                if (group.thralls.Contains(thrall) is false)
                {
                    string label = "Bri_AssignToGroup".Translate(groupIndex + 1);
                    options.Add(new FloatMenuOption(label, delegate
                    {
                        controlGroup.thralls.Remove(thrall);
                        if (!group.thralls.Contains(thrall))
                        {
                            group.thralls.Add(thrall);
                        }
                    }));
                }
            }
            Find.WindowStack.Add(new FloatMenu(options));
        }
    }
}
