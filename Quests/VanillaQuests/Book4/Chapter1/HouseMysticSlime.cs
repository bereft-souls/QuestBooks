namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter1;

public class HouseMysticSlime : VanillaQuest
{
    public override bool CheckCompletion() => AnyHousedNPC(NPCID.TownSlimeYellow);
}