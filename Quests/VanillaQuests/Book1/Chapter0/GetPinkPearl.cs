namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0;

public class GetPinkPearl : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    // Oysters are the only source of pearls.
    public override bool CheckCompletion() => Main.LocalPlayer.HasItem(ItemID.PinkPearl);
}