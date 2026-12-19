using Mono.Cecil;
using Newtonsoft.Json;
using QuestBooks.Assets;
using QuestBooks.Systems;
using System.Collections.Generic;
using System.Linq;

namespace QuestBooks.QuestLog.DefaultElements
{
    [ElementTooltip("Connector")]
    public class Connector : QuestLogElement
    {
        public override float DrawPriority => 0.25f;

        [ElementTooltip("ConnectorThickness")]
        public float LineThickness { get; set; } = 5f;

        public IConnectable Source { get; set; } = null;

        public IConnectable Destination { get; set; } = null;

        public override bool IsHovered(Vector2 mousePosition, Vector2 canvasViewOffset, float zoom, ref string mouseTooltip)
        {
            if (!QuestLogDrawer.ActiveStyle.UseDesigner)
                return false;

            // mousePosition is already in logical canvas coordinates (zoom factored out)
            // so hitbox sizes should remain in logical units
            mousePosition -= canvasViewOffset;
            Vector2 lineAngle = Destination.ConnectorAnchor - Source.ConnectorAnchor;
            Vector2 mouseAngle = lineAngle.RotatedBy(-MathHelper.PiOver2);

            Vector2 intersection = GetPointOfIntersection(Destination.ConnectorAnchor, lineAngle, mousePosition, mouseAngle);
            if ((intersection - mousePosition).Length() > LineThickness)
                return false;

            Rectangle span = CenteredRectangle(Source.ConnectorAnchor + (lineAngle * 0.5f), new(Math.Abs(lineAngle.X), Math.Abs(lineAngle.Y)));
            return span.CreateMargin((int)(LineThickness * 0.5f)).Contains(mousePosition.ToPoint());
        }

        public override bool VisibleOnCanvas() => (Source.ConnectionVisible(Destination) && Destination.CompleteConnection(Source)) || QuestLogDrawer.ActiveStyle.UseDesigner;

        /// <summary>
        /// Distance, in canvas units, between the pulses travelling along a connection outside the editor.
        /// </summary>
        [JsonIgnore]
        public virtual float PulseSpacing => 90f;

        /// <summary>
        /// Speed, in canvas units per second, of the pulses travelling along a connection outside the editor.
        /// </summary>
        [JsonIgnore]
        public virtual float PulseSpeed => 30f;

        /// <summary>
        /// Length, in canvas units, of each piece a pulsing connection is drawn in to form its gradient.
        /// </summary>
        [JsonIgnore]
        public virtual float PulseResolution => 2f;

        /// <summary>
        /// Color of an incomplete connection between pulses.
        /// </summary>
        [JsonIgnore]
        public virtual Color PulseBaseColor => Color.DimGray;

        /// <summary>
        /// Color of an incomplete connection at a pulse's peak.
        /// </summary>
        [JsonIgnore]
        public virtual Color PulsePeakColor => Color.DarkGray;

        /// <summary>
        /// Color of a completed connection between pulses.
        /// </summary>
        [JsonIgnore]
        public virtual Color CompletePulseBaseColor => Color.LightGray;

        /// <summary>
        /// Color of a completed connection at a pulse's peak.
        /// </summary>
        [JsonIgnore]
        public virtual Color CompletePulsePeakColor => Color.White;

        /// <summary>
        /// Canvas length of this connection.
        /// </summary>
        [JsonIgnore]
        public float Length => (Destination.ConnectorAnchor - Source.ConnectorAnchor).Length();

        /// <summary>
        /// How far along a chain of connector points this connection starts, so pulses run on through each point without a jump.
        /// </summary>
        [JsonIgnore]
        public float PulseStart => Source is ConnectorPoint point ? point.PulseDistance : 0f;

        /// <summary>
        /// The pulse colour at the given distance along the chain this connection belongs to,
        /// in the completed (<paramref name="complete"/>) or incomplete palette.
        /// </summary>
        public Color PulseColor(float distance, bool complete)
        {
            float travelled = Main.GlobalTimeWrappedHourly * PulseSpeed;

            // 1 at a pulse's peak, falling off smoothly to 0 halfway between pulses
            float phase = (distance - travelled) / PulseSpacing;
            float wave = 0.5f + (0.5f * MathF.Cos(phase * MathHelper.TwoPi));
            return complete
                ? Color.Lerp(CompletePulseBaseColor, CompletePulsePeakColor, wave * wave)
                : Color.Lerp(PulseBaseColor, PulsePeakColor, wave * wave);
        }

        public override void DrawToCanvas(SpriteBatch spriteBatch, Vector2 canvasViewOffset, float zoom, bool selected, bool hovered)
        {
            bool designer = QuestLogDrawer.ActiveStyle.UseDesigner;
            bool active = Source.ConnectionActive(Destination);

            Color color =
                selected ? Color.Red :
                hovered ? Color.Yellow :
                active || designer ? Color.White : Color.DimGray;

            Vector2 source = Source.ConnectorAnchor;
            Vector2 destination = Destination.ConnectorAnchor;

            if (Math.Abs(destination.X - source.X) <= 1f)
                destination.X = source.X;
            if (Math.Abs(destination.Y - source.Y) <= 1f)
                destination.Y = source.Y;

            DrawPulsingConnection(spriteBatch, source, destination, PulseStart, !designer && active, zoom);
        }

        /// <summary>
        /// Draws a connection with pulses travelling from its source to its destination: <see cref="CompletePulseBaseColor"/> to <see cref="CompletePulsePeakColor"/>
        /// when <paramref name="complete"/>, otherwise <see cref="PulseBaseColor"/> to <see cref="PulsePeakColor"/>.<br/>
        /// <paramref name="source"/> and <paramref name="destination"/> are in canvas units (not yet multiplied by <paramref name="zoom"/>).<br/>
        /// <paramref name="startDistance"/> is how far along its chain of connector points the line begins (see <see cref="PulseStart"/>).
        /// </summary>
        protected virtual void DrawPulsingConnection(SpriteBatch spriteBatch, Vector2 source, Vector2 destination, float startDistance, bool complete, float zoom = 1f)
        {
            Vector2 line = destination - source;
            float length = line.Length();
            if (length <= 0f)
                return;

            Vector2 direction = line / length;
            float rotation = line.ToRotation();
            float scaledThickness = LineThickness * zoom;

            Texture2D texture = QuestAssets.BigPixel;
            int pieces = Math.Max(1, (int)Math.Ceiling(length / PulseResolution));
            float pieceLength = length / pieces;

            for (int i = 0; i < pieces; i++)
            {
                float start = i * pieceLength;
                float middle = start + (pieceLength * 0.5f);

                Color color = PulseColor(startDistance + middle, complete);

                // overlap each piece slightly so no seams show between them when rotated
                Vector2 center = (source + (direction * middle)) * zoom;
                float drawnLength = (pieceLength * zoom) + (i < pieces - 1 ? 1f : 0f);
                spriteBatch.Draw(texture, center, null, color, rotation, new Vector2(1f), new Vector2(drawnLength * 0.5f, scaledThickness * 0.5f), SpriteEffects.None, 0f);
            }
        }

        public override void DrawPlacementPreview(SpriteBatch spriteBatch, Vector2 mousePosition, Vector2 canvasViewOffset, float zoom)
        {
            if (Source is null)
            {
                Vector2 drawPos = (mousePosition - canvasViewOffset) * zoom;
                spriteBatch.Draw(QuestAssets.Connector, drawPos, null, Color.White, 0f, Vector2.Zero, zoom, SpriteEffects.None, 0f);
                return;
            }

            Vector2 source = Source.ConnectorAnchor * zoom;
            Vector2 destination = QuestLogDrawer.ActiveStyle.HoveredElement is IConnectable connection ? connection.ConnectorAnchor * zoom : (mousePosition - canvasViewOffset) * zoom;
            DrawConnection(spriteBatch, source, destination, Color.LightGray, zoom);
        }

        protected void DrawConnection(SpriteBatch spriteBatch, Vector2 source, Vector2 destination, Color color, float zoom = 1f)
        {
            Vector2 line = destination - source;
            Vector2 center = source + (line * 0.5f);

            float width = line.Length();
            float rotation = line.ToRotation();
            float scaledThickness = LineThickness * zoom;

            Texture2D texture = QuestAssets.BigPixel;
            spriteBatch.Draw(texture, center, null, color, rotation, new Vector2(1f), new Vector2(width * 0.5f, scaledThickness * 0.5f), SpriteEffects.None, 0f);

            if (QuestLogDrawer.ActiveStyle.UseDesigner)
            {
                Texture2D arrow = QuestAssets.ConnectorArrow;
                spriteBatch.Draw(arrow, center, null, color, rotation - MathHelper.PiOver4, arrow.Size() * 0.5f, zoom, SpriteEffects.None, 0f);
            }
        }

        public override bool PlaceOnCanvas(QuestChapter chapter, Vector2 mousePosition, Vector2 canvasViewOffset)
        {
            IConnectable connection = QuestLogDrawer.ActiveStyle.HoveredElement as IConnectable;

            if (Source is null || Source == connection)
            {
                if (connection is not null)
                    Source = connection;

                return false;
            }

            if (connection is not null)
            {
                Destination = connection;

                Source.Connections.Add(this);
                Destination.Connections.Add(this);

                return true;
            }

            return false;
        }

        public override void OnDelete()
        {
            Source.Connections.Remove(this);
            Destination.Connections.Remove(this);
        }

        public override void DrawDesignerIcon(SpriteBatch spriteBatch, Rectangle iconArea) => DrawSimpleIcon(spriteBatch, QuestAssets.Connector, iconArea);
    }

    [ElementTooltip("ConnectorPoint")]
    public class ConnectorPoint : QuestLogElement, IConnectable
    {
        // +0.01 over the Connector element, draws on top of lines
        public override float DrawPriority => 0.26f;

        [ElementTooltip("ConnectorPointSize")]
        public float Size { get; set; } = 5f;

        [ElementTooltip("ConnectorPointFeeds")]
        public int RequiredFeeds { get; set; } = 1;

        public Vector2 CanvasPosition { get; set; }

        public Vector2 ConnectorAnchor => CanvasPosition - QuestLogDrawer.ActiveStyle.QuestAreaOffset;

        public List<Connector> Connections { get; set; } = [];

        public bool CompleteConnection(IConnectable source) => source != this && Connections.Any(x => x.Source == this && x.Destination.CompleteConnection(this));

        public bool ConnectionVisible(IConnectable destination) => (destination != this && Connections.Any(x => x.Destination == this && x.Source.ConnectionVisible(destination))) || QuestLogDrawer.ActiveStyle.UseDesigner;

        public bool ConnectionActive(IConnectable destination) => destination != this && Connections.Count(x => x.Destination == this && x.Source.ConnectionActive(destination)) >= RequiredFeeds;

        public override bool IsHovered(Vector2 mousePosition, Vector2 canvasViewOffset, float zoom, ref string mouseTooltip)
        {
            // mousePosition is already in logical canvas coordinates (zoom factored out)
            return QuestLogDrawer.ActiveStyle.UseDesigner && CenteredRectangle(CanvasPosition, new Vector2(Size)).Contains(mousePosition.ToPoint());
        }

        public override bool VisibleOnCanvas() => QuestLogDrawer.ActiveStyle.UseDesigner || Connections.Any(x => x.VisibleOnCanvas());

        [ThreadStatic]
        private static int pulseDepth;

        /// <summary>
        /// The incoming connection whose pulses run on through this point: the first drawn one in the same state as the point, or else the first drawn one.
        /// </summary>
        [JsonIgnore]
        public Connector PulseLead
        {
            get
            {
                bool complete = IsComplete;
                Connector lead = null;
                foreach (Connector connection in Connections)
                {
                    if (connection.Destination != this || !connection.VisibleOnCanvas())
                        continue;

                    if (connection.Source.ConnectionActive(this) == complete)
                        return connection;

                    lead ??= connection;
                }

                return lead;
            }
        }

        /// <summary>
        /// Distance from the start of this point's chain of connections to this point, along its <see cref="PulseLead"/> connections.
        /// </summary>
        [JsonIgnore]
        public float PulseDistance
        {
            get
            {
                // guards against a loop of connector points
                if (pulseDepth > 64)
                    return 0f;

                Connector lead = PulseLead;
                if (lead is null)
                    return 0f;

                pulseDepth++;
                try { return lead.PulseStart + lead.Length; }
                finally { pulseDepth--; }
            }
        }

        /// <summary>
        /// Whether enough incoming connections are active for this point to pass a signal on.
        /// </summary>
        [JsonIgnore]
        public bool IsComplete => Connections.Where(x => x.Destination == this).Count(x => x.Source.ConnectionActive(x.Destination)) >= RequiredFeeds;

        public override void DrawToCanvas(SpriteBatch spriteBatch, Vector2 canvasViewOffset, float zoom, bool selected, bool hovered)
        {
            bool designer = QuestLogDrawer.ActiveStyle.UseDesigner;
            bool active = IsComplete;

            Color color =
                selected ? Color.Red :
                hovered ? Color.Yellow :
                active || designer ? Color.White : Color.DimGray;

            // outside the editor: match the pulse where the lines meet, so it runs on through the point
            if (PulseLead is Connector lead)
                color = lead.PulseColor(PulseDistance, !designer && active);

            Texture2D texture = QuestAssets.ConnectorPoint;
            Vector2 drawPos = (CanvasPosition - canvasViewOffset) * zoom;
            float scale = Size / texture.Width * zoom;
            spriteBatch.Draw(texture, drawPos, null, color, 0f, texture.Size() * 0.5f, scale, SpriteEffects.None, 0f);
        }

        public override bool PlaceOnCanvas(QuestChapter chapter, Vector2 mousePosition, Vector2 canvasViewOffset)
        {
            CanvasPosition = mousePosition;
            return true;
        }

        public override void DrawPlacementPreview(SpriteBatch spriteBatch, Vector2 mousePosition, Vector2 canvasViewOffset, float zoom)
        {
            Texture2D texture = QuestAssets.ConnectorPoint;
            Vector2 drawPos = (mousePosition - canvasViewOffset) * zoom;
            spriteBatch.Draw(texture, drawPos, null, Color.White with { A = 230 }, 0f, texture.Size() * 0.5f, zoom, SpriteEffects.None, 0f);
        }

        public override void DrawDesignerIcon(SpriteBatch spriteBatch, Rectangle iconArea) => DrawSimpleIcon(spriteBatch, QuestAssets.ConnectorPoint, iconArea);

        public override void OnDelete() => this.DeleteConnections();
    }

    public interface IConnectable
    {
        [JsonIgnore]
        public Vector2 ConnectorAnchor { get; }

        public List<Connector> Connections { get; set; }

        public bool CompleteConnection(IConnectable source);

        public bool ConnectionVisible(IConnectable destination);

        public bool ConnectionActive(IConnectable destination);
    }

    public static class ConnectableExtensions
    {
        public static void DeleteConnections(this IConnectable connectable)
        {
            // Clone the collection to allow modified enumeration
            foreach (var connection in connectable.Connections.ToArray())
            {
                QuestLogDrawer.ActiveStyle.SelectedChapter.Elements.Remove(connection);
                connection.OnDelete();
            }
        }
    }
}
