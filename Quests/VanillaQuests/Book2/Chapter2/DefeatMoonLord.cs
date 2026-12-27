namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter2;

public class DefeatMoonLord : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedMoonlord;
}
