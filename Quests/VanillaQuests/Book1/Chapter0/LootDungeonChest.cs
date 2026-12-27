using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0;

public class LootDungeonChest : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class LootDungeonChestCheck() : LootChestHook<LootDungeonChest>(
        // Locked Gold Chests turn into regular ones once they are unlocked.
        static (x, y, _) => Match(x, y, TileID.Containers, ChestFrames.Gold) && ChestSystem.IsInDungeon(x, y));
}