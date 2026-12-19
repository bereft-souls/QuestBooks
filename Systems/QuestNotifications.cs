using QuestBooks.QuestLog;
using QuestBooks.QuestLog.DefaultElements;
using QuestBooks.Quests.VanillaQuests;
using System.Linq;

namespace QuestBooks.Systems
{
    /// <summary>
    /// Tracks the "notification" indicators of the active quest log.<br/>
    /// Every element with a <see cref="QuestLogElement.NotificationState"/> gets a notification whenever that state rises (a node unlocking or completing),
    /// and keeps it until the player clicks the element. Notifications roll up to the element's chapter, that chapter's book, and the quest log button in the inventory.<br/>
    /// <br/>
    /// All notifications are cleared when joining a world. The one exception is a brand new player joining a brand new world,
    /// where the info nodes of the first chapter of the first book start with a notification.
    /// </summary>
    public class QuestNotifications : ModSystem
    {
        // How often (in updates) states are re-checked even when no quest has changed,
        // so that elements depending on something other than quest completion are still picked up.
        private const int RefreshInterval = 30;

        /// <summary>
        /// Whether notifications are being tracked. False until the quest progress for the current world and player has finished loading.
        /// </summary>
        public static bool Tracking { get; private set; } = false;

        private static bool pendingBaseline = false;
        private static bool awaitingSync = false;
        private static bool dirty = false;
        private static int refreshTimer = 0;

        // Whether the joining player and the joined world have never been played before.
        internal static bool FreshPlayer { get; set; } = false;
        internal static bool FreshWorld { get; set; } = false;

        /// <summary>
        /// Requests a re-check of every element's notification state on the next update. Called whenever a quest is marked complete or incomplete.
        /// </summary>
        public static void MarkDirty() => dirty = true;

        /// <summary>
        /// Clears every notification in the active quest log.
        /// </summary>
        public static void ClearAll()
        {
            foreach (var element in AllElements())
                element.ResetNotification();
        }

        // Called when the local player enters a world. The baseline is taken once the world's quest progress has arrived.
        internal static void OnEnterWorld()
        {
            Tracking = false;
            pendingBaseline = true;
            awaitingSync = Main.netMode == NetmodeID.MultiplayerClient;
        }

        // Called on multiplayer clients once the server has sent the world's completed quests.
        internal static void OnSyncReceived(bool freshWorld)
        {
            FreshWorld = freshWorld;
            awaitingSync = false;
        }

        public override void ClearWorld()
        {
            Tracking = false;
            pendingBaseline = false;
            awaitingSync = false;
        }

        public override void UpdateUI(GameTime gameTime)
        {
            if (Main.dedServ || !QuestLoader.QuestsLoaded || QuestManager.QuestBooks is null)
                return;

            if (pendingBaseline)
            {
                if (awaitingSync)
                    return;

                TakeBaseline();
                return;
            }

            if (!Tracking)
                return;

            if (!dirty && ++refreshTimer < RefreshInterval)
                return;

            dirty = false;
            refreshTimer = 0;
            Refresh();
        }

        private static void TakeBaseline()
        {
            pendingBaseline = false;
            Tracking = true;
            dirty = false;
            refreshTimer = 0;

            ClearAll();

            if (FreshPlayer && FreshWorld)
                NotifyStartingInfo();

            FreshPlayer = false;
            FreshWorld = false;
        }

        // A brand new player in a brand new world: point them at the info nodes of the very first chapter.
        private static void NotifyStartingInfo()
        {
            var firstChapter = QuestManager.QuestBooks.FirstOrDefault()?.Chapters.FirstOrDefault();
            if (firstChapter is null)
                return;

            foreach (var element in firstChapter.Elements)
            {
                if (element is QuestDisplay display && display.Quest is InfoQuest && display.NotificationState > 0)
                    display.HasNotification = true;
            }
        }

        private static void Refresh()
        {
            var style = QuestLogDrawer.ActiveStyle;

            // Changes made while editing in the designer never notify
            bool designer = style?.UseDesigner ?? false;

            // The element whose info page is open in the log is being looked at, so its own changes
            // (such as an info quest completing by being read) don't need a notification
            var viewed = QuestLogDrawer.DisplayLog ? style?.SelectedElement : null;

            foreach (var element in AllElements())
                element.RefreshNotification(designer || element == viewed);
        }

        private static System.Collections.Generic.IEnumerable<QuestLogElement> AllElements() =>
            QuestManager.QuestBooks?.SelectMany(b => b.Chapters).SelectMany(c => c.Elements) ?? [];
    }
}
