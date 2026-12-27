using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter1;

public class DefeatSantaNK1 : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class SantaNK1Check() : KillNPCHook<DefeatSantaNK1>(NPCID.SantaNK1);
}