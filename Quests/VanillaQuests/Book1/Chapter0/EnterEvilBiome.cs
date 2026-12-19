namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0;

public class EnterEvilBiome : VanillaQuest
{
    // Completes in the world's own evil biome; its text names that biome through [evil:Biome].
    public override bool CheckCompletion() => Main.LocalPlayer.ZoneCorrupt || Main.LocalPlayer.ZoneCrimson;
}