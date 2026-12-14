namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter1;

public class CombatTownNPCs : VanillaQuest
{
    public override bool CheckCompletion() => NPC.combatBookWasUsed && NPC.combatBookVolumeTwoWasUsed;
}