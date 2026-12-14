namespace QuestBooks.Quests.VanillaQuests.OtherBook.Events;

public class DefeatPirates : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedPirates;
}
