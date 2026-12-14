namespace QuestBooks.Quests.VanillaQuests.OtherBook.Bosses
{
    public class DefeatWallOfFlesh : VanillaQuest
    {
        public override bool CheckCompletion() => Main.hardMode;
    }
}
