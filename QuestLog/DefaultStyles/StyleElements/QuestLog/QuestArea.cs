using QuestBooks.QuestLog.DefaultElements;
using System.Linq;
using System.Reflection;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameInput;

namespace QuestBooks.QuestLog.DefaultStyles
{
    public partial class BasicQuestLogStyle
    {
        private const float MaxZoom = 4f;

        private float questElementSwipeOffset = 0f;
        private Vector2 minQuestAreaOffset => UseDesigner ? new(float.MinValue) : SelectedChapter.MinViewPoint;
        private Vector2 maxQuestAreaOffset => UseDesigner ? new(float.MaxValue) : SelectedChapter.MaxViewPoint + defaultCanvasSize * (1f - 1f / Zoom);

        /// The minimum zoom level that fits the entire canvas in the viewport
        private float MinFitZoom
        {
            get
            {
                if (UseDesigner || SelectedChapter is null)
                    return 0.1f;

                Vector2 canvasSize = SelectedChapter.MaxViewPoint + defaultCanvasSize - SelectedChapter.MinViewPoint;
                float fitZoomX = defaultCanvasSize.X / canvasSize.X;
                float fitZoomY = defaultCanvasSize.Y / canvasSize.Y;
                return float.Max(float.Min(fitZoomX, fitZoomY), 0.1f);
            }
        }

        /// The offset that centers the canvas in the viewport at the current zoom level
        private Vector2 CenteredOffset
        {
            get
            {
                if (SelectedChapter is null)
                    return Vector2.Zero;

                Vector2 canvasSize = (SelectedChapter.MaxViewPoint + defaultCanvasSize) - SelectedChapter.MinViewPoint;
                Vector2 canvasCenter = SelectedChapter.MinViewPoint + canvasSize / 2;
                Vector2 visibleArea = defaultCanvasSize / Zoom;
                return canvasCenter - visibleArea / 2;
            }
        }

        /// Returns which axes can pan at the current zoom level (canvas extends beyond viewport)
        /// X component is 1 if horizontal panning is allowed, 0 otherwise
        /// Y component is 1 if vertical panning is allowed, 0 otherwise
        private (bool canPanX, bool canPanY) CanPanAxes
        {
            get
            {
                if (UseDesigner || SelectedChapter is null)
                    return (true, true);

                Vector2 canvasSize = (SelectedChapter.MaxViewPoint + defaultCanvasSize) - SelectedChapter.MinViewPoint;
                Vector2 visibleArea = defaultCanvasSize / Zoom;

                return (canvasSize.X > visibleArea.X, canvasSize.Y > visibleArea.Y);
            }
        }

        private Vector2? cachedRightClick = null;
        private Vector2 cachedOffset = Vector2.Zero;

        private void UpdateQuestArea(Rectangle questArea, Vector2 scaledMouse)
        {
            // These are the things like placing new elements or region toggles
            if (UseDesigner)
                HandleQuestRegionTools();

            bool mouseInBounds = questArea.Contains(scaledMouse.ToPoint());
            SwitchTargets(questAreaTarget, BlendState.AlphaBlend);
            DrawTasks.Add(_ => Main.graphics.GraphicsDevice.Clear(Color.Transparent));

            var (canPanX, canPanY) = CanPanAxes;
            bool canPan = UseDesigner || canPanX || canPanY;

            if ((mouseInBounds || cachedRightClick is not null) && (SelectedChapter?.EnableShifting ?? false) && canPan)
            {
                if (RightMouseJustPressed)
                {
                    cachedRightClick = scaledMouse;
                    cachedOffset = QuestAreaOffset;
                }

                else if (RightMouseHeld)
                {
                    Vector2 delta = ((scaledMouse - (cachedRightClick ?? Vector2.Zero)) / TargetScale) / Zoom;

                    // Only apply panning on axes that allow it (non-designer mode)
                    if (!UseDesigner)
                    {
                        if (!canPanX)
                            delta.X = 0;

                        if (!canPanY)
                            delta.Y = 0;
                    }

                    QuestAreaOffset = cachedOffset - delta;
                }

                else if (RightMouseJustReleased)
                {
                    if (QuestAreaOffset == cachedOffset)
                        JustMoved = true;

                    cachedRightClick = null;
                    cachedOffset = Vector2.Zero;
                }
            }

            int scrollAmount = PlayerInput.ScrollWheelDeltaForUI / 6;

            if (mouseInBounds && scrollAmount != 0 && cachedRightClick is null && (SelectedChapter?.EnableShifting ?? false))
            {
                float oldZoom = Zoom;
                Zoom += scrollAmount * 0.005f;
                Zoom = float.Min(Zoom, MaxZoom);
                Zoom = float.Max(Zoom, MinFitZoom);

                // Adjust offset to keep the mouse's canvas position stable
                QuestAreaOffset += scaledMouse / TargetScale * (1 / oldZoom - 1 / Zoom);
            }

            if (SelectedChapter?.EnableShifting ?? false)
            {
                // Clamp zoom to minimum fit zoom
                if (!UseDesigner && Zoom <= MinFitZoom)
                    Zoom = MinFitZoom;

                if (UseDesigner)
                {
                    QuestAreaOffset = new(float.Min(QuestAreaOffset.X, maxQuestAreaOffset.X), float.Min(QuestAreaOffset.Y, maxQuestAreaOffset.Y));
                    QuestAreaOffset = new(float.Max(QuestAreaOffset.X, minQuestAreaOffset.X), float.Max(QuestAreaOffset.Y, minQuestAreaOffset.Y));
                }
                else
                {
                    // Center on axes where canvas fits, clamp on axes where it extends
                    Vector2 centered = CenteredOffset;
                    (canPanX, canPanY) = CanPanAxes;

                    float offsetX = canPanX
                        ? float.Clamp(QuestAreaOffset.X, minQuestAreaOffset.X, maxQuestAreaOffset.X)
                        : centered.X;
                    float offsetY = canPanY
                        ? float.Clamp(QuestAreaOffset.Y, minQuestAreaOffset.Y, maxQuestAreaOffset.Y)
                        : centered.Y;
                    QuestAreaOffset = new(offsetX, offsetY);
                }
            }

            // Scale based on target size
            // This makes sure that no matter the scale, the canvas has the same "size" for elements to draw to
            Matrix transform = Matrix.CreateTranslation(questElementSwipeOffset, 0f, 0f) * Matrix.CreateScale(TargetScale);
            Vector2 placementPosition = scaledMouse / TargetScale / Zoom + QuestAreaOffset;

            // Switch draw matrices
            DrawTasks.Add(sb =>
            {
                sb.GetDrawParameters(out var blend, out var sampler, out var depth, out var raster, out var effect, out var matrix);
                sb.End();
                sb.Begin(SpriteSortMode.Deferred, blend, sampler, depth, raster, effect, matrix * transform);
            });

            // This does the backdrop, grid, etc
            if (UseDesigner)
                DesignerPreQuestRegion(placementPosition);

            // Sort the elements if requested
            SortedElements ??= SelectedChapter?.Elements.OrderBy(x => x.DrawPriority).ToArray() ?? null;

            // Get the top-most element that is being hovered
            // .ToArray() here so that the Where query doesn't loop all elements multiple times
            // Only while the mouse is in the quest area: an element drawn past its edge mustn't set hover text over the library
            var hoveredElements = mouseInBounds ? SortedElements?.Where(x => x.IsHovered(placementPosition, QuestAreaOffset, Zoom, ref MouseTooltip)).ToArray() ?? [] : [];
            QuestLogElement lastHoveredElement = !mouseInBounds ? null :
                // A connector attaches to the hovered element, so while placing one, hover the top element it can attach to,
                // whether or not it's selected, and skip anything it can't (lines, decorations) to reach what's beneath
                UseDesigner && placingElement is Connector ? hoveredElements.LastOrDefault(x => x is IConnectable) :
                hoveredElements.LastOrDefault(x =>
                    SelectedElement is null ||                    // No element selected -----------------> top element
                    !UseDesigner ||                               // Out of designer ---------------------> top element
                    !hoveredElements.Contains(SelectedElement) || // Previous element no longer hovered --> top element
                    // ------------------------------------------ // If none of the above, get the next highest element
                    Array.FindIndex(SortedElements, e => e == x) < Array.FindIndex(SortedElements, e => e == SelectedElement),
                    null); // If there are no elements left after the above steps, deselect

            HoveredElement = lastHoveredElement;

            if (LeftMouseJustReleased && (lastHoveredElement is not null || (lastHoveredElement is null && SelectedElement is not null && mouseInBounds)) && placingElement is null && !movingAnchor && !movingMaxView)
            {
                QuestLogElement element = lastHoveredElement == SelectedElement ? null : lastHoveredElement;

                if (element is not null)
                    SoundEngine.PlaySound(SoundID.MenuTick);

                if (!UseDesigner)
                {
                    // Clicking an element clears its notification, even when the click closes its open info page
                    if (lastHoveredElement is not null)
                        lastHoveredElement.HasNotification = false;

                    element?.OnSelect();
                }

                // Some elements (like quest jumps) act on click without opening or closing an info page
                bool keepInfoPage = !UseDesigner && element is not null && !element.HasInfoPage && element.KeepsInfoPage;

                if (!keepInfoPage)
                {
                    element = ((element?.HasInfoPage ?? false) || UseDesigner) ? element : null;
                    swipingBetweenInfoPages = element is not null && SelectedElement is not null;
                    bool swiping = swipingBetweenInfoPages || (element is null != SelectedElement is null);
                    SelectedElement = (element?.HasInfoPage ?? false) || UseDesigner ? element : null;

                    if (swiping)
                        questInfoSwipeOffset = questInfoTarget.Height * (element is null ? -1 : 1);
                }
            }

            if (questElementSwipeOffset != 0f)
            {
                questElementSwipeOffset = MathHelper.Lerp(questElementSwipeOffset, 0f, 0.22f);

                if (Math.Abs(questElementSwipeOffset) < 0.5f)
                    questElementSwipeOffset = 0f;
            }

            DrawTasks.Add(sb =>
            {
                sb.GetDrawParameters(out var blend, out var sampler, out var depth, out var raster, out var effect, out var matrix);
                sb.End();
                sb.Begin(SpriteSortMode.Deferred, blend, SamplerState.PointClamp, depth, raster, effect, matrix);

                // Draw elements
                if (SortedElements is not null)
                    foreach (var element in SortedElements.Where(x => x.VisibleOnCanvas()))
                        element.DrawToCanvas(sb, QuestAreaOffset, Zoom, SelectedElement == element, lastHoveredElement == element);

                sb.End();

                // Draw the previously-rendered target along with the new elements if being swiped
                if (questElementSwipeOffset != 0f)
                {
                    sb.Begin(SpriteSortMode.Deferred, blend, sampler, depth, raster, effect, matrix);
                    float xOffset = -float.Sign(questElementSwipeOffset) * (previousQuestAreaTarget.Width - Math.Abs(questElementSwipeOffset));
                    sb.Draw(previousQuestAreaTarget, new Vector2(xOffset, 0f), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
                    return;
                }

                // Draw our content to a secondary target so that we can swipe when new elements are selected
                sb.GraphicsDevice.SetRenderTarget(previousQuestAreaTarget);
                sb.GraphicsDevice.Clear(Color.Transparent);
                sb.Begin(SpriteSortMode.Deferred, TargetCopying, sampler, depth, raster, effect, Matrix.Identity);

                sb.Draw(questAreaTarget, Vector2.Zero, Color.White);

                sb.End();
                sb.GraphicsDevice.SetRenderTarget(questAreaTarget);
                sb.Begin(SpriteSortMode.Deferred, blend, sampler, depth, raster, effect, matrix);
            });

            // This is things like the placement preview and actually placing elements
            if (UseDesigner)
            {
                DesignerPostQuestRegion(placementPosition, mouseInBounds);
                DrawSelectionReadout(questArea);
            }

            // Cache the view to return to when re-selecting this chapter
            if (SelectedChapter?.EnableShifting ?? false)
                CachedViews[SelectedChapter] = (QuestAreaOffset, Zoom);

            SwitchTargets(null);
        }

        /// <summary>
        /// While an element is selected, shows a small darkened box in the bottom-right corner of the quest area with the element's type
        /// and the position a quest jump would use to link to it (its <see cref="QuestJumpElement.JumpPosition"/>).<br/>
        /// <paramref name="questArea"/> is the visible quest area in render target pixels, inside the faded edges.
        /// </summary>
        private void DrawSelectionReadout(Rectangle questArea)
        {
            if (SelectedElement is null)
                return;

            string position = TryGetLinkPosition(SelectedElement, out Vector2 linkPosition) ? $"{linkPosition.X}, {linkPosition.Y}" : "-";
            string[] lines = [$"Type: {SelectedElement.GetType().Name}", $"Pos: {position}"];

            const float textScale = 0.3f;
            const float stroke = 1.5f;
            const int padding = 6;
            const int margin = 4;

            var font = FontAssets.DeathText.Value;
            Vector2[] sizes = lines.Select(line => font.MeasureString(line) * textScale).ToArray();
            int width = (int)Math.Ceiling(sizes.Max(size => size.X) + stroke * 2f) + padding * 2;
            int lineHeight = (int)Math.Ceiling(sizes.Max(size => size.Y));
            int height = lineHeight * lines.Length + padding * 2;

            // Elements draw in unscaled canvas units; the quest area is in target pixels
            int right = (int)(questArea.Right / TargetScale) - margin;
            int bottom = (int)(questArea.Bottom / TargetScale) - margin;
            Rectangle box = new(right - width, bottom - height, width, height);

            AddRectangle(box, Color.Black * 0.35f, fill: true);
            DrawTasks.Add(sb =>
            {
                for (int i = 0; i < lines.Length; i++)
                    sb.DrawOutlinedString(font, lines[i], new Vector2(box.X + padding + stroke, box.Y + padding + lineHeight * i), Vector2.Zero, textScale, stroke);
            });
        }

        /// <summary>
        /// The canvas position a quest jump would use to link to <paramref name="element"/>: its <c>CanvasPosition</c>, or the midpoint of a connector's ends.
        /// </summary>
        private bool TryGetLinkPosition(QuestLogElement element, out Vector2 position)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            Type type = element.GetType();

            if (type.GetProperty("CanvasPosition", flags) is { CanRead: true } property && property.PropertyType == typeof(Vector2))
            {
                position = (Vector2)property.GetValue(element);
                return true;
            }

            if (type.GetField("CanvasPosition", flags) is { } field && field.FieldType == typeof(Vector2))
            {
                position = (Vector2)field.GetValue(element);
                return true;
            }

            // Connector anchors are relative to the current view
            if (element is Connector { Source: not null, Destination: not null } connector)
            {
                position = (connector.Source.ConnectorAnchor + connector.Destination.ConnectorAnchor) * 0.5f + QuestAreaOffset;
                return true;
            }

            position = default;
            return false;
        }
    }
}
