using QuestBooks.Quests.QuestSystems;
using System.Linq;

namespace QuestBooks.Quests.VanillaQuests.Book0.Chapter0;

public class ChopTree : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => false;

    public class ChopTreeCheck() : KillTileHook<ChopTree>(static (_, _, type) =>
        (TileID.Sets.IsATreeTrunk[type] && type != TileID.MushroomTrees)
        || type == TileID.PalmTree // I genuinely have no idea why vanilla does not consider palms as trunks
        || (ModContent.GetModTile(type)?.AdjTiles.Contains(TileID.Trees) ?? false));
}