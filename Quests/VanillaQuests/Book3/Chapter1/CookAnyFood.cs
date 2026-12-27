using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter1;

public class CookAnyFood : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => false;

    public class CookAnyFoodCheck() : CraftItemHook<CookAnyFood>(static item => item.buffType is BuffID.WellFed or BuffID.WellFed2 or BuffID.WellFed3);
}