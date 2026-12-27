namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter1;

public class DefeatPlantera : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedPlantBoss;
}
