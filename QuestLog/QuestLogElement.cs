using Newtonsoft.Json;
using QuestBooks.Assets;
using QuestBooks.Quests;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Terraria.GameContent;
using Terraria.Localization;

namespace QuestBooks.QuestLog
{
    [ExtendsFromMod("QuestBooks")]
    public abstract class QuestLogElement
    {
        [JsonIgnore]
        [HideInDesigner]
        public bool TemplateInstance { get; internal set; } = false;

        [JsonIgnore]
        public virtual bool HasInfoPage { get => false; }

        /// <summary>
        /// Whether clicking this element (outside the designer) leaves the currently open info page alone.<br/>
        /// By default, clicking an element without an info page closes the open one. Elements that only act on click, such as quest jumps, can return <see langword="true"/> to keep it open.
        /// </summary>
        [JsonIgnore]
        public virtual bool KeepsInfoPage { get => false; }

        #region Notifications

        // The last state the notification tracker saw. Unset until the element is first checked, so that
        // newly added or reloaded elements start without a notification.
        private const int UnsetNotificationState = int.MinValue;
        [JsonIgnore] private int seenNotificationState = UnsetNotificationState;

        /// <summary>
        /// This element's progress, as used for notifications. A notification is shown whenever this value rises, and stays until the element is clicked.<br/>
        /// Return -1 (the default) for elements that never show notifications. Otherwise, return a value that only rises as the player progresses,
        /// such as 0 while locked or hidden, 1 once unlocked, and 2 once completed. Values above 0 should only be returned while the element can be clicked.
        /// </summary>
        [JsonIgnore]
        [HideInDesigner]
        public virtual int NotificationState { get => -1; }

        /// <summary>
        /// Whether this element currently shows a notification. Set by <see cref="Systems.QuestNotifications"/>, and cleared when the element is clicked.<br/>
        /// Rolls up into <see cref="QuestChapter.HasNotification"/>.
        /// </summary>
        [JsonIgnore]
        [HideInDesigner]
        public bool HasNotification { get; set; } = false;

        /// <summary>
        /// Forgets any notification, and takes the element's current state as already seen.
        /// </summary>
        public void ResetNotification()
        {
            seenNotificationState = NotificationState;
            HasNotification = false;
        }

        /// <summary>
        /// Compares the element's state with the last one seen, and shows a notification if it rose.<br/>
        /// <paramref name="seen"/> takes the change as seen without a notification, such as when the element's info page is already open.
        /// </summary>
        public void RefreshNotification(bool seen = false)
        {
            int state = NotificationState;

            if (state <= 0)
                HasNotification = false;

            else if (state > seenNotificationState && seenNotificationState != UnsetNotificationState && !seen)
                HasNotification = true;

            seenNotificationState = state;
        }

        #endregion

        /// <summary>
        /// Determines the layer this element should draw to.<br/>
        /// <c>0f</c> is closer to the background, <c>1f</c> the foreground.
        /// </summary>
        [JsonIgnore]
        public virtual float DrawPriority { get => 0.5f; }

        /// <summary>
        /// Indicates whether this element has previously been place on the canvas. For editor use only.
        /// </summary>
        //
        // IMPORTANT:
        // The default here is true so that the json serializer doesn't need to keep track of this property.
        // We manually set it to false when constructing new elements for placement.
        [JsonIgnore]
        [HideInDesigner]
        public bool PreviouslyPlaced { get; set; } = true;

        #region Common Methods

        public virtual void Update() { }

        public virtual bool IsHovered(Vector2 mousePosition, Vector2 canvasViewOffset, float zoom, ref string mouseTooltip) { return false; }

        public virtual void OnSelect() { }

        public virtual bool VisibleOnCanvas() { return true; }

        public abstract void DrawToCanvas(SpriteBatch spriteBatch, Vector2 canvasViewOffset, float zoom, bool selected, bool hovered);

        public virtual void DrawInfoPage(SpriteBatch spriteBatch, Vector2 mousePosition, ref Action layerAction)
        {
            Rectangle area = new(10, 0, 420, 540);
            spriteBatch.DrawOutlinedStringInRectangle(area, FontAssets.DeathText.Value, Color.White, Color.Black, Language.GetTextValue("Mods.QuestBooks.Tooltips.Designer.NoInfoPage"), clipBounds: false);
        }

        /// <summary>
        /// Override this to change how the "open quest log" outline is drawn in the inventory.<br/>
        /// <paramref name="drawPriority"/> is the current draw override priority. If you have something of higher priority, modify both <paramref name="drawPriority"/> and <paramref name="outlineDraw"/>.
        /// </summary>
        public virtual void OverrideIconOutlineDraw(ref float drawPriority, ref QuestLogStyle.IconDrawDelegate outlineDraw) { }

        /// <summary>
        /// Override this to change how the "open quest log" icon is drawn in the inventory.<br/>
        /// <paramref name="drawPriority"/> is the current draw override priority. If you have something of higher priority, modify both <paramref name="drawPriority"/> and <paramref name="iconDraw"/>.
        /// </summary>
        public virtual void OverrideIconDraw(ref float drawPriority, ref QuestLogStyle.IconDrawDelegate iconDraw) { }

        #endregion

        #region Designer Methods

        public abstract bool PlaceOnCanvas(QuestChapter chapter, Vector2 mousePosition, Vector2 canvasViewOffset);

        public virtual void DrawPlacementPreview(SpriteBatch spriteBatch, Vector2 mousePosition, Vector2 canvasViewOffset, float zoom)
        {
            Texture2D texture = QuestAssets.MissingIcon;
            Vector2 drawPos = (mousePosition - canvasViewOffset) * zoom;
            spriteBatch.Draw(texture, drawPos, null, Color.White with { A = 180 }, 0f, texture.Size() * 0.5f, zoom, SpriteEffects.None, 0f);
        }

        public virtual void DrawDesignerIcon(SpriteBatch spriteBatch, Rectangle iconArea) => DrawSimpleIcon(spriteBatch, QuestAssets.MissingIcon, iconArea);

        protected static void DrawSimpleIcon(SpriteBatch spriteBatch, Texture2D texture, Rectangle iconArea)
        {
            float scale = MathHelper.Min((float)iconArea.Width / texture.Width, (float)iconArea.Height / texture.Height);
            spriteBatch.Draw(texture, iconArea.Center.ToVector2(), null, Color.White, 0f, texture.Size() * 0.5f, scale, SpriteEffects.None, 0f);
        }

        public virtual void OnDelete() { }

        public virtual void OnUndoMove() { }

        /// <summary>
        /// Called when a quest book in the active quest log is swapped for a new instance, such as when its type is changed in the designer.<br/>
        /// Elements that store references to quest books must redirect them here. Otherwise the old instance stays referenced and is saved alongside the new one.
        /// </summary>
        public virtual void OnBookReplaced(QuestBook oldBook, QuestBook newBook) { }

        /// <summary>
        /// Called when a chapter in the active quest log is swapped for a new instance, such as when its type is changed in the designer.<br/>
        /// Elements that store references to chapters must redirect them here. Otherwise the old instance stays referenced and is saved alongside the new one.
        /// </summary>
        public virtual void OnChapterReplaced(QuestChapter oldChapter, QuestChapter newChapter) { }

        /// <summary>
        /// Called when a quest book is removed from the active quest log, such as when it is deleted in the designer.<br/>
        /// Elements that reference the book must drop those references here. Otherwise the removed book is still saved with the quest log.<br/>
        /// Return an action that restores the previous references if the removal is undone, or <see langword="null"/> if nothing changed.
        /// </summary>
        public virtual Action OnBookRemoved(QuestBook book) => null;

        /// <summary>
        /// Called when a chapter is removed from a quest book, such as when it is deleted in the designer.<br/>
        /// Elements that reference the chapter must drop those references here. Otherwise the removed chapter is still saved with the quest log.<br/>
        /// Return an action that restores the previous references if the removal is undone, or <see langword="null"/> if nothing changed.
        /// </summary>
        public virtual Action OnChapterRemoved(QuestBook book, QuestChapter chapter) => null;

        #endregion

        #region Designer Attributes

        [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
        public sealed class HideInDesignerAttribute : Attribute;

        [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
        public sealed class UseConverterAttribute(Type propertyConverterType) : Attribute
        {
            public Type PropertyConverterType { get; init; } = propertyConverterType;
        }

        [AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false, Inherited = false)]
        private sealed class NonDefaultAttribute : Attribute;

        /// <summary>
        /// Intended only for QuestBooks internal use. Simplifies the tooltip attribute to only need the last part of the key.
        /// </summary>
        internal sealed class ElementTooltipAttribute(string localizationKey) : TooltipAttribute($"Mods.QuestBooks.Tooltips.Elements.{localizationKey}");

        #endregion

        #region Converter Implementation

        public static readonly FrozenDictionary<Type, Type> DefaultConverters =
            typeof(QuestLogElement)
            .GetNestedTypes()
            .Where(t => t.GetInterfaces().Length != 0)
            .Where(t => Attribute.GetCustomAttribute(t, typeof(NonDefaultAttribute)) is null)
            .Select(t =>
            {
                Type conversionType = t.GetInterfaces()[0].GetGenericArguments()[0];
                return new KeyValuePair<Type, Type>(conversionType, t);
            })
            .ToFrozenDictionary();

        public interface IMemberConverter<T>
        {
            public bool TryParse(string input, out T result);
            public string Convert(T input);
        }

        #endregion

        #region Default Converters

        public class StringConverter : IMemberConverter<string>
        {
            public string Convert(string input) => input;
            public bool TryParse(string input, out string result)
            {
                result = input;
                return true;
            }
        }

        public class IntConverter : IMemberConverter<int>
        {
            public string Convert(int input) => input.ToString();
            public bool TryParse(string input, out int result) => int.TryParse(input, out result);
        }

        public class FloatConverter : IMemberConverter<float>
        {
            public string Convert(float input) => input.ToString();
            public bool TryParse(string input, out float result) => float.TryParse(input, out result);
        }

        public class BoolConverter : IMemberConverter<bool>
        {
            public string Convert(bool input) => input.ToString();
            public bool TryParse(string input, out bool result) => bool.TryParse(input, out result);
        }

        [NonDefault]
        public class AngleConverter : IMemberConverter<float>
        {
            public string Convert(float input) => MathHelper.ToDegrees(input).ToString();
            public bool TryParse(string input, out float result)
            {
                if (!float.TryParse(input, out result))
                    return false;

                result = MathHelper.ToRadians(result);
                return true;
            }
        }

        [NonDefault]
        public class Vector2Converter : IMemberConverter<Vector2>
        {
            public string Convert(Vector2 input) => $"{input.X},{input.Y}";
            public bool TryParse(string input, out Vector2 result)
            {
                string[] xy = input.Split(',');
                if (xy.Length != 2)
                {
                    result = default;
                    return false;
                }

                if (!float.TryParse(xy[0], out float x) || !float.TryParse(xy[1], out float y))
                {
                    result = default;
                    return false;
                }

                result = new(x, y);
                return true;
            }
        }

        #endregion
    }

    public abstract class QuestElement : QuestLogElement
    {
        [JsonIgnore]
        public abstract Quest Quest { get; }
    }
}
