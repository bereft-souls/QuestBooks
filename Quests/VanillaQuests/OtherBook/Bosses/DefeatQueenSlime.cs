namespace QuestBooks.Quests.VanillaQuests.OtherBook.Bosses;

public class DefeatQueenSlime : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedQueenSlime;
}
