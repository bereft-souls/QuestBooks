using Terraria.Localization;

namespace QuestBooks.QuestLog.DefaultChapters
{
    /// <summary>
    /// A chapter that is not implemented yet: shown in the log as "Coming soon" and never unlocked.
    /// </summary>
    public class LockedChapter : ScrollChapter
    {
        public override string DisplayName => Language.GetOrRegister("Mods.QuestBooks.Tooltips.Library.ComingSoon").Value;

        public override bool IsUnlocked() => false;
    }
}
