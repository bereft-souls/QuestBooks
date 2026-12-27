namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter1;

public class DefeatFrostMoon : VanillaQuest
{
    public override bool CheckCompletion() => Main.snowMoon && NPC.waveNumber >= 15;
}