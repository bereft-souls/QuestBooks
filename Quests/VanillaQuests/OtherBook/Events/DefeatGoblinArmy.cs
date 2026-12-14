namespace QuestBooks.Quests.VanillaQuests.OtherBook.Events;

public class DefeatGoblinArmy : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedGoblins;
}
