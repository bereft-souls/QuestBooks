namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0
{
    public class DefeatDeerclops : VanillaQuest
    {
        public override bool CheckCompletion() => NPC.downedDeerclops;
    }
}
