namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter0;

public class GetDesertShard : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => Main.LocalPlayer.HasItem(ItemID.LightShard) || Main.LocalPlayer.HasItem(ItemID.DarkShard);
}