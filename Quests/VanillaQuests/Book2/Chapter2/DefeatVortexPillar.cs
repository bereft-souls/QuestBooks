namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter2;

public class DefeatVortexPillar : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedTowerVortex;
}