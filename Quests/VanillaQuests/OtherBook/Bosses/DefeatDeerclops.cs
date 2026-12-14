namespace QuestBooks.Quests.VanillaQuests.OtherBook.Bosses
{
    public class DefeatDeerclops : VanillaQuest
    {
        public override bool CheckCompletion() => NPC.downedDeerclops;
    }
}
