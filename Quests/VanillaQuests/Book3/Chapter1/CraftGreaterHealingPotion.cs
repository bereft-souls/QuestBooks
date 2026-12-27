using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter1;

public class CraftGreaterHealingPotion : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => false;

    public class CraftGreaterHealingPotionCheck() : CraftItemHook<CraftGreaterHealingPotion>(ItemID.GreaterHealingPotion);
}