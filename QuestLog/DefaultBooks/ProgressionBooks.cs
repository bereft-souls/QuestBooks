using QuestBooks.Quests.VanillaQuests.Book0.Chapter0;
using QuestBooks.Quests.VanillaQuests.OtherBook.Bosses;
using QuestBooks.Systems;

namespace QuestBooks.QuestLog.DefaultQuestBooks
{
    /// <summary>
    /// A golden tab, unlocked once the basics are complete (<see cref="BasicsCompleteInfo"/>).
    /// </summary>
    public class NewJourneyBook : TabBook
    {
        public override Color TabColor => new(255, 207, 64);
        public override bool IsUnlocked() => InfoAvailable;

        public static bool InfoAvailable => QuestManager.GetQuest<CraftHammer>().Completed &&
            QuestManager.GetQuest<EnterForest>().Completed &&
            QuestManager.GetQuest<TalkToGuide>().Completed &&
            QuestManager.GetQuest<ChopTree>().Completed &&
            QuestManager.GetQuest<CraftWorkbench>().Completed &&
            QuestManager.GetQuest<EstablishHouse>().Completed;
    }

    /// <summary>
    /// A lime green tab with a darker green overlay, unlocked once the Wall of Flesh is defeated.
    /// </summary>
    public class HardshipBook : TabBook
    {
        public override Color TabColor => new(185, 255, 70);
        public override Color AccentColor => new(60, 165, 45);
        public override bool IsUnlocked() => Main.hardMode;
    }

    /// <summary>
    /// A light blue tab with a deeper blue overlay, unlocked once the basics are complete (<see cref="BasicsCompleteInfo"/>).
    /// </summary>
    public class UpgradesBook : TabBook
    {
        public override Color TabColor => new(95, 200, 255);
        public override Color AccentColor => new(50, 85, 195);
        public override bool IsUnlocked() => NewJourneyBook.InfoAvailable;
    }

    /// <summary>
    /// A magenta tab with a violet overlay, unlocked once the basics are complete (<see cref="BasicsCompleteInfo"/>).
    /// </summary>
    public class WorldBuildingBook : TabBook
    {
        public override Color TabColor => new(255, 95, 230);
        public override Color AccentColor => new(145, 70, 230);
        public override bool IsUnlocked() => NewJourneyBook.InfoAvailable;
    }
}
