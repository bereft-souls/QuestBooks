namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter1
{
    public class DefeatWallOfFlesh : VanillaQuest
    {
        public override bool CheckCompletion() => Main.hardMode;
    }
}
