namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter0;

public class DefeatPirates : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedPirates;
}
