using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter2;

public class CraftGoblinTech : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => false;

    public class CraftGoblinTechCheck() : CraftItemHook<CraftGoblinTech>(ItemID.GoblinTech);
}