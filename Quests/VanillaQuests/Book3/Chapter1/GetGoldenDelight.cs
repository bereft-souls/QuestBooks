namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter1;

public class GetGoldenDelight : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => Main.LocalPlayer.HasItem(ItemID.GoldenDelight);
}