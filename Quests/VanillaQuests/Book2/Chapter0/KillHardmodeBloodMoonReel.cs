using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter0;

[ReinitializeDuringResizeArrays]
public class KillHardmodeBloodMoonReel : VanillaQuest
{
    static KillHardmodeBloodMoonReel()
    {
        Enemies = NPCID.Sets.Factory.CreateNamedSet("HardmodeBloodMoonReelEnemies")
            .Description("Hardmode enemies fished up during a Blood Moon")
            .RegisterBoolSet(
                NPCID.BloodEelHead,
                NPCID.GoblinShark
            );
    }

    public static readonly bool[] Enemies;

    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => false;

    public class KillHardmodeBloodMoonReelCheck() : KillNPCHook<KillHardmodeBloodMoonReel>(static () => Enemies);
}