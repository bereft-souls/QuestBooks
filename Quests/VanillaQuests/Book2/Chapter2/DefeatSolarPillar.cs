namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter2;

public class DefeatSolarPillar : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedTowerSolar;
}