using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter2;

public class CraftPDA : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class CraftPDACheck() : CraftItemHook<CraftPDA>(ItemID.PDA);
}