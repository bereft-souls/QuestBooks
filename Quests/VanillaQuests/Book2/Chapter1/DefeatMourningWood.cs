using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter1;

public class DefeatMourningWood : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class MourningWoodCheck() : KillNPCHook<DefeatMourningWood>(NPCID.MourningWood);
}