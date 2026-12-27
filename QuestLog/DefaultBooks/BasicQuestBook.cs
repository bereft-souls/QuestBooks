using QuestBooks.Systems;
using System.Collections.Generic;
using Terraria.Localization;

namespace QuestBooks.QuestLog.DefaultQuestBooks
{
    /// <summary>
    /// A simple quest book that provides a localization key for a display name.<br/>
    /// This class is abstract and should be inherited.
    /// </summary>
    public abstract class BasicQuestBook : QuestBook
    {
        public override string DisplayName { get => DynamicKeys.Apply(Language.GetOrRegister(DynamicKeys.Find(NameKey, Language.Exists)).Value); }

        public string NameKey;

        public override void CloneTo(QuestBook newInstance)
        {
            if (newInstance is BasicQuestBook book)
                book.NameKey = NameKey;

            base.CloneTo(newInstance);
        }

        internal sealed class BookTooltip(string localizationKey) : TooltipAttribute($"Mods.QuestBooks.Tooltips.Library.{localizationKey}");
    }
}
