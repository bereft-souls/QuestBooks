using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter1;

[ReinitializeDuringResizeArrays]
public class CraftDefensivePotion : VanillaQuest
{
    static CraftDefensivePotion()
    {
        DefensivePotions = ItemID.Sets.Factory.CreateNamedSet("DefensivePotions")
            .Description("Potions that help the player survive")
            .RegisterBoolSet(
                ItemID.IronskinPotion,
                ItemID.RegenerationPotion,
                ItemID.EndurancePotion,
                ItemID.LifeforcePotion,
                ItemID.HeartreachPotion,
                ItemID.WarmthPotion,
                ItemID.ThornsPotion
            );
    }

    public static readonly bool[] DefensivePotions;

    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => false;

    public class CraftDefensivePotionCheck() : CraftItemHook<CraftDefensivePotion>(static () => DefensivePotions);
}