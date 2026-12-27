namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter2;

public class GetSundial : VanillaQuest
{
    public override bool CheckCompletion() => AnyPlayer(static player => player.HasItem(ItemID.Sundial));
}