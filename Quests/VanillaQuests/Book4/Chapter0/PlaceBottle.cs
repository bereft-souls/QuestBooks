using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter0;

public class PlaceBottle : VanillaQuest
{
    public override bool CheckCompletion() => false;

    // Bottles can only be placed on platforms, tables and similar surfaces to begin with.
    public class PlaceBottleCheck() : PlaceTileHook<PlaceBottle>(TileID.Bottles);
}