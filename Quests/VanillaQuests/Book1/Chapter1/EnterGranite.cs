namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter1;

public class EnterGranite : VanillaQuest
{
    public override bool CheckCompletion() => Main.LocalPlayer.ZoneGranite;
}