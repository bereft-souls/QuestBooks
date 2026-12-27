namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0
{
    public class DefeatSkeletron : VanillaQuest
    {
        public override bool CheckCompletion() => NPC.downedBoss3;
    }
}
