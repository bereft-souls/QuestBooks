using Newtonsoft.Json;
using QuestBooks.QuestLog;
using QuestBooks.QuestLog.DefaultStyles;
using QuestBooks.Quests;
using QuestBooks.Quests.VanillaQuests;
using QuestBooks.Systems;
using QuestBooks.Systems.NetCode;
using QuestBooks.Utilities;
using System.Collections.Generic;
using System.IO;

namespace QuestBooks
{
    public class QuestBooksMod : Mod
    {
        public static Mod Instance { get; private set; } = null;

        public static bool DesignerEnabled { get; internal set; } = false;
        public static Mod DesignerMod { get; private set; } = null;

        public override void Load()
        {
            Instance = this;
            RegisterDefaultDynamicKeys();
        }

        public override void Unload() => DynamicKeys.Unload();

        private static void RegisterDefaultDynamicKeys()
        {
            // "Other" is never active, but holds icons and text that suit any evil
            RegisterDynamicKey("evil", "Mods.QuestBooks.WorldEvil", () => WorldGen.crimson ? 1 : 0, "Corruption", "Crimson", "Other");

            // The world's pre-hardmode ores, picked when it was generated, each named by its default metal
            RegisterDynamicKey("copper", "Mods.QuestBooks.WorldOres.Copper", () => WorldGen.SavedOreTiers.Copper switch
            {
                TileID.Copper => 0,
                TileID.Tin => 1,
                _ => 2
            }, "Copper", "Tin", "Unknown");

            RegisterDynamicKey("iron", "Mods.QuestBooks.WorldOres.Iron", () => WorldGen.SavedOreTiers.Iron switch
            {
                TileID.Iron => 0,
                TileID.Lead => 1,
                _ => 2
            }, "Iron", "Lead", "Unknown");

            RegisterDynamicKey("silver", "Mods.QuestBooks.WorldOres.Silver", () => WorldGen.SavedOreTiers.Silver switch
            {
                TileID.Silver => 0,
                TileID.Tungsten => 1,
                _ => 2
            }, "Silver", "Tungsten", "Unknown");

            RegisterDynamicKey("gold", "Mods.QuestBooks.WorldOres.Gold", () => WorldGen.SavedOreTiers.Gold switch
            {
                TileID.Gold => 0,
                TileID.Platinum => 1,
                _ => 2
            }, "Gold", "Platinum", "Unknown");

            RegisterDynamicKey("hardmodeore1", "Mods.QuestBooks.HardmodeOres.Tier1", () => WorldGen.SavedOreTiers.Cobalt switch
            {
                TileID.Cobalt => 0,
                TileID.Palladium => 1,
                _ => 2
            }, "Cobalt", "Palladium", "Unknown");

            RegisterDynamicKey("hardmodeore2", "Mods.QuestBooks.HardmodeOres.Tier2", () => WorldGen.SavedOreTiers.Mythril switch
            {
                TileID.Mythril => 0,
                TileID.Orichalcum => 1,
                _ => 2
            }, "Mythril", "Orichalcum", "Unknown");

            RegisterDynamicKey("hardmodeore3", "Mods.QuestBooks.HardmodeOres.Tier3", () => WorldGen.SavedOreTiers.Adamantite switch
            {
                TileID.Adamantite => 0,
                TileID.Titanium => 1,
                _ => 2
            }, "Adamantite", "Titanium", "Unknown");
        }

        public override void PostSetupContent()
        {
            // EnableDesigner(this);

            foreach (Mod mod in ModLoader.Mods)
                QuestLoader.LoadQuests(mod);

            VanillaQuestBooks.AddVanillaQuests(this);
        }

        public override void HandlePacket(BinaryReader reader, int whoAmI)
        {
            var packetType = PacketManager.IdToPacket[reader.ReadByte()];
            var packet = (QuestPacket)Activator.CreateInstance(packetType)!;
            packet.HandlePacket(in reader, whoAmI);
        }

        #region API

        /// <summary>
        /// Enables the use of the quest book designer in game.<br/>
        /// You should call this inside of <see cref="ModSystem.PostSetupContent"/>.
        /// </summary>
        public static void EnableDesigner(Mod enablingMod)
        {
            DesignerEnabled = true;
            DesignerMod = enablingMod;
        }

        /// <summary>
        /// Deserializes a custom quest log and adds it to the UI.<br/>
        /// You should call this inside of <see cref="ModSystem.PostSetupContent"/>.
        /// </summary>
        public static void AddQuestLog(string questLogKey, string serializedQuestLog, Mod mod)
        {
            var questLog = JsonConvert.DeserializeObject<List<QuestBook>>(serializedQuestLog, JsonTypeResolverFix.Settings);
            AddQuestLog(questLogKey, questLog, mod);
        }

        /// <summary>
        /// Adds a custom quest log to the UI.<br/>
        /// You should call this inside of <see cref="ModSystem.PostSetupContent"/>.
        /// </summary>
        public static void AddQuestLog(string questLogKey, IList<QuestBook> questLog, Mod mod)
        {
            QuestManager.QuestLogs.Add(questLogKey, questLog);
            QuestManager.QuestLogMods.Add(questLogKey, mod);

            QuestLogDrawer.CoverDrawCalls.Add(questLogKey, BasicQuestLogStyle.DrawDefaultCover);
            QuestLogDrawer.LogTitleRetrievalCalls.Add(questLogKey, BasicQuestLogStyle.RetrieveDefaultLogTitle);
            QuestLogDrawer.LogTitleDrawCalls.Add(questLogKey, BasicQuestLogStyle.DrawDefaultLogTitle);
        }

        /// <summary>
        /// Adds a set of books that should appear in all other quest logs, as opposed to being its own quest log.<br/>
        /// These "global" books can still be disabled via <see cref="DisableQuestLog(string)"/> using <paramref name="questLogKey"/>.<br/>
        /// You should call this inside of <see cref="ModSystem.PostSetupContent"/>.
        /// </summary>
        public static void AddGlobalQuestBooks(string questLogKey, string serializedQuestLog, Mod mod)
        {
            var questBooks = JsonConvert.DeserializeObject<List<QuestBook>>(serializedQuestLog, JsonTypeResolverFix.Settings);
            AddGlobalQuestBooks(questLogKey, questBooks, mod);
        }

        /// <summary>
        /// Adds a set of books that should appear in all other quest logs, as opposed to being its own quest log.<br/>
        /// These "global" books can still be disabled via <see cref="DisableQuestLog(string)"/> using <paramref name="questLogKey"/>.<br/>
        /// You should call this inside of <see cref="ModSystem.PostSetupContent"/>.
        /// </summary>
        public static void AddGlobalQuestBooks(string questLogKey, IList<QuestBook> questBooks, Mod mod)
        {
            QuestManager.GlobalQuestBooks.Add(questLogKey, questBooks);
            QuestManager.QuestLogMods.Add(questLogKey, mod);
        }

        /// <summary>
        /// Represents a draw delegate for the icon on the cover of the default quest log style implementation.
        /// </summary>
        public delegate void CoverDrawDelegate(SpriteBatch spriteBatch, Vector2 drawCenter, float rotation, float scale, float opacity);

        /// <summary>
        /// Allows you to modify the drawing logic for the icon on the cover of the book in the default quest log style.<br/>
        /// <br/>
        /// You should call this inside of <see cref="ModSystem.PostSetupContent"/>, <b>AFTER</b> adding your quest log.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Thrown when attempting to register a draw delegate for a quest log that has not been registered.</exception>
        public static void RegisterCoverDrawDelegate(string questLogKey, CoverDrawDelegate coverDrawDelegate)
        {
            if (!QuestManager.QuestLogs.ContainsKey(questLogKey))
                throw new KeyNotFoundException($"Quest log with key {questLogKey} has not been registered!");

            QuestLogDrawer.CoverDrawCalls[questLogKey] = coverDrawDelegate;
        }

        /// <summary>
        /// Represents a delegate used to retrieve the title for a given quest log.
        /// </summary>
        public delegate string LogTitleRetrievalDelegate(string questLogKey);

        /// <summary>
        /// Allows you to modify how the title of the given quest log is retrieved.<br/>
        /// <br/>
        /// You should call this inside of <see cref="ModSystem.PostSetupContent"/>, <b>AFTER</b> adding your quest log.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Thrown when attempting to register a draw delegate for a quest log that has not been registered.</exception>
        public static void RegisterLogTitle(string questLogKey, LogTitleRetrievalDelegate logTitleRetrievalDelegate)
        {
            if (!QuestManager.QuestLogs.ContainsKey(questLogKey))
                throw new KeyNotFoundException($"Quest log with key {questLogKey} has not been registered!");

            QuestLogDrawer.LogTitleRetrievalCalls[questLogKey] = logTitleRetrievalDelegate;
        }

        /// <summary>
        /// Represents a draw delegate for the title of a quest log when the user is selecting which quest log to interact with.
        /// </summary>
        public delegate void LogTitleDrawDelegate(SpriteBatch spriteBatch, Rectangle drawArea, string title, float opacity, bool hovered, bool selected);

        /// <summary>
        /// Allows you to modify the drawing logic for the name of your quest log when the user is choosing which log to select.<br/>
        /// <br/>
        /// You should call this inside of <see cref="ModSystem.PostSetupContent"/>, <b>AFTER</b> adding your quest log.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Thrown when attempting to register a draw delegate for a quest log that has not been registered.</exception>
        public static void RegisterLogTitleDrawDelegate(string questLogKey, LogTitleDrawDelegate logTitleDrawDelegate)
        {
            if (!QuestManager.QuestLogs.ContainsKey(questLogKey))
                throw new KeyNotFoundException($"Quest log with key {questLogKey} has not been registered!");

            QuestLogDrawer.LogTitleDrawCalls[questLogKey] = logTitleDrawDelegate;
        }

        /// <summary>
        /// Disables another quest log (i.e. for replacing the vanilla log).<br/>
        /// You should call this inside of <see cref="ModSystem.PostSetupContent"/>.
        /// </summary>
        public static void DisableQuestLog(string questLogKey)
        {
            if (!QuestManager.DisabledQuestLogs.Contains(questLogKey))
                QuestManager.DisabledQuestLogs.Add(questLogKey);
        }

        /// <summary>
        /// Adds a custom quest log style to be able to used.<br/>
        /// If <paramref name="exclusive"/> is <see langword="true"/>, the passed in style will be the only one able to be used.<br/>
        /// You should call this inside of <see cref="ModSystem.PostSetupContent"/>.
        /// </summary>
        public static void AddQuestLogStyle(QuestLogStyle questLogStyle, Mod mod, bool exclusive = false)
        {
            if (exclusive)
                QuestLoader.ExclusiveOverrideStyle = questLogStyle;

            QuestLoader.LogStyleRegistry.TryAdd(mod, []);
            QuestLoader.LogStyleRegistry[mod].Add(questLogStyle);
        }

        /// <summary>
        /// Registers a dynamic key: a named choice between several values that localization keys, texture paths and localized text can depend on.<br/>
        /// <br/>
        /// Example: <c>RegisterDynamicKey("evil", "Mods.QuestBooks.WorldEvil", () => WorldGen.crimson ? 1 : 0, "Corruption", "Crimson")</c>.<br/>
        /// <br/>
        /// <c>[name]</c> inside a localization key or texture path is replaced with <c>values[selector()]</c>, e.g. <c>CraftEvilBar_[evil]</c> becomes
        /// <c>CraftEvilBar_Corruption</c> or <c>CraftEvilBar_Crimson</c>.<br/>
        /// <br/>
        /// <c>[name:Term]</c> inside localized text is replaced with the text at <c>{baseLocalizationPath}.{values[selector()]}.Term</c>,
        /// e.g. <c>[evil:Core]</c> reads <c>Mods.QuestBooks.WorldEvil.Corruption.Core</c> or <c>Mods.QuestBooks.WorldEvil.Crimson.Core</c>.<br/>
        /// <br/>
        /// If the active value has no text or texture, the others are tried from last to first, so put the most general value last.<br/>
        /// <br/>
        /// Pass any text through <see cref="DynamicKeys.Apply(string)"/> to replace both kinds of token.
        /// QuestBooks registers <c>evil</c>, <c>copper</c>, <c>iron</c>, <c>silver</c>, <c>gold</c>, <c>hardmodeore1</c>, <c>hardmodeore2</c> and <c>hardmodeore3</c>. You should call this inside of <see cref="Mod.Load"/>.
        /// </summary>
        /// <param name="name">The name used in tokens. Avoid chat tag names such as <c>i</c> or <c>c</c>, which would stop those tags working.</param>
        /// <param name="baseLocalizationPath">Where <c>[name:Term]</c> looks for terms.</param>
        /// <param name="selector">Returns the index into <paramref name="values"/> of the active value.</param>
        /// <param name="values">The values the key can take.</param>
        public static void RegisterDynamicKey(string name, string baseLocalizationPath, Func<int> selector, params string[] values) =>
            DynamicKeys.Register(name, baseLocalizationPath, selector, values);

        /// <summary>
        /// The active value of a registered dynamic key, or <see langword="null"/> if no key has that name.
        /// </summary>
        public static string GetDynamicKeyValue(string name) => DynamicKeys.GetValue(name);

        public static Quest GetQuest(string questName) => QuestManager.GetQuest(questName);
        public static TQuest GetQuest<TQuest>() where TQuest : Quest => QuestManager.GetQuest<TQuest>();

        public static bool TryGetQuest(string questName, out Quest result) => QuestManager.TryGetQuest(questName, out result);
        public static bool TryGetQuest<TQuest>(out TQuest result) where TQuest : Quest => QuestManager.TryGetQuest(out result);

        public static void CompleteQuest<TQuest>() where TQuest : Quest => CompleteQuest(GetQuest<TQuest>());
        public static void CompleteQuest(string questName) => CompleteQuest(GetQuest(questName));
        public static void CompleteQuest(Quest quest) => QuestManager.CompleteQuest(quest);

        public static void MarkComplete<TQuest>() where TQuest : Quest => MarkComplete(GetQuest<TQuest>());
        public static void MarkComplete(string questName) => MarkComplete(GetQuest(questName));
        public static void MarkComplete(Quest quest) => QuestManager.MarkComplete(quest);

        public static void MarkIncomplete<TQuest>() where TQuest : Quest => MarkIncomplete(GetQuest<TQuest>());
        public static void MarkIncomplete(string questName) => MarkIncomplete(GetQuest(questName));
        public static void MarkIncomplete(Quest quest) => QuestManager.MarkIncomplete(quest);

        public override object Call(params object[] args)
        {
            static object Void(Action action)
            {
                action();
                return null;
            }

            return ((string)args[0]).ToLower() switch
            {
                "getquest" => DynamicDict.Wrap(GetQuest(args[1] as string)),
                "trygetquest" => (TryGetQuest(args[1] as string, out var quest), quest is null ? null : DynamicDict.Wrap(quest)),
                "completequest" => Void(() => CompleteQuest(args[1] as string)),
                "markcomplete" => Void(() => MarkComplete(args[1] as string)),
                "markincomplete" => Void(() => MarkIncomplete(args[1] as string)),
                "cast" => (args[1] as DynamicDict).Target,
                "registerdynamickey" => Void(() => RegisterDynamicKey(args[1] as string, args[2] as string, (Func<int>)args[3], (string[])args[4])),
                "getdynamickeyvalue" => GetDynamicKeyValue(args[1] as string),
                _ => new ArgumentOutOfRangeException(nameof(args), "Arguments provided not implemented by QuestBooks mod call!")
            };
        }

        #endregion
    }
}
