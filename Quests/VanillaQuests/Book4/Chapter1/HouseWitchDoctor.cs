namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter1;

public class HouseWitchDoctor : VanillaQuest
{
    public override bool CheckCompletion() => AnyHousedNPC(NPCID.WitchDoctor);
}