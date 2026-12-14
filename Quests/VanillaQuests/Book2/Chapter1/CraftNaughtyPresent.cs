using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter1;

public class CraftNaughtyPresent : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class CraftNaughtyPresentCheck() : CraftItemHook<CraftNaughtyPresent>(ItemID.NaughtyPresent);
}