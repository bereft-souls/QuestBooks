namespace QuestBooks.Quests.VanillaQuests.OtherBook.Bosses
{
    public class DefeatSkeletron : VanillaQuest
    {
        public override bool CheckCompletion() => NPC.downedBoss3;
    }
}
