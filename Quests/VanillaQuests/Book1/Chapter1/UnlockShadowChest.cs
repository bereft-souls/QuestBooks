using QuestBooks.Quests.QuestSystems;
using QuestBooks.Systems;

namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter1;

public class UnlockShadowChest : VanillaQuest
{
    public override void Load() => On_Chest.Unlock += Check;

    public override bool CheckCompletion() => false;

    private static bool Check(On_Chest.orig_Unlock orig, int x, int y)
    {
        var tile = Framing.GetTileSafely(x, y);
        var locked = tile.TileType == TileID.Containers && tile.TileFrameX / 36 == ChestFrames.LockedShadow;

        var unlocked = orig(x, y);

        if (locked && unlocked)
            QuestBooksMod.CompleteQuest<UnlockShadowChest>();

        return unlocked;
    }
}