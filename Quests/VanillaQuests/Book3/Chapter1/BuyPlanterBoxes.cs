using QuestBooks.Quests.QuestSystems;
using QuestBooks.Systems;
using Terraria.ModLoader.IO;

namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter1;

public class BuyPlanterBoxes : VanillaQuest
{
    /// <summary>
    ///     The number of planter boxes the player must buy in order to complete the quest.
    /// </summary>
    public const int Target = 5;

    /// <summary>
    ///     Gets the number of planter boxes the player has bought.
    /// </summary>
    public int PlantersBought { get; private set; }

    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => PlantersBought >= Target;

    public override void SaveProgress(TagCompound tag) => tag[nameof(PlantersBought)] = PlantersBought;

    public override void LoadProgress(TagCompound tag) => PlantersBought = tag.GetInt(nameof(PlantersBought));

    public class BuyPlanterBoxesCheck() : BuyItemHook(static item => item.createTile == TileID.PlanterBox, static (_, _) => QuestManager.GetQuest<BuyPlanterBoxes>().PlantersBought++);
}