using QuestBooks.Utilities;

namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter1;

[ReinitializeDuringResizeArrays]
public class GetDungeonDrop : VanillaQuest
{
    static GetDungeonDrop()
    {
        DungeonDrops = ItemID.Sets.Factory.CreateNamedSet("DungeonDrops")
            .Description("Rare items dropped by post-Plantera dungeon enemies")
            .RegisterBoolSet(
                ItemID.PaladinsHammer,
                ItemID.PaladinsShield,
                ItemID.BlackBelt,
                ItemID.Tabi,
                ItemID.RifleScope,
                ItemID.SniperRifle,
                ItemID.SWATHelmet,
                ItemID.TacticalShotgun,
                ItemID.RocketLauncher,
                ItemID.SpectreStaff,
                ItemID.InfernoFork,
                ItemID.ShadowbeamStaff,
                ItemID.WispinaBottle,
                ItemID.MagnetSphere,
                ItemID.Keybrand,
                ItemID.MaceWhip,
                ItemID.ShadowJoustingLance
            );
    }

    public override QuestType QuestType => QuestType.Player;

    public static readonly bool[] DungeonDrops;

    public override bool CheckCompletion() => Main.LocalPlayer.HasAnyItem(DungeonDrops);
}