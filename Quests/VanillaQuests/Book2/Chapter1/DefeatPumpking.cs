using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter1;

public class DefeatPumpking : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class PumpkingCheck() : KillNPCHook<DefeatPumpking>(NPCID.Pumpking);
}