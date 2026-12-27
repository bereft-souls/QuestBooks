namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter1;

public class DefeatMartianInvasion : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedMartians;
}
