namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0;

public class EnterDesert : VanillaQuest
{
    public override bool CheckCompletion() => Main.LocalPlayer.ZoneDesert;
}