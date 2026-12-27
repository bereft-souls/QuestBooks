using QuestBooks.Quests.QuestSystems;
using System.Linq;

namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter0;

public class CraftCookingPot : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class CraftCookingPotCheck() : CraftItemHook<CraftCookingPot>(static item => item.createTile == TileID.CookingPots || (ModContent.GetModTile(item.createTile)?.AdjTiles?.Contains(TileID.CookingPots) ?? false));
}