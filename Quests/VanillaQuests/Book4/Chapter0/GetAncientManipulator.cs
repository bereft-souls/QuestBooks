namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter0;

public class GetAncientManipulator : VanillaQuest
{
    public override bool CheckCompletion() => AnyPlayer(static player => player.HasItem(ItemID.LunarCraftingStation));
}