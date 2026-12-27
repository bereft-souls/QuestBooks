namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter2;

public class GetSharpeningStation : VanillaQuest
{
    public override bool CheckCompletion() => AnyPlayer(static player => player.HasItem(ItemID.SharpeningStation));
}