namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter1;

public class UseCombatBookVolumeTwo : VanillaQuest
{
    public override bool CheckCompletion() => NPC.combatBookVolumeTwoWasUsed;
}