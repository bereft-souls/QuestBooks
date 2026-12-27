using QuestBooks.Systems;

namespace QuestBooks.Quests.VanillaQuests.OtherBook.Events;

public class DefeatSolarEclipse : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class SolarEclipseCheck : ModSystem
    {
        private bool cachedEclipse = false;

        public override void ClearWorld() => cachedEclipse = false;

        public override void PostUpdateTime()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            // Starting another event can also cut this one short.
            if (!Main.eclipse && cachedEclipse && !Main.dayTime)
                QuestBooksMod.CompleteQuest<DefeatSolarEclipse>();

            cachedEclipse = Main.eclipse;
        }
    }
}
