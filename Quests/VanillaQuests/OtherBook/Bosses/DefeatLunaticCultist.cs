namespace QuestBooks.Quests.VanillaQuests.OtherBook.Bosses;

public class DefeatLunaticCultist : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedAncientCultist;
}
