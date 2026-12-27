using QuestBooks.Utilities;

namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter2;

[ReinitializeDuringResizeArrays]
public class GetAnyRunningBoots : VanillaQuest
{
    static GetAnyRunningBoots()
    {
        Boots = ItemID.Sets.Factory.CreateNamedSet("Boots")
            .Description("Boots-type accessories")
            .RegisterBoolSet(
                ItemID.SpectreBoots,
                ItemID.FrostsparkBoots,
                ItemID.SailfishBoots,
                ItemID.LavaWaders,
                ItemID.HermesBoots,
                ItemID.FlurryBoots,
                ItemID.LightningBoots,
                ItemID.TerrasparkBoots,
                ItemID.SandBoots,
                ItemID.AmphibianBoots,
                ItemID.FairyBoots,
                ItemID.HellfireTreads
            );
    }

    public static readonly bool[] Boots;

    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => Main.LocalPlayer.HasAnyItem(Boots);
}