namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0;

public class EnterLivingTree : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => Main.LocalPlayer.InModBiome<LivingTreeBiome>();

    public sealed class LivingTreeBiome : ModBiome
    {
        // Only naturally generated Living Trees have this wall inside of them.
        public override bool IsBiomeActive(Player player) => Framing.GetTileSafely(player.Center.ToTileCoordinates()).WallType == WallID.LivingWoodUnsafe;
    }
}