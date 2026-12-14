namespace QuestBooks.Quests.VanillaQuests.OtherBook.Bosses;

public class DefeatKingSlime : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedSlimeKing;
}
