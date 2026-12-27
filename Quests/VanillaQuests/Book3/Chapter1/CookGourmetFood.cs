using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter1;

public class CookGourmetFood : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => false;

    public class CookGourmetFoodCheck() : CraftItemHook<CookGourmetFood>(static item => item.buffType is BuffID.WellFed2 or BuffID.WellFed3);
}