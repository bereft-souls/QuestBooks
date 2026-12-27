namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter2;

public class GetBastStatue : VanillaQuest
{
    public override bool CheckCompletion() => AnyPlayer(static player => player.HasItem(ItemID.CatBast));
}