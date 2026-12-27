namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0;

public class EnterOcean : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => Main.LocalPlayer.ZoneBeach;
}