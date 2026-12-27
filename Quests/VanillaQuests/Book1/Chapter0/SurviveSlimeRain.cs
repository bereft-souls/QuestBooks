using QuestBooks.Systems;

namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0;

public class SurviveSlimeRain : VanillaQuest
{
    public override void Load() => On_Main.StopSlimeRain += Check;

    public override bool CheckCompletion() => false;

    private static void Check(On_Main.orig_StopSlimeRain orig, bool announce)
    {
        // This is also called when no slime rain is active, and to clean one up when leaving the world.
        var survived = Main.slimeRain && !Main.gameMenu && Main.netMode != NetmodeID.MultiplayerClient;

        orig(announce);

        if (survived)
            QuestBooksMod.CompleteQuest<SurviveSlimeRain>();
    }
}