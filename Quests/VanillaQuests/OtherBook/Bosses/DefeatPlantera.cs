namespace QuestBooks.Quests.VanillaQuests.OtherBook.Bosses;

public class DefeatPlantera : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedPlantBoss;
}
