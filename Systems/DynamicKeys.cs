using System.Collections.Generic;
using System.Text.RegularExpressions;
using Terraria.Localization;

namespace QuestBooks.Systems
{
    /// <summary>
    /// Dynamic keys let text change at runtime based on a registered selector.
    /// Register one with <see cref="QuestBooksMod.RegisterDynamicKey(string, string, Func{int}, string[])"/>, then pass text through <see cref="Apply"/>:
    /// <list type="bullet">
    /// <item><c>[name]</c> becomes the key's active value, e.g. <c>CraftEvilBar_[evil]</c> becomes <c>CraftEvilBar_Crimson</c>.
    /// Use this in localization keys and texture paths.</item>
    /// <item><c>[name:Term]</c> becomes the text at <c>{BaseLocalizationPath}.{ActiveValue}.Term</c>, e.g. <c>[evil:Core]</c> becomes "Crimson Heart".
    /// Use this in localized text.</item>
    /// </list>
    /// Tokens whose name isn't registered are left alone, so chat tags such as <c>[i:WormFood]</c> are unaffected.
    /// </summary>
    public static class DynamicKeys
    {
        private record DynamicKey(string BaseLocalizationPath, Func<int> Selector, string[] Values)
        {
            public string CurrentValue => Values[Selector()];
        }

        private static readonly Dictionary<string, DynamicKey> keys = [];
        private static readonly Regex token = new(@"\[(\w+)(?::(\w+))?\]", RegexOptions.Compiled);

        /// <inheritdoc cref="QuestBooksMod.RegisterDynamicKey(string, string, Func{int}, string[])"/>
        public static void Register(string name, string baseLocalizationPath, Func<int> selector, params string[] values) =>
            keys.Add(name, new(baseLocalizationPath, selector, values));

        /// <summary>
        /// The active value of a registered dynamic key, or <see langword="null"/> if no key has that name.
        /// </summary>
        public static string GetValue(string name) => keys.TryGetValue(name, out var key) ? key.CurrentValue : null;

        /// <summary>
        /// Replaces every <c>[name]</c> token with its key's active value, and every <c>[name:Term]</c> token with that key's term for its active value.
        /// </summary>
        public static string Apply(string text)
        {
            if (text is null || !text.Contains('['))
                return text;

            return token.Replace(text, match =>
            {
                if (!keys.TryGetValue(match.Groups[1].Value, out var key))
                    return match.Value;

                if (!match.Groups[2].Success)
                    return key.CurrentValue;

                return Language.GetTextValue($"{key.BaseLocalizationPath}.{key.CurrentValue}.{match.Groups[2].Value}");
            });
        }

        internal static void Unload() => keys.Clear();
    }
}
