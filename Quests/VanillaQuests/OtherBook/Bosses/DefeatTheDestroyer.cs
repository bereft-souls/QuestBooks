namespace QuestBooks.Quests.VanillaQuests.OtherBook.Bosses;

public class DefeatTheDestroyer : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedMechBoss1;
}
