using QuestBooks.Systems;
using System.Reflection;
using Terraria.GameInput;

namespace QuestBooks.Controls
{
    // Keeps the quest log and the Recipe Browser window from being open on top of each other.
    // Only loaded when Recipe Browser is enabled.
    internal class RecipeBrowserPlayer : ModPlayer
    {
        private const string QueryKeybind = "RecipeBrowser/QueryHoveredItem";

        // Recipe Browser's UI is internal and has no mod calls for its window, so we have to use reflection
        private static FieldInfo browserInstance = null;
        private static PropertyInfo showBrowser = null;

        private static object Browser => browserInstance?.GetValue(null);
        private static bool BrowserOpen => Browser is not null && showBrowser?.GetValue(Browser) is true;

        public override bool IsLoadingEnabled(Mod mod) => ModLoader.HasMod("RecipeBrowser");

        public override void Load()
        {
            Type browserType = ModLoader.GetMod("RecipeBrowser").Code.GetType("RecipeBrowser.RecipeBrowserUI");
            browserInstance = browserType?.GetField("instance", BindingFlags.Static | BindingFlags.NonPublic);
            showBrowser = browserType?.GetProperty("ShowRecipeBrowser");
        }

        public override void Unload()
        {
            browserInstance = null;
            showBrowser = null;
        }

        // Recipe Browser handles its keybinds in ProcessTriggers, which has always run for every mod by this point
        public override void SetControls()
        {
            if (!PlayerInput.Triggers.JustPressed.KeyStatus[QueryKeybind] || Main.HoverItem.IsAir)
                return;

            // Querying the same item twice closes the browser, in which case we leave the log alone
            if (BrowserOpen)
                QuestLogDrawer.Toggle(false);
        }

        public static void CloseBrowser()
        {
            if (BrowserOpen)
                showBrowser.SetValue(Browser, false);
        }
    }
}
