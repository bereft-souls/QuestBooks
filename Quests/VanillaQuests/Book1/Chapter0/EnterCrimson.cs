namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0;

public class EnterCrimson : VanillaQuest
{
    public override bool CheckCompletion() => Main.LocalPlayer.ZoneCrimson;
}