namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter1;

[ReinitializeDuringResizeArrays]
public class GetHerbs : VanillaQuest
{
    static GetHerbs()
    {
        Herbs = ItemID.Sets.Factory.CreateNamedSet("Herbs")
            .Description("Herbs used to brew potions")
            .RegisterBoolSet(
                ItemID.Daybloom,
                ItemID.Moonglow,
                ItemID.Blinkroot,
                ItemID.Deathweed,
                ItemID.Waterleaf,
                ItemID.Fireblossom,
                ItemID.Shiverthorn
            );
    }

    public static readonly bool[] Herbs;

    /// <summary>
    ///     The number of different herbs the player must carry in order to complete the quest.
    /// </summary>
    public const int Target = 3;

    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion()
    {
        var count = 0;

        for (var type = 0; type < Herbs.Length; type++)
            if (Herbs[type] && Main.LocalPlayer.HasItem(type))
                count++;

        return count >= Target;
    }
}