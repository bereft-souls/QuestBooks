using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter1;

[ReinitializeDuringResizeArrays]
public class CraftMovementPotion : VanillaQuest
{
    static CraftMovementPotion()
    {
        MovementPotions = ItemID.Sets.Factory.CreateNamedSet("MovementPotions")
            .Description("Potions that improve the player's movement")
            .RegisterBoolSet(
                ItemID.SwiftnessPotion,
                ItemID.FeatherfallPotion,
                ItemID.GravitationPotion,
                ItemID.WaterWalkingPotion,
                ItemID.FlipperPotion
            );
    }

    public static readonly bool[] MovementPotions;

    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => false;

    public class CraftMovementPotionCheck() : CraftItemHook<CraftMovementPotion>(static () => MovementPotions);
}