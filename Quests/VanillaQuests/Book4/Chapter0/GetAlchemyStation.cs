namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter0;

public class GetAlchemyStation : VanillaQuest
{
    public override bool CheckCompletion() => AnyPlayer(static player => player.HasItem(ItemID.AlchemyTable));
}