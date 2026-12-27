using QuestBooks.QuestLog.DefaultElements;
using QuestBooks.Quests.VanillaQuests.Book0.Chapter0;
using QuestBooks.Quests.VanillaQuests.Book1.Chapter1;
using QuestBooks.Quests.VanillaQuests.Book2.Chapter0;
using QuestBooks.Quests.VanillaQuests.Book2.Chapter1;
using QuestBooks.Quests.VanillaQuests.Book2.Chapter2;
using QuestBooks.Quests.VanillaQuests.Book4.Chapter1;
using QuestBooks.Systems;
using System.Linq;

namespace QuestBooks.QuestLog.DefaultChapters
{
    public class PostIntroChapter : ScrollChapter
    {
        public override bool IsUnlocked() => QuestManager.GetQuest<BasicsCompleteInfo>().Completed;
    }

    public class HardmodeChapter : ScrollChapter
    {
        public override bool IsUnlocked() => QuestManager.GetQuest<DefeatWallOfFlesh>().Completed;
    }

    public class EndgameChapter : ScrollChapter
    {
        public override bool IsUnlocked() => QuestManager.GetQuest<DefeatLunaticCultist>().Completed;
    }

    /// <summary>
    /// Unlocks once all three mechanical bosses are defeated.
    /// </summary>
    public class PostMechsChapter : ScrollChapter
    {
        public override bool IsUnlocked() => QuestManager.GetQuest<DefeatAllMechs>().Completed;
    }

    /// <summary>
    /// Unlocks once Golem is defeated.
    /// </summary>
    public class PostGolemChapter : ScrollChapter
    {
        public override bool IsUnlocked() => QuestManager.GetQuest<DefeatGolem>().Completed;
    }

    /// <summary>
    /// Unlocks once the Moon Lord is defeated.
    /// </summary>
    public class PostMoonLordChapter : ScrollChapter
    {
        public override bool IsUnlocked() => QuestManager.GetQuest<DefeatMoonLord>().Completed;
    }

    /// <summary>
    /// Hidden from the log until the Moon Lord is defeated, and unlocked from then on.
    /// </summary>
    public class HiddenPostMoonLordChapter : ScrollChapter
    {
        public override bool VisibleInLog() => QuestManager.GetQuest<DefeatMoonLord>().Completed;
        public override bool IsUnlocked() => QuestManager.GetQuest<DefeatMoonLord>().Completed;
    }

    /// <summary>
    /// Unlocks once the Goblin Tinkerer has moved into a house.
    /// </summary>
    public class GoblinTinkererChapter : ScrollChapter
    {
        public override bool IsUnlocked() => QuestManager.GetQuest<HouseGoblinTinkerer>().Completed;
    }

    /// <summary>
    /// Unlocks once an NPC has moved into a house the player built (<see cref="EstablishHouse"/>).
    /// </summary>
    public class PostHousingChapter : ScrollChapter
    {
        public override bool IsUnlocked() => QuestManager.GetQuest<EstablishHouse>().Completed;
    }

    /// <summary>
    /// Unlocks when the quest jump leading into this chapter from <see cref="CraftAnyGear"/> unlocks, so it follows that jump's gating.<br/>
    /// Stays locked if no such jump exists.
    /// </summary>
    public class GearingUpChapter : ScrollChapter
    {
        public override bool IsUnlocked() => QuestManager.QuestBooks?
            .SelectMany(book => book.Chapters)
            .SelectMany(chapter => chapter.Elements)
            .OfType<QuestJumpElement>()
            .Any(jump => jump.JumpChapter == this && jump.Unlocked() &&
                jump.Connections.Any(c => c.Destination == jump && c.Source is QuestElement { Quest: CraftAnyGear })) ?? false;
    }
}
