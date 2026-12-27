using System.Collections.Generic;
using System.Linq;
using Terraria.ModLoader.IO;

namespace QuestBooks.Quests.QuestSystems;

public sealed class ChestSystem : ModSystem
{
    private sealed class ChestSystemGlobalTile : GlobalTile
    {
        public override void KillTile(int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            // Every tile of a chest is killed when it breaks, including the top left one that it is stored under.
            if (!fail && !effectOnly)
                flags.Remove((i, j));
        }
    }

    private const string CountTag = "ChestCount";

    private const string KeysXTag = "ChestKeysX";

    private const string KeysYTag = "ChestKeysY";

    private const string ValuesTag = "ChestValues";

    private static readonly Dictionary<(int X, int Y), bool> flags = [];

    // The chest that each player had open last update.
    private static readonly int[] openChests = new int[Main.maxPlayers];

    private static bool populated;

    public override void PostWorldGen() => Populate();

    public override void ClearWorld()
    {
        flags.Clear();
        Array.Fill(openChests, -1);
        populated = false;
    }

    // Open chests are known to the server, so this covers both singleplayer and multiplayer
    // and only counts chests that were actually opened, not locked ones that were clicked.
    public override void PostUpdatePlayers()
    {
        if (Main.netMode == NetmodeID.MultiplayerClient)
            return;

        // Worlds generated without the mod have no chest data, so treat their existing chests as natural.
        if (!populated)
        {
            populated = true;

            if (flags.Count == 0)
                Populate();
        }

        foreach (var player in Main.ActivePlayers)
        {
            var index = player.chest;

            if (index == openChests[player.whoAmI])
                continue;

            openChests[player.whoAmI] = index;

            if (index < 0 || Main.chest[index] is not { } chest || !IsNatural(chest.x, chest.y))
                continue;

            flags[(chest.x, chest.y)] = true;

            foreach (var hook in ModContent.GetContent<LootChestHook>())
                hook.OpenChest(chest.x, chest.y, Framing.GetTileSafely(chest.x, chest.y).TileType);
        }
    }

    public override void SaveWorldData(TagCompound tag) => Save(tag);

    public override void LoadWorldData(TagCompound tag) => Load(tag);

    /// <summary>
    ///     Determines whether the chest at the given coordinates has been naturally generated.
    /// </summary>
    /// <param name="x">
    ///     The horizontal coordinate of the chest, in tiles.
    /// </param>
    /// <param name="y">
    ///     The vertical coordinate of the chest, in tiles.
    /// </param>
    /// <returns>
    ///     <see langword="true"/> if the chest at the given coordinates has been naturally generated;
    ///     otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     <paramref name="x"/> or <paramref name="y"/> is negative.
    /// </exception>
    public static bool IsNatural(int x, int y)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(x);
        ArgumentOutOfRangeException.ThrowIfNegative(y);

        return flags.ContainsKey((x, y));
    }

    /// <summary>
    ///     Determines whether the chest at the given coordinates has been explored by a player.
    /// </summary>
    /// <param name="x">
    ///     The horizontal coordinate of the chest, in tiles.
    /// </param>
    /// <param name="y">
    ///     The vertical coordinate of the chest, in tiles.
    /// </param>
    /// <returns>
    ///     <see langword="true"/> if the chest at the given coordinates has been explored by a player;
    ///     otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     <paramref name="x"/> or <paramref name="y"/> is negative.
    /// </exception>
    public static bool IsExplored(int x, int y)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(x);
        ArgumentOutOfRangeException.ThrowIfNegative(y);

        return flags.TryGetValue((x, y), out var data) && data;
    }

    public static bool IsInDungeon(int x, int y) => Main.wallDungeon[Framing.GetTileSafely(x, y).WallType];

    public static bool IsOnSurface(int y) => y <= Main.worldSurface;

    private static void Populate()
    {
        for (var i = 0; i < Main.maxChests; i++)
        {
            var chest = Main.chest[i];

            if (chest == null)
                continue;

            flags[(chest.x, chest.y)] = false;
        }
    }

    private static void Save(TagCompound tag)
    {
        tag[CountTag] = flags.Count;

        var keys = new List<(int X, int Y)>();
        var values = new List<bool>();

        foreach (var (key, value) in flags)
        {
            keys.Add(key);
            values.Add(value);
        }

        tag[KeysXTag] = keys.Select(key => key.X).ToList();
        tag[KeysYTag] = keys.Select(key => key.Y).ToList();
        tag[ValuesTag] = values;
    }

    private static void Load(TagCompound tag)
    {
        var count = tag.GetInt(CountTag);

        var keysX = tag.GetList<int>(KeysXTag);
        var keysY = tag.GetList<int>(KeysYTag);

        var keys = keysX.Zip(keysY).ToArray();
        var values = tag.GetList<bool>(ValuesTag);

        for (var i = 0; i < count; i++)
            flags[keys[i]] = values[i];
    }
}