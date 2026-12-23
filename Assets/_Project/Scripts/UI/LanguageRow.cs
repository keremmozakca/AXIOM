// The "Language" button in the settings panel: each click goes to the next language. Its label is an ordinary LocalizedText
// ("Language: English" / "Sprache: Deutsch"), so it changes together with every other text on the screen.
using System;
using Axiom.Core;
using UnityEngine;

namespace Axiom.UI
{
    public class LanguageRow : MonoBehaviour
    {
        private static readonly int Count = Enum.GetValues(typeof(Language)).Length;

        [SerializeField] private LanguageSettings language;
        [SerializeField] private UnityEngine.UI.Button button;

        private void Awake() => button.onClick.AddListener(() => language.Select((Language)(((int)language.Current + 1) % Count)));
    }
}
