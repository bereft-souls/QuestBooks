namespace QuestBooks.Quests.VanillaQuests.OtherBook.Bosses;

public class DefeatGolem : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedGolemBoss;
}
