namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter1;

public class EnterUnderworld : VanillaQuest
{
    public override bool CheckCompletion() => Main.LocalPlayer.ZoneUnderworldHeight;
}