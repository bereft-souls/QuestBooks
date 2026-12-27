namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter1;

public class EnterSurfaceMushroom : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => Main.LocalPlayer.ZoneGlowshroom && Main.LocalPlayer.ZoneOverworldHeight;
}