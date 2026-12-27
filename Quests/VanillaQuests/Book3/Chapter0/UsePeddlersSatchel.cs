namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter0;

public class UsePeddlersSatchel : VanillaQuest
{
    // The effect of the item applies to the whole world.
    public override QuestType QuestType => QuestType.World;

    public override bool CheckCompletion() => NPC.peddlersSatchelWasUsed;
}