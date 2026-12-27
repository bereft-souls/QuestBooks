using QuestBooks.Systems;

namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter1;

public class ShimmerPhase : VanillaQuest
{
    /// <summary>
    ///     The amount of tiles the player must phase through while shimmering in order to complete the
    ///     quest.
    /// </summary>
    public const int Target = 200;

    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => false;

    public sealed class ShimmerPhaseCheck : ModPlayer
    {
        private int? start;

        public override void OnEnterWorld() => start = null;

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;

            if (!Player.shimmering)
            {
                start = null;
                return;
            }

            var depth = Player.Center.ToTileCoordinates().Y;
            start ??= depth;

            if (Math.Abs(depth - start.Value) >= Target)
                QuestBooksMod.CompleteQuest<ShimmerPhase>();
        }
    }
}