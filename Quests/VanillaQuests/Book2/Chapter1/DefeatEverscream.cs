using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter1;

public class DefeatEverscream : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class EverscreamCheck() : KillNPCHook<DefeatEverscream>(NPCID.Everscream);
}