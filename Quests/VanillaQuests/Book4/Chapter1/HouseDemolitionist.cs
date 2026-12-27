namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter1;

public class HouseDemolitionist : VanillaQuest
{
    public override bool CheckCompletion() => AnyHousedNPC(NPCID.Demolitionist);
}