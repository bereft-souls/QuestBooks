namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0
{
    public class DefeatEyeOfCthulhu : VanillaQuest
    {
        public override bool CheckCompletion() => NPC.downedBoss1;
    }
}
