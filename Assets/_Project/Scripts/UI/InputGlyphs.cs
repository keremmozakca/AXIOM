// INPUT GLYPHS — turns the key names in a text into pictures of the keys. The table AXIOM_Texts.csv writes them in brackets:
//   [E], [Q], [LMB], [MOVE], [RUN] ...: an action. The picture follows the device in the player's hands (see bindings): [E] is
//                                     the E key, or the Y button while a gamepad is used.
//   [keyboard_w], [xbox_lt] ...     : always this picture (the Controls page). The names are the files in Art/UI/Icons.
// InputDeviceWatcher tells it which device is used; Changed makes every LocalizedText write its text again.
using System;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

namespace Axiom.UI
{
    [CreateAssetMenu(fileName = "InputGlyphs", menuName = "AXIOM/UI/Input Glyphs")]
    public class InputGlyphs : ScriptableObject
    {
        [Serializable]
        public struct Binding
        {
            [Tooltip("Name in the text table, without the brackets.")]
            public string token;
            [Tooltip("One picture, or several with spaces between them (W A S D).")]
            public string keyboardIcon;
            public string gamepadIcon;
        }

        private static readonly Regex Token = new(@"\[(\w+)\]");

        [SerializeField] private TMP_SpriteAsset icons;
        [SerializeField] private Binding[] bindings = Array.Empty<Binding>();

        [NonSerialized] private bool gamepad;

        public event Action Changed;

        public bool IsGamepad => gamepad;

        public void Use(bool isGamepad)
        {
            if (gamepad == isGamepad) return;
            gamepad = isGamepad;
            Changed?.Invoke();
        }

        // tint=1: the picture takes the colour of the text around it.
        public string Fill(string text) => text.IndexOf('[') < 0 ? text : Token.Replace(text, match =>
        {
            string names = IconOf(match.Groups[1].Value);
            return names == null ? match.Value : string.Concat(names.Split(' ').Select(icon => $"<sprite name=\"{icon}\" tint=1>"));
        });

        private string IconOf(string token)
        {
            foreach (Binding binding in bindings)
                if (string.Equals(binding.token, token, StringComparison.OrdinalIgnoreCase)) return gamepad ? binding.gamepadIcon : binding.keyboardIcon;
            return icons.spriteCharacterTable.Select(c => c.name).FirstOrDefault(n => string.Equals(n, token, StringComparison.OrdinalIgnoreCase));
        }
    }
}
