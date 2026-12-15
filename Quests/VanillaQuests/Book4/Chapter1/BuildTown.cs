using Terraria.GameContent;

namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter1;

public class BuildTown : VanillaQuest
{
    public override bool CheckCompletion() => TeleportPylonsSystem.DoesPositionHaveEnoughNPCs(3, Main.LocalPlayer.Center.ToTileCoordinates16());
}