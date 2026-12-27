using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0;

[ReinitializeDuringResizeArrays]
public class KillBloodMoonReel : VanillaQuest
{
    static KillBloodMoonReel()
    {
        Enemies = NPCID.Sets.Factory.CreateNamedSet("BloodMoonReelEnemies")
            .Description("Pre-hardmode enemies fished up during a Blood Moon")
            .RegisterBoolSet(
                NPCID.EyeballFlyingFish,
                NPCID.ZombieMerman
            );
    }

    public static readonly bool[] Enemies;

    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => false;

    public class KillBloodMoonReelCheck() : KillNPCHook<KillBloodMoonReel>(static () => Enemies);
}