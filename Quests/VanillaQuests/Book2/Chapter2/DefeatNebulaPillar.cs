namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter2;

public class DefeatNebulaPillar : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedTowerNebula;
}