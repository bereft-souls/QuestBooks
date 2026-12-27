using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter1;

public class LootGoldenChest : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class LootGoldenChestCheck() : LootChestHook<LootGoldenChest>(
        static (x, y, _) => Match(x, y, TileID.Containers, ChestFrames.Gold) && !ChestSystem.IsOnSurface(y) && !ChestSystem.IsInDungeon(x, y));
}