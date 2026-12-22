using Newtonsoft.Json;
using QuestBooks.Assets;
using QuestBooks.QuestLog.DefaultChapters;
using QuestBooks.Quests;
using System.Collections.Generic;
using System.Linq;

namespace QuestBooks.QuestLog
{
    [ExtendsFromMod("QuestBooks")]
    public abstract class QuestChapter
    {
        /// <summary>
        /// The collection of <see cref="QuestLogElement"/>s to be displayed in the quest log.
        /// </summary>
        public virtual List<QuestLogElement> Elements { get; set; } = [];

        /// <summary>
        /// The string that will be displayed in the quest log. You should use localization here where applicable.
        /// </summary>
        [JsonIgnore]
        public abstract string DisplayName { get; }

        /// <summary>
        /// A collection of all quests contained by elements in this quest line.<br/>
        /// These quests are all the actual implemented instances, and not duplicates or templates - you can access accurate info or methods from them.<br/>
        /// Pulls from <see cref="Elements"/>.
        /// </summary>
        [JsonIgnore]
        public IEnumerable<Quest> QuestList => Elements.Where(e => e is QuestElement).Cast<QuestElement>().Select(e => e.Quest);

        /// <summary>
        /// The completion progress of this quest line.<br/>
        /// 0f is no quests completed, and 1f is all quests completed. Each quest counts once however many displays it has.<br/>
        /// <c>float.NaN</c> is returned for quest lines with no quests in their elements.<br/>
        /// Pulls from <see cref="QuestList"/>.
        /// </summary>
        [JsonIgnore]
        public virtual float Progress => Utilities.Utils.CompletionRatio(QuestList);

        /// <summary>
        /// Whether or not all quests in this questline are complete.<br/>
        /// Pulls from <see cref="QuestList"/>.
        /// </summary>
        [JsonIgnore]
        public virtual bool Complete => QuestList.All(q => q.Completed);

        /// <summary>
        /// Determines whether this quest line should appear in the quest log.<br/>
        /// Useful for hiding certain chapters until progression goals are met.
        /// </summary>
        public virtual bool VisibleInLog() => true;

        /// <summary>
        /// Determines whether this quest line should be able to be selected in the quest log.<br/>
        /// Useful for when you want to display a chapter, but hide its contents until progression goals are met.
        /// </summary>
        public virtual bool IsUnlocked() => true;

        /// <summary>
        /// Determines whether this quest line should be "draggable" in the log. This value can be modified from the designer.
        /// </summary>
        public virtual bool EnableShifting { get; set; } = false;

        /// <summary>
        /// Determines the center of the view area to jump to when selecting a draggable chapter.
        /// </summary>
        public virtual Vector2 ViewAnchor { get; set; } = Vector2.Zero;

        /// <summary>
        /// Determines the maximum (bottom right) view window for a draggable chapter.
        /// </summary>
        public virtual Vector2 MaxViewPoint { get; set; } = Vector2.Zero;

        /// <summary>
        /// Determines the minimum (top left) view window for a draggable chapter.
        /// </summary>
        public virtual Vector2 MinViewPoint { get; set; } = Vector2.Zero;

        /// <summary>
        /// Determines the default zoom level for a draggable chapter.
        /// </summary>
        public virtual float DefaultZoom { get; set; } = 1f;

        public virtual void Update()
        {
            foreach (QuestLogElement questElement in Elements)
                questElement.Update();
        }

        /// <summary>
        /// Whether this chapter shows a "notification" indicator: true while any of its elements has one.<br/>
        /// Chapters that are hidden or locked in the log never show one, so their notifications wait until the chapter can be opened.
        /// </summary>
        [JsonIgnore]
        public virtual bool HasNotification => VisibleInLog() && IsUnlocked() && Elements.Any(e => e.HasNotification);

        /// <summary>
        /// Draws the "notification" indicator onto this chapter's entry in the library, just right of its progress banner.<br/>
        /// Override this to change how the notification displays.
        /// </summary>
        public virtual void DrawNotification(SpriteBatch spriteBatch, Rectangle designatedArea, float scale)
        {
            Texture2D texture = QuestAssets.NotificationMark;
            Vector2 position = designatedArea.Center() + (new Vector2(98f, -8f) * scale);
            spriteBatch.Draw(texture, position, null, Color.White, 0f, texture.Size() * 0.5f, scale, SpriteEffects.None, 0f);
        }

        /// <summary>
        /// Draws this chapter's progress banner onto its entry in the library, folded over the top edge near its right end. The notification indicator sits just right of it.<br/>
        /// While <see cref="Progress"/> is below 1, a blue banner shows it rounded down to the nearest percent; once complete, a red banner with a crown is drawn instead.<br/>
        /// Chapters with no quests, or that are locked, show no banner. Override this to change how progress displays.
        /// </summary>
        public virtual void DrawProgress(SpriteBatch spriteBatch, Rectangle designatedArea, float scale)
        {
            if (!IsUnlocked())
                return;

            spriteBatch.DrawProgressBanner(ProgressBannerPosition(designatedArea, scale), Progress, scale);
        }

        /// <summary>
        /// The top-left corner of this chapter's progress banner on its entry in the library. Used by <see cref="DrawProgress"/> and <see cref="ProgressBannerArea"/>.
        /// </summary>
        public virtual Vector2 ProgressBannerPosition(Rectangle designatedArea, float scale) => designatedArea.Center() + new Vector2(54f, -26f) * scale;

        /// <summary>
        /// The area of this chapter's progress banner, for hovering it, or <see langword="null"/> while no banner is shown.
        /// Override this alongside <see cref="DrawProgress"/> if you draw the banner somewhere else.
        /// </summary>
        public virtual Rectangle? ProgressBannerArea(Rectangle designatedArea, float scale) =>
            IsUnlocked() && !float.IsNaN(Progress) ? Utilities.Utils.ProgressBannerBounds(ProgressBannerPosition(designatedArea, scale), scale) : null;

        /// <summary>
        /// The hover text of this chapter's progress banner: how many of its quests are complete, out of how many.
        /// Each quest counts once however many displays it has, and hidden quests don't count.
        /// </summary>
        [JsonIgnore]
        public virtual string ProgressTooltip => Utilities.Utils.ProgressBannerTooltip(QuestList);

        /// <summary>
        /// Performs the default drawing behavior of for this <see cref="ScrollChapter"/>. Assigns colors and calls <see cref="DrawBasicChapter(SpriteBatch, string, Color, Color, Color, Rectangle, float)(SpriteBatch, string, Color, Color, Color, Rectangle, float)"/>.
        /// </summary>
        public abstract void Draw(SpriteBatch spriteBatch, Rectangle designatedArea, float scale, bool selected, bool hovered);

        /// <summary>
        /// Override this to change how the "open quest log" icon is drawn in the inventory.<br/>
        /// <paramref name="drawPriority"/> is the current draw override priority. If you have something of higher priority, modify both <paramref name="drawPriority"/> and <paramref name="iconDraw"/>.
        /// </summary>
        public virtual void OverrideIconDraw(ref float drawPriority, ref QuestLogStyle.IconDrawDelegate iconDraw)
        {
            foreach (var element in Elements)
                element.OverrideIconDraw(ref drawPriority, ref iconDraw);
        }

        /// <summary>
        /// Override this to change how the "open quest log" outline is drawn in the inventory.<br/>
        /// <paramref name="drawPriority"/> is the current draw override priority. If you have something of higher priority, modify both <paramref name="drawPriority"/> and <paramref name="outlineDraw"/>.
        /// </summary>
        public virtual void OverrideIconOutlineDraw(ref float drawPriority, ref QuestLogStyle.IconDrawDelegate outlineDraw)
        {
            foreach (var element in Elements)
                element.OverrideIconOutlineDraw(ref drawPriority, ref outlineDraw);
        }

        /// <summary>
        /// Clones the members of this quest book into a new quest line.
        /// </summary>
        public virtual void CloneTo(QuestChapter newInstance)
        {
            newInstance.Elements.AddRange(Elements);
        }

        /// <summary>
        /// Clones the members of an old quest line into this new quest line.
        /// </summary>
        public virtual void CloneFrom(QuestChapter oldInstance)
        {

        }
    }
}
