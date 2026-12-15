using QuestBooks.Quests.QuestSystems;
using QuestBooks.Systems;
using Terraria.ModLoader.IO;

namespace QuestBooks.Quests.VanillaQuests.Book0.Chapter1;

public class DefeatAllBosses : VanillaQuest
{
    public bool EaterKilled { get; private set; }

    public bool BrainKilled { get; private set; }

    public override bool CheckCompletion() =>
        NPC.downedSlimeKing &&
        NPC.downedBoss1 &&
        EaterKilled &&
        BrainKilled &&
        NPC.downedQueenBee &&
        NPC.downedBoss3 &&
        NPC.downedDeerclops &&
        Main.hardMode &&
        NPC.downedQueenSlime &&
        NPC.downedMechBoss1 &&
        NPC.downedMechBoss2 &&
        NPC.downedMechBoss3 &&
        NPC.downedPlantBoss &&
        NPC.downedGolemBoss &&
        NPC.downedFishron &&
        NPC.downedEmpressOfLight &&
        NPC.downedAncientCultist &&
        NPC.downedMoonlord;

    public override void SaveProgress(TagCompound tag)
    {
        tag[nameof(EaterKilled)] = EaterKilled;
        tag[nameof(BrainKilled)] = BrainKilled;
    }

    public override void LoadProgress(TagCompound tag)
    {
        EaterKilled = tag.GetBool(nameof(EaterKilled));
        BrainKilled = tag.GetBool(nameof(BrainKilled));
    }

    private static bool IsEaterSegment(NPC npc) => npc.type is NPCID.EaterofWorldsHead or NPCID.EaterofWorldsBody or NPCID.EaterofWorldsTail;

    private static bool IsLastEaterSegment(NPC npc)
    {
        if (!IsEaterSegment(npc))
            return false;

        foreach (var other in Main.ActiveNPCs)
        {
            if (other.whoAmI != npc.whoAmI && IsEaterSegment(other))
                return false;
        }

        return true;
    }

    public sealed class KillEaterHook() : KillNPCHook(IsLastEaterSegment, static _ => QuestManager.GetQuest<DefeatAllBosses>().EaterKilled = true);

    public sealed class KillBrainHook() : KillNPCHook(static npc => npc.type == NPCID.BrainofCthulhu, static _ => QuestManager.GetQuest<DefeatAllBosses>().BrainKilled = true);
}