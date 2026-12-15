using QuestBooks.Systems;
using Terraria.DataStructures;

namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0;

[ReinitializeDuringResizeArrays]
public class KillBloodMoonReel : VanillaQuest
{
    static KillBloodMoonReel()
    {
        Drops = ItemID.Sets.Factory.CreateNamedSet("BloodMoonReelDrops")
            .Description("Items dropped by pre-hardmode Blood Moon fishing enemies")
            .RegisterBoolSet(
                ItemID.VampireFrogStaff,
                ItemID.BloodRainBow,
                ItemID.BloodFishingRod
            );

        Enemies = NPCID.Sets.Factory.CreateNamedSet("BloodMoonReelEnemies")
            .Description("Pre-hardmode enemies fished up during a Blood Moon")
            .RegisterBoolSet(
                NPCID.EyeballFlyingFish,
                NPCID.ZombieMerman
            );
    }

    public static readonly bool[] Drops;

    public static readonly bool[] Enemies;

    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => false;

    public class KillBloodMoonReelCheck : GlobalItem
    {
        public override void OnSpawn(Item item, IEntitySource source)
        {
            if (!Drops[item.type] || source is not EntitySource_Loot loot || loot.Entity is not NPC npc || !Enemies[npc.type])
                return;

            QuestBooksMod.MarkComplete<KillBloodMoonReel>();
        }
    }
}