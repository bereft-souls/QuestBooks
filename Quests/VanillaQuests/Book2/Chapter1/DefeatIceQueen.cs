using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter1;

public class DefeatIceQueen : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class IceQueenCheck() : KillNPCHook<DefeatIceQueen>(NPCID.IceQueen);
}