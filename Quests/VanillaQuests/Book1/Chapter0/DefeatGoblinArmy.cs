namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0;

public class DefeatGoblinArmy : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedGoblins;
}
