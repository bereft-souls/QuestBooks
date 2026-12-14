namespace QuestBooks.Quests.VanillaQuests.OtherBook.Events;

public class DefeatMartianInvasion : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedMartians;
}
