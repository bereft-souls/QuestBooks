namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter0;

public class DefeatTheTwins : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedMechBoss2;
}
