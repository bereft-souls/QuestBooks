using Terraria.GameContent.Achievements;

namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0;

public class FlyKite : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override void Load() => On_AchievementsHelper.HandleSpecialEvent += Check;

    public override bool CheckCompletion() => false;

    private static void Check(On_AchievementsHelper.orig_HandleSpecialEvent orig, Player player, int eventId)
    {
        if (player.whoAmI == Main.myPlayer && eventId == AchievementHelperID.Special.FlyAKiteOnAWindyDay)
            QuestBooksMod.CompleteQuest<FlyKite>();

        orig(player, eventId);
    }
}