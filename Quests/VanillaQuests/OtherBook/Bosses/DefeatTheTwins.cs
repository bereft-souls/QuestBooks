namespace QuestBooks.Quests.VanillaQuests.OtherBook.Bosses;

public class DefeatTheTwins : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedMechBoss2;
}
