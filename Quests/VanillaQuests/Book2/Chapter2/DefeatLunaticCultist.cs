namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter2;

public class DefeatLunaticCultist : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedAncientCultist;
}
