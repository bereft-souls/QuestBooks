namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter1;

public class DefeatEmpressOfLight : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedEmpressOfLight;
}
