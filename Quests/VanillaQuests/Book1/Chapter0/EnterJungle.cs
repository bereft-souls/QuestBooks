namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0;

public class EnterJungle : VanillaQuest
{
    public override bool CheckCompletion() => Main.LocalPlayer.ZoneJungle;
}