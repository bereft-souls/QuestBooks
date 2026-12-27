using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0;

public class LootSurfaceChest : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class LootSurfaceChestCheck() : LootChestHook<LootSurfaceChest>(
        static (x, y, _) => Match(x, y, TileID.Containers, ChestFrames.Wood, ChestFrames.Gold) && ChestSystem.IsOnSurface(y) && !ChestSystem.IsInDungeon(x, y));
}