namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter1;

public class UseCombatBook : VanillaQuest
{
    public override bool CheckCompletion() => NPC.combatBookWasUsed;
}