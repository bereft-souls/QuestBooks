using QuestBooks.Quests.QuestSystems;
using QuestBooks.Systems;
using Terraria.ModLoader.IO;

namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0;

public class PlantAcorns : VanillaQuest
{
    private const string Tag = "PlantedAcornsCount";

    /// <summary>
    ///     The number of acorns the player must plant in order to complete the quest.
    /// </summary>
    public const int AcornsTarget = 100;

    /// <summary>
    ///     Gets the number of acorns the player has planted.
    /// </summary>
    public int AcornsPlanted { get; private set; }

    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => AcornsPlanted >= AcornsTarget;

    public override void SaveProgress(TagCompound tag) => tag[Tag] = AcornsPlanted;

    public override void LoadProgress(TagCompound tag) => AcornsPlanted = tag.GetInt(Tag);

    public sealed class PlantAcornsCheck() : PlaceTileHook(static (_, _, _, item) => item?.type == ItemID.Acorn, static (_, _, _, _) => QuestManager.GetQuest<PlantAcorns>().AcornsPlanted++);
}