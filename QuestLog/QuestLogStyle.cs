using QuestBooks.Assets;
using QuestBooks.Systems;
using System.Collections.Generic;
using System.Linq;
using Terraria.ModLoader.IO;
using Terraria.UI;

namespace QuestBooks.QuestLog
{
    [ExtendsFromMod("QuestBooks")]
    public abstract class QuestLogStyle
    {
        public abstract string Key { get; }
        public abstract string DisplayName { get; }
        public virtual bool UseDesigner { get; set; } = false;

        public virtual QuestBook SelectedBook { get; set; } = null;
        public virtual QuestChapter SelectedChapter { get; set; } = null;

        public virtual QuestLogElement SelectedElement { get; set; } = null;
        public virtual QuestLogElement HoveredElement { get; set; } = null;
        public virtual Vector2 QuestAreaOffset { get; set; } = Vector2.Zero;
        public virtual float Zoom { get; set; } = 1f;

        public virtual void OnSelect() { }
        public virtual void OnDeselect() { }

        public virtual void OnEnterWorld() { }
        public virtual void OnToggle(bool active) { }

        public virtual void UpdateLog() { }
        public abstract void DrawLog(SpriteBatch spriteBatch);
        public virtual void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) { }

        public delegate void IconDrawDelegate(SpriteBatch spriteBatch, Texture2D texture, Vector2 center, float scale, bool hovered);

        public virtual void DrawQuestLogIcon(SpriteBatch spriteBatch, Rectangle iconArea, bool hovered)
        {
            spriteBatch.GetDrawParameters(out var blend, out var sampler, out var depth, out var raster, out var effect, out var matrix);
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, blend, SamplerState.PointClamp, depth, raster, effect, matrix);

            Vector2 center = iconArea.Center();
            float hoverScale = hovered ? 1.1f : 1f;
            float scale = (float)iconArea.Width / QuestAssets.QuestBookIcon.Asset.Width * hoverScale;

            IconDrawDelegate outlineDrawAction = DefaultDrawOutline;
            IconDrawDelegate iconDrawAction = DefaultDrawIcon;

            float outlineDrawPriority = 0f;
            float iconDrawPriority = 0f;

            foreach (QuestBook questBook in QuestManager.QuestBooks)
            {
                questBook.OverrideIconOutlineDraw(ref outlineDrawPriority, ref outlineDrawAction);
                questBook.OverrideIconDraw(ref iconDrawPriority, ref iconDrawAction);
            }

            outlineDrawAction(spriteBatch, QuestAssets.QuestBookOutline, center, scale, hovered);
            iconDrawAction(spriteBatch, QuestAssets.QuestBookIcon, center, scale, hovered);

            if (QuestManager.QuestBooks?.Any(b => b.HasNotification) ?? false)
                DrawQuestLogIconNotification(spriteBatch, center + QuestAssets.QuestBookIcon.Asset.Size() * 0.45f * scale, scale);

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, blend, sampler, depth, raster, effect, matrix);
        }

        /// <summary>
        /// Draws the "notification" indicator on the "open quest log" button, centered on <paramref name="bottomRight"/>. Shown while any quest book has a notification.
        /// </summary>
        public virtual void DrawQuestLogIconNotification(SpriteBatch spriteBatch, Vector2 bottomRight, float scale)
        {
            Texture2D texture = QuestAssets.NotificationMark;
            spriteBatch.Draw(texture, bottomRight, null, Color.White, 0f, texture.Size() * 0.5f, scale, SpriteEffects.None, 0f);
        }

        private static void DefaultDrawOutline(SpriteBatch spriteBatch, Texture2D texture, Vector2 center, float scale, bool hovered)
        {
            Color outlineColor = hovered ? Color.Lerp(Color.Yellow, Color.White, 0.2f) : Color.LightYellow;
            spriteBatch.Draw(texture, center, null, outlineColor, 0f, texture.Size() * 0.5f, scale, SpriteEffects.None, 0f);
        }

        private static void DefaultDrawIcon(SpriteBatch spriteBatch, Texture2D texture, Vector2 center, float scale, bool hovered)
        {
            spriteBatch.Draw(texture, center, null, Color.White, 0f, texture.Size() * 0.5f, scale, SpriteEffects.None, 0f);
        }

        public virtual void SelectQuestLog(string questLogKey) { }
        public abstract void SelectBook(QuestBook book);
        public abstract void SelectChapter(QuestChapter chapter);


        /// <summary>
        /// The size of the quest area in canvas units at a zoom of 1. At any other zoom, the view covers <c>QuestAreaViewSize / Zoom</c> of the canvas.<br/>
        /// Used to center the view on a jump's target. Leave at zero if unknown, which lines the target up with the view's top-left corner instead.
        /// </summary>
        public virtual Vector2 QuestAreaViewSize => Vector2.Zero;

        /// <summary>
        /// Limits a zoom level to what the currently selected chapter allows.
        /// </summary>
        public virtual float ClampZoom(float zoom) => zoom;

        /// <summary>
        /// Opens the given chapter in the quest area, zooms in +0.3 from the chapter's default zoom, and centers the view on <paramref name="centerPosition"/> (a canvas position in the new chapter).<br/>
        /// The selected book (the library view) is left as it is, even when the chapter belongs to a different book.
        /// </summary>
        public virtual void JumpTo(QuestChapter chapter, Vector2 centerPosition)
        {
            SelectChapter(chapter);

            if (!(chapter?.EnableShifting ?? false))
                return;

            // Settle the zoom first: how much canvas the view covers depends on it
            Zoom = ClampZoom(chapter.DefaultZoom + 0.3f);

            // QuestAreaOffset is the canvas position at the view's top-left corner, not its center,
            // and the view spans QuestAreaViewSize / Zoom canvas units, so the corner sits half of that before the target
            QuestAreaOffset = centerPosition - QuestAreaViewSize / Zoom * 0.5f;
        }

        public virtual void SavePlayerData(TagCompound tag) { }
        public virtual void SaveWorldData(TagCompound tag) { }
        public virtual void LoadPlayerData(TagCompound tag) { }
        public virtual void LoadWorldData(TagCompound tag) { }
    }
}
