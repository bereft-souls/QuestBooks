namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter0;

public class DefeatSkeletronPrime : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedMechBoss3;
}
