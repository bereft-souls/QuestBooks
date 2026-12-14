namespace QuestBooks.Quests.VanillaQuests.OtherBook.Bosses;

public class DefeatEmpressOfLight : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedEmpressOfLight;
}
