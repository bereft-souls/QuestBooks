namespace QuestBooks.Quests.VanillaQuests.OtherBook.Bosses
{
    public class DefeatQueenBee : VanillaQuest
    {
        public override bool CheckCompletion() => NPC.downedQueenBee;
    }
}
