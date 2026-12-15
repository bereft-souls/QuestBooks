using QuestBooks.Utilities;

namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter0;

[ReinitializeDuringResizeArrays]
public class GetHardmodeWingMaterial : VanillaQuest
{
    static GetHardmodeWingMaterial()
    {
        WingMaterials = ItemID.Sets.Factory.CreateNamedSet("HardmodeWingMaterials")
            .Description("Any early hardmode wing crafting material")
            .RegisterBoolSet(
                ItemID.GiantHarpyFeather,
                ItemID.BoneFeather,
                ItemID.FireFeather,
                ItemID.IceFeather
            );
    }

    public static readonly bool[] WingMaterials;

    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => Main.LocalPlayer.HasAnyItem(WingMaterials);
}