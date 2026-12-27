using Terraria.GameContent;

namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter1;

public class BuildTown : VanillaQuest
{
    public override bool CheckCompletion() => AnyPlayer(static player => TeleportPylonsSystem.DoesPositionHaveEnoughNPCs(3, player.Center.ToTileCoordinates16()));
}