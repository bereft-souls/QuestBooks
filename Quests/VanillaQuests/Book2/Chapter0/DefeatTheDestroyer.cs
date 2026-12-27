namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter0;

public class DefeatTheDestroyer : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedMechBoss1;
}
