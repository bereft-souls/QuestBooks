namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0
{
    public class DefeatQueenBee : VanillaQuest
    {
        public override bool CheckCompletion() => NPC.downedQueenBee;
    }
}
