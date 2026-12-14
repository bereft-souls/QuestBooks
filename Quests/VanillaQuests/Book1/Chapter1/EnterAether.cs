namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter1;

public class EnterAether : VanillaQuest
{
    public override bool CheckCompletion() => Main.LocalPlayer.ZoneShimmer;
}