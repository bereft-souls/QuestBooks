namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0;

public class DefeatKingSlime : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedSlimeKing;
}
