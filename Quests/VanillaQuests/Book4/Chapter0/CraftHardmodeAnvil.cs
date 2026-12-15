using QuestBooks.Quests.QuestSystems;
using System.Linq;

namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter0;

public class CraftHardmodeAnvil : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class CraftHardmodeAnvilCheck() : CraftItemHook<CraftHardmodeAnvil>(MatchItem)
    {
        public static bool MatchItem(Item item) => item.createTile == TileID.MythrilAnvil || (ModContent.GetModTile(item.createTile)?.AdjTiles?.Contains(TileID.MythrilAnvil) ?? false);
    }
}