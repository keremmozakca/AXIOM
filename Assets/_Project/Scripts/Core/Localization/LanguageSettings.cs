// LANGUAGE SETTINGS — the player's language and the way to a text in it. One asset, used by every LocalizedText.
// The choice is saved in PlayerPrefs. Before the player has chosen, a German system starts in German and any other in English.
// Select raises Changed, and every text on the screen writes itself again, also in the middle of the game.
using System;
using System.Globalization;
using UnityEngine;

namespace Axiom.Core
{
    // A value inside another text that is a text itself, e.g. the verb in "HOLD [E]   {0}": it is looked up as well.
    public readonly struct TextKey
    {
        public readonly string Key;

        public TextKey(string key) => Key = key;
    }

    [CreateAssetMenu(fileName = "LanguageSettings", menuName = "AXIOM/Localization/Language Settings")]
    public class LanguageSettings : ScriptableObject
    {
        private const string PrefsKey = "options.language";

        [SerializeField] private TextTable table;

        public event Action Changed;

        public TextTable Table => table;

        public Language Current => (Language)PlayerPrefs.GetInt(PrefsKey,
            (int)(Application.systemLanguage == SystemLanguage.German ? Language.German : Language.English));

        public void Select(Language language)
        {
            PlayerPrefs.SetInt(PrefsKey, (int)language);
            Changed?.Invoke();
        }

        // The text of a key in the current language, with its {0}, {1}... filled in.
        public string Text(string key, params object[] values)
        {
            string text = table.Get(key, Current);
            if (values == null || values.Length == 0) return text;
            var filled = new object[values.Length];
            for (int i = 0; i < values.Length; i++) filled[i] = values[i] is TextKey inner ? table.Get(inner.Key, Current) : values[i];
            return string.Format(CultureInfo.InvariantCulture, text, filled);
        }
    }
}
