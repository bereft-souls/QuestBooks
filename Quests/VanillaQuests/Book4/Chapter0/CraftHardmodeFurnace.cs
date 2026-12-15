using QuestBooks.Quests.QuestSystems;
using System.Linq;

namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter0;

public class CraftHardmodeFurnace : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class CraftHardmodeFurnaceCheck() : CraftItemHook<CraftHardmodeFurnace>(MatchItem)
    {
        public static bool MatchItem(Item item) => item.createTile == TileID.AdamantiteForge || (ModContent.GetModTile(item.createTile)?.AdjTiles?.Contains(TileID.AdamantiteForge) ?? false);
    }
}