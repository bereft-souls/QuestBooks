namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter1;

public class HouseTruffle : VanillaQuest
{
    public override bool CheckCompletion() => AnyHousedNPC(NPCID.Truffle);
}