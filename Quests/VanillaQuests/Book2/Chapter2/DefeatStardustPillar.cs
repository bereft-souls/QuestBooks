namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter2;

public class DefeatStardustPillar : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedTowerStardust;
}