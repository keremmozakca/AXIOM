// Part of the language check: does every text fit its box? Puts each text of the table into the HUD box that shows it in the
// game, lets the layout run and looks for text that is cut off, text that had to shrink a lot, and boxes outside the screen.
using System.Collections.Generic;
using System.Linq;
using Axiom.Core;
using Axiom.Story;
using Axiom.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axiom.EditorTools
{
    public static class LanguageFitCheck
    {
        private const float SmallestShare = 0.75f; // of the size the label was designed with

        public static void Labels(string where, IEnumerable<TMP_Text> labels)
        {
            List<string> bad = labels.Where(l => l != null && l.isActiveAndEnabled).Select(Problem).Where(p => p != null).ToList();
            PlayCheck.Report($"{where}: every label fits its box", bad.Count == 0, $"({List(bad)})");
        }

        public static void Hud(LanguageSettings settings, string language, bool showNote = false)
        {
            var bad = new List<string>();
            int count = 0;
            Texts<ObjectiveTextView>("objective.");
            Texts<GadgetHintView>("gadget.", ".hint");
            Texts<DialogueBoxView>("prologue.", "", "meeting.", "guard.", box: "DialogueBox");
            Texts<DialogueBoxView>("announce.", box: "DialogueBox");
            Texts<DialogueBoxView>("card.", "_role", box: "Card"); // the opening film
            Texts<DialogueBoxView>("opening.", box: "Thoughts");
            Texts<InteractPromptView>("prompt.", wrapper: "prompt.hold");
            Texts<TakedownPromptView>("prompt.takedown", wrapper: "prompt.hold");
            Texts<MesmerPromptView>("mesmer.", wrapper: "mesmer.ready");
            Texts<NoteView>("note.");
            CanvasGroup note = Object.FindFirstObjectByType<NoteView>().GetComponent<CanvasGroup>();
            note.alpha = showNote ? 1f : 0f;
            PlayCheck.Report($"{language}: every text fits its HUD box", bad.Count == 0, $"({count} texts; {List(bad)})");

            void Texts<T>(string prefix, string suffix = "", string second = "-", string third = "-", string wrapper = null, string box = null) where T : MonoBehaviour
            {
                T view = Object.FindObjectsByType<T>(FindObjectsSortMode.None).First(v => box == null || v.name == box);
                LocalizedText label = view.GetComponentsInChildren<LocalizedText>().OrderByDescending(l => l.transform.GetSiblingIndex()).First();
                view.GetComponent<CanvasGroup>().alpha = 1f;
                label.Label.maxVisibleCharacters = 99999;
                string longest = null;
                foreach (string key in settings.Table.Entries.Keys.Where(k => (k.StartsWith(prefix) || k.StartsWith(second) || k.StartsWith(third)) && k.EndsWith(suffix)))
                {
                    if (settings.Table.Get(key, settings.Current).Contains("{")) continue; // only a frame for other texts
                    Put(key);
                    count++;
                    string problem = Problem(label.Label) ?? Outside((RectTransform)view.transform);
                    if (problem != null) bad.Add($"{key}: {problem}");
                    if (longest == null || settings.Text(key).Length > settings.Text(longest).Length) longest = key;
                }
                Put(longest); // for the picture
                if (view.transform.parent.name == "Opening_Canvas") view.GetComponent<CanvasGroup>().alpha = 0f; // not part of the HUD picture

                void Put(string key)
                {
                    if (wrapper != null) label.Show(wrapper, new TextKey(key));
                    else label.Show(key);
                    LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)view.transform);
                }
            }
        }

        // Shows one menu page alone, as the player sees it.
        public static void ShowOnly(MenuPanel shown)
        {
            foreach (MenuPanel panel in Object.FindObjectsByType<MenuPanel>(FindObjectsSortMode.None))
            {
                var group = panel.GetComponent<CanvasGroup>();
                group.alpha = panel == shown ? 1f : 0f;
                group.interactable = panel == shown; // or its buttons are pictured as disabled
            }
        }

        private static string Problem(TMP_Text label)
        {
            label.ForceMeshUpdate(true);
            Vector2 box = label.rectTransform.rect.size;
            Bounds text = label.textBounds;
            if (label.isTextOverflowing || text.size.y > box.y + 1f || text.size.x > box.x + 1f)
                return $"{Name(label)} is too long ({text.size.x:0} x {text.size.y:0} in {box.x:0} x {box.y:0})";
            if (label.enableAutoSizing && label.fontSize < label.fontSizeMax * SmallestShare)
                return $"{Name(label)} shrank to {label.fontSize / label.fontSizeMax:P0}";
            return null;
        }

        private static string Outside(RectTransform box)
        {
            var corners = new Vector3[4];
            box.GetWorldCorners(corners); // pixels on an overlay canvas
            return corners[0].x < 0f || corners[0].y < 0f || corners[2].x > Screen.width || corners[2].y > Screen.height ? $"{box.name} leaves the screen" : null;
        }

        public static string Name(TMP_Text label) => $"{label.transform.parent?.parent?.name}/{label.transform.parent?.name}/{label.name}";

        public static string List(List<string> names) => names.Count == 0 ? "none" : string.Join(", ", names);
    }
}
