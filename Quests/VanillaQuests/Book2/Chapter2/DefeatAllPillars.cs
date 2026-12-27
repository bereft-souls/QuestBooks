namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter2;

public class DefeatAllPillars : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedTowers;
}