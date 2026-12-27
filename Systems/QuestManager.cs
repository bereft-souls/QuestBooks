using MonoMod.Utils;
using QuestBooks.QuestLog;
using QuestBooks.Quests;
using QuestBooks.Systems.NetCode;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace QuestBooks.Systems
{
    public static class QuestManager
    {
        // These are only string values so that the quests don't have a chance to end
        // up being duplicated by user-error. We only want one loaded copy of each quest.
        public static FrozenDictionary<string, Quest> ActiveQuests { get; internal set; } = null;
        public static string[] CompletedQuests { get; internal set; } = null;
        public static string[] IncompleteQuests { get; internal set; } = null;

        public static FrozenDictionary<string, Quest> WorldQuests { get; internal set; } = null;
        public static string[] CompletedWorldQuests { get; internal set; } = null;
        public static string[] IncompleteWorldQuests { get; internal set; } = null;

        public static FrozenDictionary<string, Quest> PlayerQuests { get; internal set; } = null;
        public static string[] CompletedPlayerQuests { get; internal set; } = null;
        public static string[] IncompletePlayerQuests { get; internal set; } = null;

        // Used to remember quests that were previously completed but now unloaded
        public static HashSet<string> UnloadedCompletedWorldQuests { get; internal set; } = [];
        public static HashSet<string> UnloadedCompletedPlayerQuests { get; internal set; } = [];

        public static IList<QuestBook> QuestBooks { get; internal set; } = null;
        public static Dictionary<string, IList<QuestBook>> QuestLogs { get; } = [];
        public static Dictionary<string, IList<QuestBook>> GlobalQuestBooks { get; } = [];
        public static Dictionary<string, Mod> QuestLogMods { get; } = [];
        public static string ActiveQuestLog { get; internal set; } = null;

        public static IEnumerable<KeyValuePair<string, IList<QuestBook>>> AvailableQuestLogs { get => QuestLogs.Where(kvp => !DisabledQuestLogs.Contains(kvp.Key)); }
        public static List<string> DisabledQuestLogs { get; } = [];

        // These are registered on load
        public static List<Type> AvailableQuestBookTypes { get; internal set; } = [];
        public static List<Type> AvailableQuestLineTypes { get; internal set; } = [];
        public static Dictionary<Type, QuestLogElement> AvailableQuestElementTypes { get; internal set; } = [];

        private static readonly PropertyInfo modProperty = typeof(Quest).GetProperty("Mod", BindingFlags.Instance | BindingFlags.Public)!;

        // Reset "completed" quests
        public static void ResetActiveQuests()
        {
            Dictionary<string, Quest> newActiveQuests = [];
            Dictionary<string, Quest> newWorldQuests = [];
            Dictionary<string, Quest> newPlayerQuests = [];

            foreach (var kvp in QuestLoader.QuestKeys)
            {
                var quest = (Quest)Activator.CreateInstance(kvp.Key);
                modProperty.SetValue(quest, QuestLoader.QuestMods[kvp.Key]);
                newActiveQuests.Add(kvp.Value, quest);

                if (quest.QuestType == QuestType.World)
                    newWorldQuests.Add(kvp.Value, quest);

                else if (!Main.dedServ)
                    newPlayerQuests.Add(kvp.Value, quest);
            }

            ActiveQuests = newActiveQuests.ToFrozenDictionary();
            IncompleteQuests = [.. ActiveQuests.Keys];
            CompletedQuests = [];

            WorldQuests = newWorldQuests.ToFrozenDictionary();
            IncompleteWorldQuests = [.. WorldQuests.Keys];
            CompletedWorldQuests = [];

            PlayerQuests = newPlayerQuests.ToFrozenDictionary();
            IncompletePlayerQuests = [.. PlayerQuests.Keys];
            CompletedPlayerQuests = [];
        }

        public static void UnloadActiveQuests()
        {
            ActiveQuests = null;
            CompletedQuests = null;
            IncompleteQuests = null;

            WorldQuests = null;
            CompletedWorldQuests = null;
            IncompleteWorldQuests = null;

            PlayerQuests = null;
            CompletedPlayerQuests = null;
            IncompletePlayerQuests = null;

            UnloadedCompletedPlayerQuests.Clear();
            UnloadedCompletedWorldQuests.Clear();
        }

        public static void SelectQuestLog(string questLog)
        {
            ActiveQuestLog = questLog;

            var globalBooks = GlobalQuestBooks.Where(kvp => !DisabledQuestLogs.Contains(kvp.Key)).Select(kvp => kvp.Value);
            var newLog = QuestLogs[questLog].Concat(globalBooks.SelectMany(l => l));

            QuestBooks = [.. newLog];
            QuestLogDrawer.ActiveStyle?.SelectQuestLog(questLog);
        }

        /// <summary>
        /// Swaps a quest book in the active quest log for a new instance, and redirects every element's reference to the old instance.<br/>
        /// Use this instead of assigning into <see cref="QuestBooks"/> directly, so that the old instance is not left referenced and saved as a duplicate.
        /// </summary>
        public static void ReplaceBook(QuestBook oldBook, QuestBook newBook)
        {
            int index = QuestBooks.IndexOf(oldBook);
            if (index < 0)
                return;

            QuestBooks[index] = newBook;
            foreach (var element in QuestBooks.SelectMany(b => b.Chapters).SelectMany(c => c.Elements))
                element.OnBookReplaced(oldBook, newBook);
        }

        /// <summary>
        /// Swaps a chapter of a quest book for a new instance, and redirects every element's reference to the old instance.<br/>
        /// Use this instead of assigning into <see cref="QuestBook.Chapters"/> directly, so that the old instance is not left referenced and saved as a duplicate.
        /// </summary>
        public static void ReplaceChapter(QuestBook book, QuestChapter oldChapter, QuestChapter newChapter)
        {
            int index = book.Chapters.IndexOf(oldChapter);
            if (index < 0)
                return;

            book.Chapters[index] = newChapter;
            foreach (var element in QuestBooks.SelectMany(b => b.Chapters).SelectMany(c => c.Elements))
                element.OnChapterReplaced(oldChapter, newChapter);
        }

        /// <summary>
        /// Removes a quest book from the active quest log, and lets every remaining element drop its references to it.<br/>
        /// Returns an action that restores those references if the removal is undone (re-adding the book is left to the caller), or <see langword="null"/> if the book was not in the log.
        /// </summary>
        public static Action RemoveBook(QuestBook book)
        {
            if (!QuestBooks.Remove(book))
                return null;

            var restores = QuestBooks.SelectMany(b => b.Chapters).SelectMany(c => c.Elements).Select(e => e.OnBookRemoved(book)).Where(a => a is not null).ToList();
            return () => restores.ForEach(restore => restore());
        }

        /// <summary>
        /// Removes a chapter from a quest book, and lets every remaining element drop its references to it.<br/>
        /// Returns an action that restores those references if the removal is undone (re-adding the chapter is left to the caller), or <see langword="null"/> if the chapter was not in the book.
        /// </summary>
        public static Action RemoveChapter(QuestBook book, QuestChapter chapter)
        {
            if (!book.Chapters.Remove(chapter))
                return null;

            var restores = QuestBooks.SelectMany(b => b.Chapters).SelectMany(c => c.Elements).Select(e => e.OnChapterRemoved(book, chapter)).Where(a => a is not null).ToList();
            return () => restores.ForEach(restore => restore());
        }

        internal static Quest GetQuest(string questName) => ActiveQuests[questName];
        internal static TQuest GetQuest<TQuest>() where TQuest : Quest => (TQuest)GetQuest(QuestLoader.QuestKeys[typeof(TQuest)]);

        internal static bool TryGetQuest(string questName, out Quest result)
        {
            if (ActiveQuests?.TryGetValue(questName, out result) ?? false)
                return true;

            result = null;
            return false;
        }
        internal static bool TryGetQuest<TQuest>(out TQuest result) where TQuest : Quest
        {
            if ((QuestLoader.QuestKeys?.TryGetValue(typeof(TQuest), out var questName) ?? false) && TryGetQuest(questName, out var questResult))
            {
                result = (TQuest)questResult;
                return true;
            }

            result = null;
            return false;
        }

        internal static void CompleteQuest(Quest quest)
        {
            if (quest.Completed || !CanTrack(quest))
                return;

            // Sync world quests across server and client.
            // If the receiver has already completed the quest, this packet will be ignored.
            if (quest.QuestType == QuestType.World && Main.netMode != NetmodeID.SinglePlayer)
                QuestPacket.Send<QuestCompletionPacket>(packet => packet.WriteNullTerminatedString(quest.Key));

            quest.OnCompletion();
            MarkComplete(quest);
        }

        // Player quests belong to the clients. A server completing one would hand it to every player that joins.
        private static bool CanTrack(Quest quest) => !Main.dedServ || quest.QuestType == QuestType.World;

        internal static void MarkComplete(Quest quest)
        {
            // This is not redundant because MarkComplete() can be called separately
            // from CompleteQuest().
            if (quest.Completed || !CanTrack(quest))
                return;

            var newIncomplete = new List<string>(IncompleteQuests);
            var newComplete = new List<string>(CompletedQuests);

            newIncomplete.Remove(quest.Key);
            newComplete.Add(quest.Key);

            IncompleteQuests = [.. newIncomplete];
            CompletedQuests = [.. newComplete];

            if (quest.QuestType == QuestType.World)
            {
                var newWorldIncomplete = new List<string>(IncompleteWorldQuests);
                var newWorldComplete = new List<string>(CompletedWorldQuests);

                newWorldIncomplete.Remove(quest.Key);
                newWorldComplete.Add(quest.Key);

                IncompleteWorldQuests = [.. newWorldIncomplete];
                CompletedWorldQuests = [.. newWorldComplete];
            }

            else
            {
                var newPlayerIncomplete = new List<string>(IncompletePlayerQuests);
                var newPlayerComplete = new List<string>(CompletedPlayerQuests);

                newPlayerIncomplete.Remove(quest.Key);
                newPlayerComplete.Add(quest.Key);

                IncompletePlayerQuests = [.. newPlayerIncomplete];
                CompletedPlayerQuests = [.. newPlayerComplete];
            }

            quest.Completed = true;
            quest.MarkAsComplete();
            QuestNotifications.MarkDirty();
        }

        internal static void MarkIncomplete(Quest quest)
        {
            if (!quest.Completed)
                return;

            var newIncomplete = new List<string>(IncompleteQuests);
            var newComplete = new List<string>(CompletedQuests);

            newIncomplete.Add(quest.Key);
            newComplete.Remove(quest.Key);

            IncompleteQuests = [.. newIncomplete];
            CompletedQuests = [.. newComplete];

            if (quest.QuestType == QuestType.World)
            {
                var newWorldIncomplete = new List<string>(IncompleteWorldQuests);
                var newWorldComplete = new List<string>(CompletedWorldQuests);

                newWorldIncomplete.Add(quest.Key);
                newWorldComplete.Remove(quest.Key);

                IncompleteWorldQuests = [.. newWorldIncomplete];
                CompletedWorldQuests = [.. newWorldComplete];
            }

            else
            {
                var newPlayerIncomplete = new List<string>(IncompletePlayerQuests);
                var newPlayerComplete = new List<string>(CompletedPlayerQuests);

                newPlayerIncomplete.Add(quest.Key);
                newPlayerComplete.Remove(quest.Key);

                IncompletePlayerQuests = [.. newPlayerIncomplete];
                CompletedPlayerQuests = [.. newPlayerComplete];
            }

            quest.Completed = false;
            QuestNotifications.MarkDirty();
        }
    }
}
