namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter1;

public class HouseDyeTrader : VanillaQuest
{
    public override bool CheckCompletion() => AnyHousedNPC(NPCID.DyeTrader);
}