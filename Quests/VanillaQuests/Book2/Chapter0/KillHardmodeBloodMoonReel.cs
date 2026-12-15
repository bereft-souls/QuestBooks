using QuestBooks.Systems;
using Terraria.DataStructures;

namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter0;

[ReinitializeDuringResizeArrays]
public class KillHardmodeBloodMoonReel : VanillaQuest
{
    static KillHardmodeBloodMoonReel()
    {
        Drops = ItemID.Sets.Factory.CreateNamedSet("HardmodeBloodMoonReelDrops")
            .Description("Items dropped by hardmode Blood Moon fishing enemies")
            .RegisterBoolSet(
                ItemID.DripplerFlail,
                ItemID.SharpTears,
                ItemID.BloodHamaxe
            );

        Enemies = NPCID.Sets.Factory.CreateNamedSet("HardmodeBloodMoonReelEnemies")
            .Description("Hardmode enemies fished up during a Blood Moon")
            .RegisterBoolSet(
                NPCID.BloodEelHead,
                NPCID.GoblinShark
            );
    }

    public static readonly bool[] Drops;

    public static readonly bool[] Enemies;

    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => false;

    public class KillHardmodeBloodMoonReelCheck : GlobalItem
    {
        public override void OnSpawn(Item item, IEntitySource source)
        {
            if (!Drops[item.type] || source is not EntitySource_Loot loot || loot.Entity is not NPC npc || !Enemies[npc.type])
                return;

            QuestBooksMod.MarkComplete<KillHardmodeBloodMoonReel>();
        }
    }
}