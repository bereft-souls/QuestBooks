using QuestBooks.Systems;
using Terraria.GameContent.Achievements;

namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter1;

public class KillWithMinecart : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override void Load() => On_AchievementsHelper.HandleSpecialEvent += Check;

    public override bool CheckCompletion() => false;

    private static void Check(On_AchievementsHelper.orig_HandleSpecialEvent orig, Player player, int eventId)
    {
        if (player.whoAmI == Main.myPlayer && eventId == AchievementHelperID.Special.Roadkill)
            QuestBooksMod.CompleteQuest<KillWithMinecart>();

        orig(player, eventId);
    }
}