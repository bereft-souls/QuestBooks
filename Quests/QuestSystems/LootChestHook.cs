using QuestBooks.Systems;
using System.Linq;

namespace QuestBooks.Quests.QuestSystems;

public delegate bool LootChestPredicate(int x, int y, int type);

public delegate void LootChestCallback(int x, int y, int type);

/// <summary>
///     Invoked by <see cref="ChestSystem"/> whenever a player opens a naturally generated chest.
/// </summary>
public abstract class LootChestHook : ModType
{
    /// <summary>
    ///     Gets the predicate that determines whether this hook should be invoked when a natural chest is opened.
    /// </summary>
    /// <remarks>
    ///     If <see langword="null"/>, evaluates as <see langword="true"/>.
    /// </remarks>
    public LootChestPredicate Predicate { get; init; }

    /// <summary>
    ///     Gets the callback that is invoked when a natural chest is opened and the predicate matches.
    /// </summary>
    public LootChestCallback Callback { get; init; }

    /// <summary>
    ///     Initializes a new instance of the <see cref="LootChestHook"/> class with the specified predicate and callback.
    /// </summary>
    /// <param name="predicate">
    ///     The predicate that determines whether this hook should be invoked when a natural chest is opened.
    /// </param>
    /// <param name="callback">
    ///     The callback that is invoked when a natural chest is opened and the predicate matches.
    /// </param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="callback"/> is <see langword="null"/>.
    /// </exception>
    public LootChestHook(LootChestPredicate predicate, LootChestCallback callback)
    {
        ArgumentNullException.ThrowIfNull(callback);

        Predicate = predicate;
        Callback = callback;
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="LootChestHook"/> class with the specified callback.
    /// </summary>
    /// <param name="callback">
    ///     The callback that is invoked when a natural chest is opened and the predicate matches.
    /// </param>
    public LootChestHook(LootChestCallback callback) : this(null, callback) { }

    protected sealed override void Register() => ModTypeLookup<LootChestHook>.Register(this);

    /// <param name="x">The X coordinate of the chest's top left tile.</param>
    /// <param name="y">The Y coordinate of the chest's top left tile.</param>
    /// <param name="type">The type of the chest tile.</param>
    internal void OpenChest(int x, int y, int type)
    {
        var matches = Predicate?.Invoke(x, y, type) ?? true;

        if (!matches)
            return;

        Callback.Invoke(x, y, type);
    }
}

public abstract class LootChestHook<TQuest> : LootChestHook
    where TQuest : Quest
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="LootChestHook{TQuest}"/> class with the specified predicate.
    /// </summary>
    /// <param name="predicate">
    ///     The predicate that determines whether this hook should be invoked when a natural chest is opened.
    /// </param>
    public LootChestHook(LootChestPredicate predicate) : base(predicate, Complete) { }

    /// <summary>
    ///     Initializes a new instance of the <see cref="LootChestHook{TQuest}"/> class with the specified type and frames.
    /// </summary>
    /// <param name="type">
    ///     The type of the chest tile to match.
    /// </param>
    /// <param name="frames">
    ///     The frames of the chest tile to match.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     <paramref name="type"/> is negative or zero.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="frames"/> is <see langword="null"/>.
    /// </exception>
    public LootChestHook(int type, params int[] frames) : base(Complete)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(type);
        ArgumentNullException.ThrowIfNull(frames);

        Predicate = (x, y, _) => Match(x, y, type, frames);
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="LootChestHook{TQuest}"/> class with the specified type and frames.
    /// </summary>
    /// <param name="getType">
    ///     The function to retrieve the type of the chest tile to match.
    /// </param>
    /// <param name="frames">
    ///     The frames of the chest tile to match.
    /// </param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="getType"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="frames"/> is <see langword="null"/>.
    /// </exception>
    public LootChestHook(Func<int> getType, params int[] frames) : base(Complete)
    {
        ArgumentNullException.ThrowIfNull(getType);
        ArgumentNullException.ThrowIfNull(frames);

        Predicate = (x, y, _) => Match(x, y, getType, frames);
    }

    protected static bool Match(int x, int y, Func<int> getType, params int[] frames) => Match(x, y, getType(), frames);

    protected static bool Match(int x, int y, int type, params int[] frames)
    {
        var tile = Framing.GetTileSafely(x, y);

        return tile.TileType == type && frames.Contains(tile.TileFrameX / 36);
    }

    protected static void Complete(int x, int y, int type) => QuestBooksMod.CompleteQuest<TQuest>();
}
