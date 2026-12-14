namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter1;

public class EnterTemple : VanillaQuest
{
    public override bool CheckCompletion() => Main.LocalPlayer.ZoneLihzhardTemple;
}