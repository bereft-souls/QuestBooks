namespace QuestBooks.Quests.VanillaQuests.OtherBook.Bosses;

public class DefeatDukeFishron : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedFishron;
}
