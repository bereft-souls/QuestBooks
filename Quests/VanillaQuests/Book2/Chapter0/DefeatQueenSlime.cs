namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter0;

public class DefeatQueenSlime : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedQueenSlime;
}
