using Terraria.GameContent.Achievements;

namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter1;

public class ShimmerTransmute : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override void Load() => On_AchievementsHelper.NotifyProgressionEvent += Check;

    public override bool CheckCompletion() => false;

    private static void Check(On_AchievementsHelper.orig_NotifyProgressionEvent orig, int eventId)
    {
        if (eventId == AchievementHelperID.Events.TransmuteItem)
            QuestBooksMod.CompleteQuest<ShimmerTransmute>();

        orig(eventId);
    }
}