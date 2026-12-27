using MonoMod.Utils;
using Newtonsoft.Json;
using QuestBooks.QuestLog;
using QuestBooks.Quests;
using QuestBooks.Quests.VanillaQuests;
using QuestBooks.Utilities;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Terraria.ModLoader.Core;
using Terraria.ModLoader.IO;

namespace QuestBooks.Systems
{
    internal class QuestLoader : ModSystem
    {
        private const string TagKey = "QuestBooks:CompletedQuests";
        private const string VisitedKey = "QuestBooks:Visited";

        // Whether the loaded world has been played before (saved once a session in it has started).
        private static bool worldVisited = false;

        /// <summary>
        /// Whether the loaded world had never been played before this session. Sent to multiplayer clients with the world's completed quests.
        /// </summary>
        internal static bool FreshWorld { get; private set; } = false;

        // We use a separate dictionary for loading and accessing to
        // improve performance and ensure that quests are not modified post-setup.
        private static readonly HashSet<Assembly> checkedAssemblies = [];
        internal static readonly Dictionary<Type, string> loadingQuests = [];

        /// <summary>
        /// Whether or not the quest completion status' have been loaded for a selected world/character.
        /// </summary>
        public static bool QuestsLoaded { get; private set; } = false;

        public static Dictionary<Type, Mod> QuestMods { get; } = [];
        public static FrozenDictionary<Type, string> QuestKeys { get; internal set; }

        public static QuestLogStyle ExclusiveOverrideStyle { get; internal set; } = null;
        public static Dictionary<Mod, List<QuestLogStyle>> LogStyleRegistry { get; } = [];

        internal static void LoadQuests(Mod mod)
        {
            var loadingAssembly = mod.Code;

            if (checkedAssemblies.Contains(loadingAssembly))
                return;

            checkedAssemblies.Add(loadingAssembly);
            var types = AssemblyManager.GetLoadableTypes(loadingAssembly);

            QuestManager.AvailableQuestBookTypes.AddRange(types.Where(t => !t.IsAbstract && t.IsAssignableTo(typeof(QuestBook))).OrderBy(t => t.Name));
            QuestManager.AvailableQuestLineTypes.AddRange(types.Where(t => !t.IsAbstract && t.IsAssignableTo(typeof(QuestChapter))).OrderBy(t => t.Name));

            QuestManager.AvailableQuestElementTypes.AddRange(types.Where(t => !t.IsAbstract && t.IsAssignableTo(typeof(QuestLogElement)))
                .Select(t => new KeyValuePair<Type, QuestLogElement>(t, (QuestLogElement)Activator.CreateInstance(t)))
                .Select(kvp => { kvp.Value.TemplateInstance = true; return kvp; })
                .OrderBy(kvp => kvp.Key.Name)
                .ToDictionary());

            // "Quest" objects are registered via ModType functionality and do not need manual registering here.
        }

        // Mods should load their quest logs in PostSetupContent().
        // Following that, we freeze the dictionary and reset the loading.
        public override void PostAddRecipes()
        {
            QuestKeys = loadingQuests.ToFrozenDictionary();
            loadingQuests.Clear();
            checkedAssemblies.Clear();

            //if (QuestManager.QuestBooks.Count == 0)
            //    VanillaQuests.AddVanillaQuests();

            QuestLogDrawer.QuestLogStyles = LogStyleRegistry
                .SelectMany(kvp => kvp.Value)
                .Select(q => new KeyValuePair<string, QuestLogStyle>(q.Key, q))
                .ToDictionary();
        }

        public override void PostSetupRecipes()
        {
            QuestManager.SelectQuestLog(QuestManager.AvailableQuestLogs.First().Key);
            QuestLogDrawer.SelectLogStyle(ExclusiveOverrideStyle ?? QuestLogDrawer.QuestLogStyles.First().Value);
        }

        #region Quest Loading

        public override void LoadWorldData(TagCompound tag)
        {
            // A world counts as new until a session has been played in it.
            // Worlds saved before this flag existed count as played if they have any completed quests.
            bool hasCompletedQuests = tag.TryGet(TagKey, out string[] savedQuests) && savedQuests.Length > 0;
            worldVisited = tag.GetBool(VisitedKey) || hasCompletedQuests;
            FreshWorld = !worldVisited;
            QuestNotifications.FreshWorld = FreshWorld;
            worldVisited = true;

            // Attempt to fetch completed quest data from world.
            // If it does not exist, leave all quests as incomplete.
            if (tag.TryGet(TagKey, out string[] quests))
            {
                LoadCompletedQuests(quests, out var unloaded);

                foreach (string quest in unloaded)
                    QuestManager.UnloadedCompletedWorldQuests.Add(quest);
            }

            foreach (var quest in QuestManager.WorldQuests.Values)
                quest.LoadProgress(tag);

            // Immediately mark any quests that should have previously been completed
            foreach (var quest in QuestManager.IncompleteWorldQuests.Select(QuestManager.GetQuest).ToArray())
            {
                if (quest.CheckCompletion())
                    QuestManager.MarkComplete(quest);
            }

            QuestLogDrawer.ActiveStyle.LoadWorldData(tag);
        }

        public partial class PlayerQuestLoader : ModPlayer
        {
            // Cache the tag compound as we only want to read it for the actual player
            // entering the world.
            private TagCompound tagCompound = new();

            public override void LoadData(TagCompound tag) => tagCompound = tag;

            public override void OnEnterWorld()
            {
                // A player that has never completed a quest is brand new: joining a world
                // completes the first quests straight away, so any played character has some.
                QuestNotifications.FreshPlayer = !((tagCompound?.TryGet(TagKey, out string[] savedQuests) ?? false) && savedQuests.Length > 0);

                // Attempt to fetch completed quest data from player.
                // If it does not exist, leave all player quests as incomplete.
                if (tagCompound?.TryGet(TagKey, out string[] quests) ?? false)
                {
                    LoadCompletedQuests(quests, out var unloaded);

                    foreach (string quest in unloaded)
                        QuestManager.UnloadedCompletedPlayerQuests.Add(quest);
                }

                foreach (var quest in QuestManager.PlayerQuests.Values)
                    quest.LoadProgress(tagCompound);

                foreach (var quest in QuestManager.IncompletePlayerQuests.Select(QuestManager.GetQuest).ToArray())
                {
                    if (quest.CheckCompletion())
                        QuestManager.MarkComplete(quest);
                }

                QuestLogDrawer.ActiveStyle.LoadPlayerData(tagCompound);

                // Covers worlds without any saved quest data, where LoadWorldData is not called
                worldVisited = true;
                QuestsLoaded = true;
            }
        }

        #endregion

        #region Quest Saving

        public override void ClearWorld()
        {
            QuestsLoaded = false;

            // LoadWorldData is not called for worlds without saved quest data, so they start out new
            worldVisited = false;
            FreshWorld = true;
            QuestNotifications.FreshWorld = true;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            var worldQuests = QuestManager.CompletedWorldQuests?.Concat(QuestManager.UnloadedCompletedWorldQuests) ?? QuestManager.UnloadedCompletedWorldQuests;
            tag[TagKey] = worldQuests.ToArray();

            // Only a world that has actually been loaded for play is "visited": the save right after world generation comes before any session.
            if (worldVisited)
                tag[VisitedKey] = true;

            foreach (var quest in QuestManager.WorldQuests?.Values ?? [])
                quest.SaveProgress(tag);

            QuestLogDrawer.ActiveStyle.SaveWorldData(tag);
        }

        public partial class PlayerQuestLoader : ModPlayer
        {
            public override void SaveData(TagCompound tag)
            {
                // Players are also saved from the menu (e.g. when renaming), where no quests are active.
                // Write back what was loaded so that their progress isn't wiped.
                if (!QuestsLoaded || QuestManager.PlayerQuests is null)
                {
                    foreach (var (key, value) in tagCompound)
                        tag[key] = value;

                    return;
                }

                var playerQuests = QuestManager.CompletedPlayerQuests?.Concat(QuestManager.UnloadedCompletedPlayerQuests) ?? QuestManager.UnloadedCompletedPlayerQuests;
                tag[TagKey] = playerQuests.ToArray();

                foreach (var quest in QuestManager.PlayerQuests.Values)
                    quest.SaveProgress(tag);

                QuestLogDrawer.ActiveStyle.SavePlayerData(tag);
            }
        }

        #endregion

        // This is the first loading related method called on world entry.
        // We use it to reset which quests are considered "complete".
        public override void OnWorldLoad()
        {
            QuestManager.ResetActiveQuests();

            // OnEnterWorld never runs on a dedicated server, so its quests are ready from here.
            if (Main.dedServ)
            {
                worldVisited = true;
                QuestsLoaded = true;
            }
        }

        public override void OnWorldUnload() => QuestManager.UnloadActiveQuests();

        public static void LoadCompletedQuests(IEnumerable<string> completedQuests, out IEnumerable<string> unloadedQuests)
        {
            List<string> unloaded = [];

            foreach (string key in completedQuests)
            {
                if (QuestManager.TryGetQuest(key, out var quest))
                    QuestManager.MarkComplete(quest);

                else
                    unloaded.Add(key);
            }

            unloadedQuests = unloaded;
        }

        public static void SaveQuestLog(IList<QuestBook> questLog, string filePath)
        {
            string serialized = JsonConvert.SerializeObject(questLog, Formatting.None, JsonTypeResolverFix.Settings);
            File.WriteAllText(filePath, serialized);
        }

        public static List<QuestBook> LoadQuestLog(string filePath)
        {
            string serialized = File.ReadAllText(filePath);

            try
            {
                List<QuestBook> book = JsonConvert.DeserializeObject<List<QuestBook>>(serialized, JsonTypeResolverFix.Settings);
                return book;
            }
            catch
            {
                return null;
            }
        }
    }
}
