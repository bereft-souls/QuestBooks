namespace QuestBooks.Quests.VanillaQuests.OtherBook.Bosses;

public class DefeatMoonLord : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedMoonlord;
}
