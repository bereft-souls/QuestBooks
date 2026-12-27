using Newtonsoft.Json;
using QuestBooks.Assets;
using QuestBooks.Systems;
using ReLogic.Content;
using System.Collections.Generic;
using System.Linq;
using Terraria.Localization;

namespace QuestBooks.QuestLog.DefaultElements
{
    [ElementTooltip("QuestJump")]
    internal class QuestJumpElement : QuestLogElement, IConnectable
    {
        [JsonIgnore]
        public int IncomingFeeds => Connections.Count(x => x.Destination == this && x.Source.ConnectionActive(this));

        [ElementTooltip("DisplayPrerequisites")]
        public virtual int DisplayFeeds { get; set; } = 0;

        [ElementTooltip("UnlockPrerequisites")]
        public virtual int UnlockFeeds { get; set; } = 0;

        /// <summary>
        /// The number of active incoming feeds this jump needs to send an active signal through its outgoing connections, as with connector points.<br/>
        /// Separate from <see cref="UnlockFeeds"/>: the jump's unlock shows the state of the jump pair, while its output carries on the logic from the other side.
        /// </summary>
        [ElementTooltip("QuestJumpFeeds")]
        public virtual int RequiredFeeds { get; set; } = 1;

        private const string DefaultTexture = "QuestBooks/Assets/Textures/Quests/Diamond";
        private const string DefaultOutline = "QuestBooks/Assets/Textures/Quests/DiamondOutline";
        private static readonly Asset<Texture2D> DefaultAsset = Main.dedServ ? null : ModContent.Request<Texture2D>(DefaultTexture);

        [JsonProperty] private string _outlineTexturePath = DefaultOutline;
        [JsonProperty] private string _lockedTexturePath = "";
        [JsonProperty] private string _unlockedTexturePath = DefaultTexture;

        [JsonIgnore] protected Asset<Texture2D> _outlineTexture = null;
        [JsonIgnore] protected Asset<Texture2D> _lockedTexture = null;
        [JsonIgnore] protected Asset<Texture2D> _unlockedTexture = null;

        // Replace: the defaults below point into the live quest log. Without it, loading a log while another is open makes Newtonsoft
        // fill the live first book/chapter in place of a new one, which overwrites it and fails once a second jump reuses the same instance.
        [JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
        [UseConverter(typeof(QuestBookChecker))]
        [ElementTooltip("JumpBook")]
        public virtual QuestBook JumpBook { get; set; } = QuestManager.QuestBooks?.FirstOrDefault(defaultValue: null) ?? null;

        [JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
        [UseConverter(typeof(QuestChapterChecker))]
        [ElementTooltip("JumpChapter")]
        public virtual QuestChapter JumpChapter { get; set; } = QuestManager.QuestBooks?.FirstOrDefault(defaultValue: null)?.Chapters.FirstOrDefault(defaultValue: null) ?? null;

        /// <summary>
        /// The canvas position in the target chapter that this jump leads to, usually the quest connected to the matching jump element there.<br/>
        /// After jumping, the view is centered on this position, zoomed in one scroll step from the chapter's default zoom.
        /// </summary>
        [JsonProperty]
        [UseConverter(typeof(Vector2Converter))]
        [ElementTooltip("JumpPosition")]
        public virtual Vector2 JumpPosition { get; set; } = Vector2.Zero;

        [JsonIgnore]
        [UseConverter(typeof(DisplayElement.TextureChecker))]
        [ElementTooltip("QuestJumpTexture")]
        public virtual string Texture
        {
            get => _unlockedTexturePath;
            set { _unlockedTexturePath = value; _unlockedTexture = null; }
        }

        [JsonIgnore]
        [UseConverter(typeof(DisplayElement.TextureChecker))]
        [ElementTooltip("OutlineTexture")]
        public virtual string OutlineTexture
        {
            get => _outlineTexturePath;
            set { _outlineTexturePath = value; _outlineTexture = null; }
        }

        [JsonIgnore]
        [UseConverter(typeof(QuestDisplay.TextureCheckerEmptyAllowed))]
        [ElementTooltip("LockedTexture")]
        public virtual string LockedTexture
        {
            get => _lockedTexturePath;
            set { _lockedTexturePath = value; _lockedTexture = null; }
        }

        [ElementTooltip("TooltipLocalization")]
        public string TooltipLocalization { get; set; } = "Mods.QuestBooks.Tooltips.Elements.QuestJumpHover";

        [ElementTooltip("LockedTooltipLocalization")]
        public string LockedTooltipLocalization { get; set; } = "Mods.QuestBooks.Tooltips.Library.LockedTooltip";

        [JsonIgnore]
        [HideInDesigner]
        public string Tooltip { get => string.IsNullOrWhiteSpace(TooltipLocalization) ? null : DynamicKeys.Apply(Language.GetOrRegister(DynamicKeys.Find(TooltipLocalization, Language.Exists)).Value); }

        [JsonIgnore]
        [HideInDesigner]
        public string LockedTooltip { get => string.IsNullOrWhiteSpace(LockedTooltipLocalization) ? null : DynamicKeys.Apply(Language.GetOrRegister(DynamicKeys.Find(LockedTooltipLocalization, Language.Exists)).Value); }

        public Vector2 CanvasPosition { get; set; }

        public Vector2 ConnectorAnchor => CanvasPosition - QuestLogDrawer.ActiveStyle.QuestAreaOffset;

        public List<Connector> Connections { get; set; } = [];

        // Jumping only moves the quest area; the open info page stays where it is
        public override bool KeepsInfoPage => true;

        public override bool VisibleOnCanvas() => IncomingFeeds >= DisplayFeeds || QuestLogDrawer.ActiveStyle.UseDesigner;
        public bool Unlocked() => IncomingFeeds >= UnlockFeeds;

        // Locked or hidden (0), unlocked and visible (1)
        public override int NotificationState
        {
            get
            {
                int feeds = IncomingFeeds;
                return feeds >= DisplayFeeds && feeds >= UnlockFeeds ? 1 : 0;
            }
        }

        public bool CompleteConnection(IConnectable source) => VisibleOnCanvas();
        public bool ConnectionVisible(IConnectable destination) => VisibleOnCanvas();
        public bool ConnectionActive(IConnectable destination) => IncomingFeeds >= RequiredFeeds;

        public override bool IsHovered(Vector2 mousePosition, Vector2 canvasViewOffset, float zoom, ref string mouseTooltip)
        {
            // mousePosition is already in logical canvas coordinates (zoom factored out)
            _unlockedTexture = QuestAssets.RequestQuestTexture(_unlockedTexturePath);
            bool hovered = CenteredRectangle(CanvasPosition, _unlockedTexture.Size()).Contains(mousePosition.ToPoint());
            bool unlocked = Unlocked() || QuestLogDrawer.ActiveStyle.UseDesigner;

            string tooltip = unlocked ? Tooltip : LockedTooltip;
            if (hovered && tooltip is not null)
                mouseTooltip = tooltip;

            return hovered && unlocked;
        }

        public override void OnSelect()
        {
            if (JumpBook is null || JumpChapter is null)
                return;

            QuestLogDrawer.ActiveStyle.JumpTo(JumpChapter, JumpPosition);
        }

        public override void DrawToCanvas(SpriteBatch spriteBatch, Vector2 canvasViewOffset, float zoom, bool selected, bool hovered)
        {
            if (QuestLogDrawer.ActiveStyle.UseDesigner)
            {
                int cycle = (int)(Main.timeForVisualEffects % 120 / 60);
                switch (cycle)
                {
                    case 0:
                        DrawLocked(spriteBatch, canvasViewOffset, zoom);
                        return;

                    default:
                        DrawUnlocked(spriteBatch, canvasViewOffset, zoom, hovered, selected);
                        return;
                }
            }

            if (!Unlocked())
                DrawLocked(spriteBatch, canvasViewOffset, zoom);

            else
                DrawUnlocked(spriteBatch, canvasViewOffset, zoom, hovered, selected);

            if (HasNotification)
                DrawNotification(spriteBatch, (CanvasPosition - canvasViewOffset + new Vector2(20f)) * zoom, zoom);
        }

        /// <summary>
        /// Draws the "notification" indicator, centered on <paramref name="bottomRight"/> (the bottom right of the jump, in screen space).
        /// </summary>
        protected virtual void DrawNotification(SpriteBatch spriteBatch, Vector2 bottomRight, float zoom)
        {
            Texture2D texture = QuestAssets.NotificationMark;
            spriteBatch.Draw(texture, bottomRight, null, Color.White, 0f, texture.Size() * 0.5f, zoom, SpriteEffects.None, 0f);
        }

        protected virtual void DrawOutline(SpriteBatch spriteBatch, Vector2 canvasOffset, float zoom, Color color)
        {
            _outlineTexture = QuestAssets.RequestQuestTexture(_outlineTexturePath);
            DrawTexture(spriteBatch, _outlineTexture.Value, canvasOffset, zoom, color);
        }

        protected virtual void DrawLocked(SpriteBatch spriteBatch, Vector2 canvasOffset, float zoom)
        {
            if (!string.IsNullOrWhiteSpace(_lockedTexturePath))
            {
                _lockedTexture = QuestAssets.RequestQuestTexture(_lockedTexturePath);
                DrawTexture(spriteBatch, _lockedTexture.Value, canvasOffset, zoom, Color.White);
                return;
            }

            _unlockedTexture = QuestAssets.RequestQuestTexture(_unlockedTexturePath);
            DrawOutline(spriteBatch, canvasOffset, zoom, Color.Black);
            DrawTexture(spriteBatch, _unlockedTexture.Value, canvasOffset, zoom, Color.Black);
        }

        protected virtual void DrawUnlocked(SpriteBatch spriteBatch, Vector2 canvasOffset, float zoom, bool hovered, bool selected)
        {
            if (hovered)
                DrawOutline(spriteBatch, canvasOffset, zoom, Color.White);

            else
                DrawOutline(spriteBatch, canvasOffset, zoom, new(108, 118, 199, 255));

            _unlockedTexture = QuestAssets.RequestQuestTexture(_unlockedTexturePath);
            DrawTexture(spriteBatch, _unlockedTexture.Value, canvasOffset, zoom, Color.White);
        }

        protected void DrawTexture(SpriteBatch spriteBatch, Texture2D texture, Vector2 canvasOffset, float zoom, Color color)
        {
            Vector2 drawPos = (CanvasPosition - canvasOffset) * zoom;
            spriteBatch.Draw(texture, drawPos, null, color, 0f, texture.Size() * 0.5f, zoom, SpriteEffects.None, 0f);
        }

        public override void DrawDesignerIcon(SpriteBatch spriteBatch, Rectangle iconArea) => DrawSimpleIcon(spriteBatch, QuestAssets.QuestJump, iconArea);

        public override void DrawPlacementPreview(SpriteBatch spriteBatch, Vector2 mousePosition, Vector2 canvasViewOffset, float zoom)
        {
            Texture2D texture = _unlockedTexture?.Value ?? DefaultAsset.Value;
            Vector2 drawPos = (mousePosition - canvasViewOffset) * zoom;
            spriteBatch.Draw(texture, drawPos, null, Color.White with { A = 220 }, 0f, texture.Size() * 0.5f, zoom, SpriteEffects.None, 0f);
        }

        public override bool PlaceOnCanvas(QuestChapter chapter, Vector2 mousePosition, Vector2 canvasViewOffset)
        {
            CanvasPosition = mousePosition;
            return true;
        }

        public override void OnDelete() => this.DeleteConnections();

        public override void OnBookReplaced(QuestBook oldBook, QuestBook newBook)
        {
            if (JumpBook == oldBook)
                JumpBook = newBook;
        }

        public override void OnChapterReplaced(QuestChapter oldChapter, QuestChapter newChapter)
        {
            if (JumpChapter == oldChapter)
                JumpChapter = newChapter;
        }

        public override Action OnBookRemoved(QuestBook book) => JumpBook == book ? ResetTarget() : null;

        public override Action OnChapterRemoved(QuestBook book, QuestChapter chapter) => JumpChapter == chapter ? ResetTarget() : null;

        /// <summary>
        /// Points this jump back at its default target (the first chapter of the first book, at position 0, 0).<br/>
        /// Returns an action that restores the previous target.
        /// </summary>
        private Action ResetTarget()
        {
            var (book, chapter, position) = (JumpBook, JumpChapter, JumpPosition);

            JumpBook = QuestManager.QuestBooks?.FirstOrDefault(defaultValue: null);
            JumpChapter = JumpBook?.Chapters.FirstOrDefault(defaultValue: null);
            JumpPosition = Vector2.Zero;

            return () =>
            {
                JumpBook = book;
                JumpChapter = chapter;
                JumpPosition = position;
            };
        }

        public class QuestBookChecker : IMemberConverter<QuestBook>
        {
            public QuestLogElement CallingElement { set => JumpElement = value as QuestJumpElement; }
            public QuestJumpElement JumpElement;

            public string Convert(QuestBook input) => input is null ? "0" : QuestManager.QuestBooks.IndexOf(input).ToString();
            public bool TryParse(string input, out QuestBook result)
            {
                if (!int.TryParse(input, out int index))
                {
                    result = null;
                    return false;
                }

                if (index < 0 || index >= (QuestManager.QuestBooks?.Count ?? 0))
                {
                    if (index == 0)
                    {
                        result = null;
                        return true;
                    }

                    result = null;
                    return false;
                }

                result = QuestManager.QuestBooks[index];

                int chapterIndex = (JumpElement.JumpBook is null || JumpElement.JumpChapter is null) ? 0 : JumpElement.JumpBook.Chapters.IndexOf(JumpElement.JumpChapter);
                if (chapterIndex >= result.Chapters.Count)
                    chapterIndex = 0;

                JumpElement.JumpChapter = result.Chapters[chapterIndex];
                return true;
            }
        }

        public class QuestChapterChecker : IMemberConverter<QuestChapter>
        {
            public QuestLogElement CallingElement { set => JumpElement = value as QuestJumpElement; }
            public QuestJumpElement JumpElement;

            public string Convert(QuestChapter input) => input is null ? "0" : JumpElement.JumpBook.Chapters.IndexOf(input).ToString();
            public bool TryParse(string input, out QuestChapter result)
            {
                if (!int.TryParse(input, out int index))
                {
                    result = null;
                    return false;
                }

                var chapters = JumpElement.JumpBook?.Chapters ?? [];

                if (index < 0 || index >= chapters.Count)
                {
                    if (index == 0)
                    {
                        result = null;
                        return true;
                    }

                    result = null;
                    return false;
                }

                result = chapters[index];
                return true;
            }
        }
    }
}
