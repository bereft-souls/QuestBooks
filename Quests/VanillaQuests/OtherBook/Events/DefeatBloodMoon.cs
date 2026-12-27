using QuestBooks.Systems;

namespace QuestBooks.Quests.VanillaQuests.OtherBook.Events;

public class DefeatBloodMoon : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class BloodMoonCheck : ModSystem
    {
        private bool cachedBloodMoon = false;

        public override void ClearWorld() => cachedBloodMoon = false;

        public override void PostUpdateTime()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            // Starting another event can also cut this one short.
            if (!Main.bloodMoon && cachedBloodMoon && Main.dayTime)
                QuestBooksMod.CompleteQuest<DefeatBloodMoon>();

            cachedBloodMoon = Main.bloodMoon;
        }
    }
}
