namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter1;

public class DefeatDukeFishron : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedFishron;
}
