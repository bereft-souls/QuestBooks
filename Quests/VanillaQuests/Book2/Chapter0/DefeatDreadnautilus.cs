using QuestBooks.Systems;

namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter0;

public class DefeatDreadnautilus : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class DreadnautilusCheck : GlobalNPC
    {
        public override void OnKill(NPC npc)
        {
            if (npc.type != NPCID.BloodNautilus)
                return;

            QuestBooksMod.CompleteQuest<DefeatDreadnautilus>();
        }
    }
}
