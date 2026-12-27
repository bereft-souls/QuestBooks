namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter1;

public class DefeatGolem : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedGolemBoss;
}
