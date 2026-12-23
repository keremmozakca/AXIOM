// LOCALIZED TEXT — sits next to every TextMeshPro label that shows words, and writes the text of its key into it.
//   Fixed labels (a button, a title) : the key is set in the Inspector and never changes.
//   Changing labels (prompts, dialogue): a view calls Show(key, values) or Clear(); it never touches the label's text itself.
// When the player changes the language, LanguageSettings.Changed makes the label write the same key again. InputGlyphs turns key
// names such as [E] into pictures, and its Changed does the same when the player takes up the gamepad.
using System;
using Axiom.Core;
using TMPro;
using UnityEngine;

namespace Axiom.UI
{
    public class LocalizedText : MonoBehaviour
    {
        [SerializeField] private LanguageSettings language;
        [SerializeField] private InputGlyphs glyphs;
        [SerializeField] private TMP_Text label;
        [Tooltip("Key in Data/Localization/AXIOM_Texts.csv. Empty = a view fills the label while the game runs.")]
        [SerializeField] private string key = "";
        [Tooltip("Writes the text in capitals. (TextMeshPro's own Upper Case style turns i into a dotted capital on a Turkish Windows.)")]
        [SerializeField] private bool upperCase;

        private object[] values = Array.Empty<object>();

        public TMP_Text Label => label;

        private void OnEnable()
        {
            language.Changed += Write;
            glyphs.Changed += Write;
            Write();
        }

        private void OnDisable()
        {
            language.Changed -= Write;
            glyphs.Changed -= Write;
        }

        public void Show(string newKey, params object[] newValues)
        {
            key = newKey;
            values = newValues;
            Write();
        }

        public void Clear() => Show("");

        private void Write()
        {
            string text = string.IsNullOrEmpty(key) ? "" : language.Text(key, values);
            label.text = glyphs.Fill(upperCase ? text.ToUpperInvariant() : text);
        }
    }
}
