using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter1;

public class CraftReturnPotion : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => false;

    public class CraftReturnPotionCheck() : CraftItemHook<CraftReturnPotion>(ItemID.PotionOfReturn);
}