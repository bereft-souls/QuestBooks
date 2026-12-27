using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter1;

public class CraftSuperHealingPotion : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => false;

    public class CraftSuperHealingPotionCheck() : CraftItemHook<CraftSuperHealingPotion>(ItemID.SuperHealingPotion);
}