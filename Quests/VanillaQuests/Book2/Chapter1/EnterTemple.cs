namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter1;

public class EnterTemple : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => Main.LocalPlayer.ZoneLihzhardTemple;
}