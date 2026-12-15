using QuestBooks.Quests.QuestSystems;
using System.Linq;

namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter0;

public class CraftAnvil : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class CraftAnvilCheck() : CraftItemHook<CraftAnvil>(MatchItem)
    {
        public static bool MatchItem(Item item) => item.createTile == TileID.Anvils || (ModContent.GetModTile(item.createTile)?.AdjTiles?.Contains(TileID.Anvils) ?? false);
    }
}