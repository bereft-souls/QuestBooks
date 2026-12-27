namespace QuestBooks.Utilities;

public static partial class Utils
{
    /// <summary>
    ///     Determines whether any NPCs in the world satisfy the specified predicate.
    /// </summary>
    /// <param name="predicate">
    ///     The predicate to test NPCs against.
    /// </param>
    /// <returns>
    ///     <see langword="true"/> if any NPCs in the world satisfy the specified predicate; otherwise,
    ///     <see langword="false"/>.
    /// </returns>
    public static bool AnyNPCs(Func<NPC, bool> predicate)
    {
        foreach (var npc in Main.ActiveNPCs)
            if (predicate(npc))
                return true;

        return false;
    }

    /// <summary>
    ///     Determines whether any of the given NPC types are present in the world.
    /// </summary>
    /// <param name="types">
    ///     The NPC types to check for.
    /// </param>
    /// <returns>
    ///     <see langword="true"/> if any of the given NPC types are present in the world; otherwise,
    ///     <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Any of the values in <paramref name="types"/> is negative or zero.
    /// </exception>
    public static bool AnyNPCs(params int[] types)
    {
        foreach (var type in types)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(type);

            if (NPC.AnyNPCs(type))
                return true;
        }

        return false;
    }

    /// <summary>
    ///     Determines whether all of the given NPC types are present in the world.
    /// </summary>
    /// <param name="types">
    ///     The NPC types to check for.
    /// </param>
    /// <returns>
    ///     <see langword="true"/> if all of the given NPC types are present in the world; otherwise,
    ///     <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Any of the values in <paramref name="types"/> is negative or zero.
    /// </exception>
    public static bool AllNPCs(params int[] types)
    {
        foreach (var type in types)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(type);

            if (!NPC.AnyNPCs(type))
                return false;
        }

        return true;
    }

    /// <summary>
    ///     Determines whether a town NPC has moved into a house.
    /// </summary>
    public static bool IsHoused(this NPC npc)
    {
        if (!npc.townNPC || npc.type == NPCID.OldMan || npc.homeless)
            return false;

        // NPCs that were just spawned or rescued aren't flagged as homeless until the game has looked for a room,
        // so make sure that their home has the background wall every valid room needs.
        for (var i = 1; i <= 3; i++)
            if (Main.wallHouse[Framing.GetTileSafely(npc.homeTileX, npc.homeTileY - i).WallType])
                return true;

        return false;
    }

    public static bool AnyHousedNPC(int type) => AnyNPCs(npc => npc.type == type && npc.IsHoused());

    public static bool AllHousedNPCs(params int[] types)
    {
        foreach (var type in types)
            if (!AnyHousedNPC(type))
                return false;

        return true;
    }
}