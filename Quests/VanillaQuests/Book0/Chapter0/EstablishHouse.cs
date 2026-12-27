namespace QuestBooks.Quests.VanillaQuests.Book0.Chapter0;

public class EstablishHouse : VanillaQuest
{
    public override bool CheckCompletion() => AnyNPCs(static npc => npc.IsHoused());
}
