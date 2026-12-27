using QuestBooks.Quests.QuestSystems;
using QuestBooks.Systems;
using System.Collections.Generic;
using System.Linq;
using Terraria.ModLoader.IO;

namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter1;

public class BuildHerbGarden : VanillaQuest
{
    /// <summary>
    ///     The number of matching planted planter boxes in a row the player needs for each herb.
    /// </summary>
    public const int Target = 30;

    /// <summary>
    ///     The herb each planter box style is made for. Deathweed has both a Corruption and a Crimson planter box.
    /// </summary>
    private static readonly int[] PlanterHerbs = [
        ItemID.Daybloom,
        ItemID.Moonglow,
        ItemID.Deathweed,
        ItemID.Deathweed,
        ItemID.Blinkroot,
        ItemID.Waterleaf,
        ItemID.Shiverthorn,
        ItemID.Fireblossom
    ];

    /// <summary>
    ///     The herb of each herb tile style.
    /// </summary>
    private static readonly int[] TileHerbs = [
        ItemID.Daybloom,
        ItemID.Moonglow,
        ItemID.Blinkroot,
        ItemID.Deathweed,
        ItemID.Waterleaf,
        ItemID.Fireblossom,
        ItemID.Shiverthorn
    ];

    public const string TagKey = "PlantedHerbRows";

    /// <summary>
    ///     The herbs the player has planted a full row of.
    /// </summary>
    public readonly HashSet<int> PlantedRows = [];

    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => TileHerbs.All(PlantedRows.Contains);

    public override void SaveProgress(TagCompound tag) => tag[TagKey] = PlantedRows.ToArray();

    public override void LoadProgress(TagCompound tag)
    {
        PlantedRows.Clear();
        PlantedRows.UnionWith(tag.GetIntArray(TagKey));
    }

    public class BuildHerbGardenCheck() : PlaceTileHook(static (_, _, type, _) => type == TileID.ImmatureHerbs, OnPlant)
    {
        private static void OnPlant(int i, int j, int type, Item item)
        {
            var herb = GetPlantedHerb(i, j);

            if (herb == ItemID.None)
                return;

            var count = 1 + CountHerbs(i, j, herb, 1) + CountHerbs(i, j, herb, -1);

            if (count >= Target)
                QuestManager.GetQuest<BuildHerbGarden>().PlantedRows.Add(herb);
        }

        private static int CountHerbs(int x, int y, int herb, int direction)
        {
            var count = 0;

            while (count < Target && GetPlantedHerb(x + direction * (count + 1), y) == herb)
                count++;

            return count;
        }

        /// <summary>
        ///     Gets the herb growing at the given position, or <see cref="ItemID.None"/> if there is none
        ///     or it is not growing in its own planter box.
        /// </summary>
        private static int GetPlantedHerb(int x, int y)
        {
            var plant = Framing.GetTileSafely(x, y);
            var planter = Framing.GetTileSafely(x, y + 1);

            if (!plant.HasTile || plant.TileType is not (TileID.ImmatureHerbs or TileID.MatureHerbs or TileID.BloomingHerbs))
                return ItemID.None;

            if (!planter.HasTile || planter.TileType != TileID.PlanterBox)
                return ItemID.None;

            var herb = TileHerbs.ElementAtOrDefault(plant.TileFrameX / 18);

            return herb == PlanterHerbs.ElementAtOrDefault(planter.TileFrameY / 18) ? herb : ItemID.None;
        }
    }
}