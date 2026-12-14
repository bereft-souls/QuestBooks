namespace QuestBooks.Quests.VanillaQuests.OtherBook.Bosses
{
    public class DefeatEyeOfCthulhu : VanillaQuest
    {
        public override bool CheckCompletion() => NPC.downedBoss1;
    }
}
