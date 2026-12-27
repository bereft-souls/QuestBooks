using QuestBooks.Quests.QuestSystems;
using System.Linq;

namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter0;

public class CraftBed : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class CraftBedCheck() : CraftItemHook<CraftBed>(static item => item.createTile == TileID.Beds || (ModContent.GetModTile(item.createTile)?.AdjTiles?.Contains(TileID.Beds) ?? false));
}