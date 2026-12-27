namespace QuestBooks.Quests.VanillaQuests.Book0.Chapter0;

public class EnterForest : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => Main.LocalPlayer.ZoneForest;
}
