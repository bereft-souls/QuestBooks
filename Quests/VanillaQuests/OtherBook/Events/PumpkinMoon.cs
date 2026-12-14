using QuestBooks.Quests.QuestSystems;
using QuestBooks.Systems;

namespace QuestBooks.Quests.VanillaQuests.OtherBook.Events;

public class DefeatPumpkinMoon : VanillaQuest
{
    public override bool CheckCompletion() => Main.pumpkinMoon && NPC.waveNumber >= 15;
}

public class DefeatPumpking : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class PumpkingCheck() : KillNPCHook<DefeatPumpking>(NPCID.Pumpking);
}

public class DefeatMourningWood : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class MourningWoodCheck() : KillNPCHook<DefeatMourningWood>(NPCID.MourningWood);
}