using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter2;

public class GetAnyBanner : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => false;

    public class GetAnyBannerCheck() : PlaceTileHook<GetAnyBanner>(static (_, _, _, item) =>
        // The first 22 banner styles are decorative. Only modded banners are known to NPCLoader.
        item is not null && ((item.createTile == TileID.Banners && item.placeStyle >= 22) || NPCLoader.BannerItemToNPC(item.type) != -1));
}