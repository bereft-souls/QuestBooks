using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter1;

[ReinitializeDuringResizeArrays]
public class CraftCombatPotion : VanillaQuest
{
    static CraftCombatPotion()
    {
        CombatPotions = ItemID.Sets.Factory.CreateNamedSet("CombatPotions")
            .Description("Potions that boost the player's offense")
            .RegisterBoolSet(
                ItemID.WrathPotion,
                ItemID.RagePotion,
                ItemID.InfernoPotion,
                ItemID.TitanPotion
            );
    }

    public static readonly bool[] CombatPotions;

    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => false;

    public class CraftCombatPotionCheck() : CraftItemHook<CraftCombatPotion>(static () => CombatPotions);
}