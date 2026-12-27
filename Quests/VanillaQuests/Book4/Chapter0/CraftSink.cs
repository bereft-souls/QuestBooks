using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter0;

[ReinitializeDuringResizeArrays]
public class CraftSink : VanillaQuest
{
    static CraftSink()
    {
        Sinks = ItemID.Sets.Factory.CreateNamedSet("Sinks")
            .Description("All sink furniture items")
            .RegisterBoolSet(
                ItemID.WoodenSink,
                ItemID.EbonwoodSink,
                ItemID.RichMahoganySink,
                ItemID.PearlwoodSink,
                ItemID.ShadewoodSink,
                ItemID.BorealWoodSink,
                ItemID.PalmWoodSink,
                ItemID.AshWoodSink,
                ItemID.CactusSink,
                ItemID.BambooSink,
                ItemID.DynastySink,
                ItemID.LivingWoodSink,
                ItemID.SkywareSink,
                ItemID.MarbleSink,
                ItemID.GraniteSink,
                ItemID.MeteoriteSink,
                ItemID.ObsidianSink,
                ItemID.BoneSink,
                ItemID.FleshSink,
                ItemID.PumpkinSink,
                ItemID.HoneySink,
                ItemID.LihzahrdSink,
                ItemID.MartianSink,
                ItemID.GlassSink,
                ItemID.SpookySink,
                ItemID.BlueDungeonSink,
                ItemID.GreenDungeonSink,
                ItemID.PinkDungeonSink,
                ItemID.MetalSink,
                ItemID.GoldenSink,
                ItemID.SteampunkSink,
                ItemID.FrozenSink,
                ItemID.MushroomSink,
                ItemID.SlimeSink,
                ItemID.CrystalSink,
                ItemID.SpiderSinkSpiderSinkDoesWhateverASpiderSinkDoes,
                ItemID.LesionSink,
                ItemID.SolarSink,
                ItemID.VortexSink,
                ItemID.NebulaSink,
                ItemID.StardustSink,
                ItemID.SandstoneSink,
                ItemID.CoralSink,
                ItemID.BalloonSink
            );
    }

    public static readonly bool[] Sinks;

    public override bool CheckCompletion() => false;

    public class CraftSinkCheck() : CraftItemHook<CraftSink>(static () => Sinks);
}