using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.OtherBook.Events;

public class DefeatFrostMoon : VanillaQuest
{
    public override bool CheckCompletion() => Main.snowMoon && NPC.waveNumber >= 15;
}

public class DefeatIceQueen : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class IceQueenCheck() : KillNPCHook<DefeatIceQueen>(NPCID.IceQueen);
}

public class DefeatSantaNK1 : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class SantaNK1Check() : KillNPCHook<DefeatSantaNK1>(NPCID.SantaNK1);
}

public class DefeatEverscream : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class EverscreamCheck() : KillNPCHook<DefeatEverscream>(NPCID.Everscream);
}