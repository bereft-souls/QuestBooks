namespace QuestBooks.Quests.VanillaQuests.OtherBook.Bosses;

public class DefeatSkeletronPrime : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedMechBoss3;
}
