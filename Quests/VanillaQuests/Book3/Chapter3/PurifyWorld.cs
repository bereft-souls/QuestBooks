namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter3;

public class PurifyWorld : VanillaQuest
{
    // Corruption, Crimson and Hallow are counted separately, and nothing has been counted yet if there are no solid tiles.
    public override bool CheckCompletion() => WorldGen.totalSolid > 0 && WorldGen.totalEvil == 0 && WorldGen.totalBlood == 0 && WorldGen.totalGood == 0;
}