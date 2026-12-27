using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter1;

[ReinitializeDuringResizeArrays]
public class CraftClassPotion : VanillaQuest
{
    static CraftClassPotion()
    {
        ClassPotions = ItemID.Sets.Factory.CreateNamedSet("ClassPotions")
            .Description("Drinks that benefit a specific class")
            .RegisterBoolSet(
                ItemID.AmmoReservationPotion,
                ItemID.ArcheryPotion,
                ItemID.ManaRegenerationPotion,
                ItemID.MagicPowerPotion,
                ItemID.SummoningPotion,
                ItemID.Ale
            );
    }

    public static readonly bool[] ClassPotions;

    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => false;

    public class CraftClassPotionCheck() : CraftItemHook<CraftClassPotion>(static () => ClassPotions);
}