using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter1;

[ReinitializeDuringResizeArrays]
public class CraftFishingPotion : VanillaQuest
{
    static CraftFishingPotion()
    {
        FishingPotions = ItemID.Sets.Factory.CreateNamedSet("FishingPotions")
            .Description("Potions that help with fishing")
            .RegisterBoolSet(
                ItemID.FishingPotion,
                ItemID.CratePotion,
                ItemID.SonarPotion
            );
    }

    public static readonly bool[] FishingPotions;

    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => false;

    public class CraftFishingPotionCheck() : CraftItemHook<CraftFishingPotion>(static () => FishingPotions);
}