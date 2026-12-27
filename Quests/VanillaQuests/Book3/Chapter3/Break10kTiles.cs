using QuestBooks.Quests.QuestSystems;
using Terraria.ModLoader.IO;

namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter3;

public class Break10kTiles : VanillaQuest
{
    /// <summary>
    ///     The amount of tiles the player must break in order to complete the quest.
    /// </summary>
    public const int TargetTiles = 10000;

    public int TilesBroken { get; private set; }

    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => TilesBroken >= TargetTiles;

    public override void SaveProgress(TagCompound tag) => tag[nameof(TilesBroken)] = TilesBroken;
    public override void LoadProgress(TagCompound tag) => TilesBroken = tag.GetInt(nameof(TilesBroken));

    public sealed class KillAnyTileCheck() : KillTileHook((_, _, _) =>
    {
        if (QuestBooksMod.TryGetQuest<Break10kTiles>(out var quest))
            quest.TilesBroken++;
    });
}