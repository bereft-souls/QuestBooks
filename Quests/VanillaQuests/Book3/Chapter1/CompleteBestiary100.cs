namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter1;

public class CompleteBestiary100 : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => Main.GetBestiaryProgressReport().CompletionPercent >= 1f;
}