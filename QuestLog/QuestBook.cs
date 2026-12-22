using Newtonsoft.Json;
using QuestBooks.Assets;
using QuestBooks.QuestLog.DefaultQuestBooks;
using QuestBooks.Quests;
using System.Collections.Generic;
using System.Linq;

namespace QuestBooks.QuestLog
{
    [ExtendsFromMod("QuestBooks")]
    public abstract class QuestBook
    {
        /// <summary>
        /// The list of all quest lines contained within this book.
        /// </summary>
        public virtual List<QuestChapter> Chapters { get; set; } = [];

        /// <summary>
        /// The string that will be displayed in the quest log. You should use localization here where applicable.
        /// </summary>
        [JsonIgnore]
        public abstract string DisplayName { get; }

        /// <summary>
        /// A collection of all quests contained by all elements in all chapters in this quest book.<br/>
        /// These quests are all the actual implemented instances, and not duplicates or templates - you can access accurate info or methods from them.<br/>
        /// Pulls from <see cref="BasicChapter.Elements"/>.
        /// </summary>
        [JsonIgnore]
        public IEnumerable<Quest> QuestList => Chapters.SelectMany(x => x.QuestList).Distinct();

        /// <summary>
        /// The completion progres of this quest book.<br/>
        /// 0f is no quests completed, and 1f is all quests completed. Each quest counts once, even when it appears in several chapters.<br/>
        /// <c>float.NaN</c> is returned for quest books that contain no quests in any of their chapters.<br/>
        /// Pulls from <see cref="BasicChapter.QuestList"/>.
        /// </summary>
        [JsonIgnore]
        public virtual float Progress => Utilities.Utils.CompletionRatio(QuestList);

        /// <summary>
        /// Whether or not all quests in all chapters of this quest book are complete.<br/>
        /// Pulls from <see cref="BasicChapter.QuestList"/>.
        /// </summary>
        [JsonIgnore]
        public virtual bool Complete => Chapters.All(x => x.Complete);

        public virtual void Update()
        {
            foreach (QuestChapter chapter in Chapters)
                chapter.Update();
        }

        /// <summary>
        /// Whether this book shows a "notification" indicator: true while any of its chapters has one.<br/>
        /// Books that are hidden or locked in the log never show one.
        /// </summary>
        [JsonIgnore]
        public virtual bool HasNotification => VisibleInLog() && IsUnlocked() && Chapters.Any(c => c.HasNotification);

        /// <summary>
        /// Draws the "notification" indicator onto this book's entry in the library, just right of its progress banner.<br/>
        /// Override this to change how the notification displays.
        /// </summary>
        public virtual void DrawNotification(SpriteBatch spriteBatch, Rectangle designatedArea, float scale)
        {
            Texture2D texture = QuestAssets.NotificationMark;
            Vector2 position = designatedArea.Center() + (new Vector2(98f, -10f) * scale);
            spriteBatch.Draw(texture, position, null, Color.White, 0f, texture.Size() * 0.5f, scale, SpriteEffects.None, 0f);
        }

        /// <summary>
        /// Draws this book's progress banner onto its entry in the library, folded over the top edge near its right end. The notification indicator sits just right of it.<br/>
        /// While <see cref="Progress"/> is below 1, a blue banner shows it rounded down to the nearest percent; once complete, a red banner with a crown is drawn instead.<br/>
        /// Books with no quests, or that are locked, show no banner. Override this to change how progress displays.
        /// </summary>
        public virtual void DrawProgress(SpriteBatch spriteBatch, Rectangle designatedArea, float scale)
        {
            if (!IsUnlocked())
                return;

            spriteBatch.DrawProgressBanner(ProgressBannerPosition(designatedArea, scale), Progress, scale);
        }

        /// <summary>
        /// The top-left corner of this book's progress banner on its entry in the library. Used by <see cref="DrawProgress"/> and <see cref="ProgressBannerArea"/>.
        /// </summary>
        public virtual Vector2 ProgressBannerPosition(Rectangle designatedArea, float scale) => designatedArea.Center() + new Vector2(58f, -30f) * scale;

        /// <summary>
        /// The area of this book's progress banner, for hovering it, or <see langword="null"/> while no banner is shown.
        /// Override this alongside <see cref="DrawProgress"/> if you draw the banner somewhere else.
        /// </summary>
        public virtual Rectangle? ProgressBannerArea(Rectangle designatedArea, float scale) =>
            IsUnlocked() && !float.IsNaN(Progress) ? Utilities.Utils.ProgressBannerBounds(ProgressBannerPosition(designatedArea, scale), scale) : null;

        /// <summary>
        /// The hover text of this book's progress banner: how many quests across all its chapters are complete, out of how many.
        /// Each quest counts once, even when it appears in several chapters, and hidden quests don't count.
        /// </summary>
        [JsonIgnore]
        public virtual string ProgressTooltip => Utilities.Utils.ProgressBannerTooltip(QuestList);

        /// <summary>
        /// Performs the default drawing behavior of for this <see cref="TabBook"/>. Assigns colors and calls <see cref="DrawBasicBook(SpriteBatch, string, Color, Color, Color, Rectangle, float)"/>.
        /// </summary>
        public abstract void Draw(SpriteBatch spriteBatch, Rectangle designatedArea, float scale, bool selected, bool hovered);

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
        /// Override this to change how the "open quest log" icon is drawn in the inventory.<br/>
        /// <paramref name="drawPriority"/> is the current draw override priority. If you have something of higher priority, modify both <paramref name="drawPriority"/> and <paramref name="iconDraw"/>.
        /// </summary>
        public virtual void OverrideIconDraw(ref float drawPriority, ref QuestLogStyle.IconDrawDelegate iconDraw)
        {
            foreach (var questLine in Chapters)
                questLine.OverrideIconDraw(ref drawPriority, ref iconDraw);
        }

        /// <summary>
        /// Override this to change how the "open quest log" outline is drawn in the inventory.<br/>
        /// <paramref name="drawPriority"/> is the current draw override priority. If you have something of higher priority, modify both <paramref name="drawPriority"/> and <paramref name="outlineDraw"/>.
        /// </summary>
        public virtual void OverrideIconOutlineDraw(ref float drawPriority, ref QuestLogStyle.IconDrawDelegate outlineDraw)
        {
            foreach (var questLine in Chapters)
                questLine.OverrideIconOutlineDraw(ref drawPriority, ref outlineDraw);
        }

        /// <summary>
        /// Clones the members of this quest book into a new quest book.
        /// </summary>
        public virtual void CloneTo(QuestBook newInstance)
        {
            newInstance.Chapters.AddRange(Chapters);
        }

        /// <summary>
        /// Clones the members of an old quest book into this new quest book.
        /// </summary>
        public virtual void CloneFrom(QuestBook oldInstance)
        {

        }
    }
}
