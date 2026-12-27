using QuestBooks.Quests.QuestSystems;
using System.Linq;

namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter0;

public class CraftCauldron : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class CraftCauldronCheck() : CraftItemHook<CraftCauldron>(static item => item.createTile == TileID.CookingPots || (ModContent.GetModTile(item.createTile)?.AdjTiles?.Contains(TileID.CookingPots) ?? false));
}