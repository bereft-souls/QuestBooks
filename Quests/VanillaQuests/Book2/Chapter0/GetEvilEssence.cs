using QuestBooks.Utilities;

namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter0;

[ReinitializeDuringResizeArrays]
public class GetEvilEssence : VanillaQuest
{
    static GetEvilEssence()
    {
        EvilEssences = ItemID.Sets.Factory.CreateNamedSet("EvilEssences")
            .Description("Any hardmode world evil essence")
            .RegisterBoolSet(ItemID.CursedFlame, ItemID.Ichor);
    }

    public static readonly bool[] EvilEssences;

    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => Main.LocalPlayer.HasAnyItem(EvilEssences);
}