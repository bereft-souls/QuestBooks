using QuestBooks.Quests.QuestSystems;
using QuestBooks.Systems;
using Terraria.ModLoader.IO;

namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter1;

public class BuyTeleporter : VanillaQuest
{
    public const int Target = 2;

    public int TeleportersBought { get; private set; }

    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => TeleportersBought >= Target;

    public override void SaveProgress(TagCompound tag) => tag[nameof(TeleportersBought)] = TeleportersBought;
    public override void LoadProgress(TagCompound tag) => TeleportersBought = tag.GetInt(nameof(TeleportersBought));

    public class BuyTeleporterCheck() : BuyItemHook(item => Match(item, ItemID.Teleporter), static (_, _) => QuestManager.GetQuest<BuyTeleporter>().TeleportersBought++);
}