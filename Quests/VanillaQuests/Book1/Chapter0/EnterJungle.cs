namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0;

public class EnterJungle : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => Main.LocalPlayer.ZoneJungle;
}