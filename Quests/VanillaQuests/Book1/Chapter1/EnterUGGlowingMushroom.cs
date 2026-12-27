namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter1;

public class EnterUGGlowingMushroom : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => Main.LocalPlayer.ZoneGlowshroom && (Main.LocalPlayer.ZoneDirtLayerHeight || Main.LocalPlayer.ZoneRockLayerHeight);
}