using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter1;

public class LootBiomeChest : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class LootBiomeChestCheck() : LootChestHook<LootBiomeChest>(static (x, y, _) =>
        Match(x, y,
            TileID.Containers,
            ChestFrames.DungeonCorruption,
            ChestFrames.DungeonCrimson,
            ChestFrames.DungeonHallow,
            ChestFrames.DungeonJungle,
            ChestFrames.DungeonTundra
        ) || Match(x, y,
            TileID.Containers2,
            ChestFrames.DungeonDesert));
}