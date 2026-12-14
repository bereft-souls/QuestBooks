namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter0;

public class DefeatAllMechs : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3;
}