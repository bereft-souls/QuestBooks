using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter1;

[ReinitializeDuringResizeArrays]
public class CraftUtilityPotion : VanillaQuest
{
    static CraftUtilityPotion()
    {
        UtilityPotions = ItemID.Sets.Factory.CreateNamedSet("UtilityPotions")
            .Description("Potions that help with exploring, mining and building")
            .RegisterBoolSet(
                ItemID.NightOwlPotion,
                ItemID.ShinePotion,
                ItemID.BuilderPotion,
                ItemID.MiningPotion,
                ItemID.ObsidianSkinPotion,
                ItemID.HunterPotion,
                ItemID.TrapsightPotion,
                ItemID.BattlePotion,
                ItemID.CalmingPotion,
                ItemID.BiomeSightPotion
            );
    }

    public static readonly bool[] UtilityPotions;

    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => false;

    public class CraftUtilityPotionCheck() : CraftItemHook<CraftUtilityPotion>(static () => UtilityPotions);
}