namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter1;

public class DefeatPumpkinMoon : VanillaQuest
{
    public override bool CheckCompletion() => Main.pumpkinMoon && NPC.waveNumber >= 15;
}