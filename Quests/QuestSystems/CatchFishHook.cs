using QuestBooks.Systems;

namespace QuestBooks.Quests.QuestSystems;

public delegate bool CatchFishPredicate(Item fish);

public delegate void CatchFishCallback(Item fish);

public abstract class CatchFishHook : ModPlayer
{
    /// <summary>
    ///     Gets the predicate that determines whether this hook should be invoked when a fish is caught.
    /// </summary>
    /// <remarks>
    ///     If <see langword="null"/>, evaluates as <see langword="true"/>.
    /// </remarks>
    public CatchFishPredicate Predicate { get; init; }

    /// <summary>
    ///     Gets the callback that is invoked when a fish is caught and the predicate matches.
    /// </summary>
    public CatchFishCallback Callback { get; init; }

    /// <summary>
    ///     Initializes a new instance of the <see cref="CatchFishHook"/> class with the specified predicate and callback.
    /// </summary>
    /// <param name="predicate">
    ///     The predicate that determines whether this hook should be invoked when a fish is caught.
    /// </param>
    /// <param name="callback">
    ///     The callback that is invoked when a fish is caught and the predicate matches.
    /// </param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="callback"/> is <see langword="null"/>.
    /// </exception>
    public CatchFishHook(CatchFishPredicate predicate, CatchFishCallback callback)
    {
        ArgumentNullException.ThrowIfNull(callback);

        Predicate = predicate;
        Callback = callback;
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="CatchFishHook"/> class with the specified callback.
    /// </summary>
    /// <param name="callback">
    ///     The callback that is invoked when a fish is caught and the predicate matches.
    /// </param>
    /// <remarks>
    ///     Checks for any fish caught, regardless of type.
    /// </remarks>
    public CatchFishHook(CatchFishCallback callback) : this(null, callback) { }

    // CatchFish runs as soon as something bites, and the player can still fail to reel it in.
    // ModifyCaughtFish only runs once the catch is being handed to the player.
    public override void ModifyCaughtFish(Item fish)
    {
        var matches = Predicate?.Invoke(fish) ?? true;

        if (!matches)
            return;

        Callback.Invoke(fish);
    }
}

public abstract class CatchFishHook<TQuest> : CatchFishHook
    where TQuest : Quest
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CatchFishHook{TQuest}"/> class with the specified predicate.
    /// </summary>
    /// <param name="predicate">
    ///     The predicate that determines whether this hook should be invoked when a fish is caught.
    /// </param>
    public CatchFishHook(CatchFishPredicate predicate) : base(predicate, Complete) { }

    /// <summary>
    ///     Initializes a new instance of the <see cref="CatchFishHook{TQuest}"/> class.
    /// </summary>
    /// <remarks>
    ///     Checks for any fish caught, regardless of type.
    /// </remarks>
    public CatchFishHook() : base(Complete) { }

    /// <summary>
    ///     Initializes a new instance of the <see cref="CatchFishHook{TQuest}"/> class with the specified fish type.
    /// </summary>
    /// <param name="type">
    ///     The type of the fish that should trigger this hook when caught.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     <paramref name="type"/> is negative or zero.
    /// </exception>
    public CatchFishHook(int type) : base(Complete)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(type);
        Predicate = fish => Match(fish, type);
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="CatchFishHook{TQuest}"/> class with the specified fish type.
    /// </summary>
    /// <param name="set">
    ///     A factory bool set of the fish that should trigger this hook when caught.
    /// </param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="set"/> is null.
    /// </exception>
    public CatchFishHook(Func<bool[]> set) : base(Complete)
    {
        ArgumentNullException.ThrowIfNull(set);
        Predicate = fish => Match(fish, set);
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="CatchFishHook{TQuest}"/> class with the specified fish type.
    /// </summary>
    /// <param name="types">
    ///     The types of the fish that should trigger this hook when caught.
    /// </param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="types"/> is null.
    /// </exception>
    public CatchFishHook(params int[] types) : base(Complete)
    {
        ArgumentNullException.ThrowIfNull(types);
        Predicate = fish => Match(fish, types);
    }

    private static void Complete(Item fish) => QuestBooksMod.CompleteQuest<TQuest>();
}

public abstract class CatchFishHook<TQuest, TModItem> : CatchFishHook<TQuest>
    where TQuest : Quest
    where TModItem : ModItem
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CatchFishHook{TQuest, TItem}"/> class.
    /// </summary>
    public CatchFishHook() : base(Match<TModItem>) { }
}