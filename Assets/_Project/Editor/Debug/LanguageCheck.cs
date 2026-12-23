// LANGUAGE CHECK — changes the language while the game runs. Menu: AXIOM/Debug/Check Language (Play mode, Academy).
// The German column is filled with a pseudo language for the check: every text in «» and a third longer, with umlauts. So
// a text that is not in the table shows no «», and a box that is too small for German shows up before the translation is there.
// Only the table in memory is changed (it is read from the file again at the next Play); the player's language is put back.
//   1. every label changes with the language, also the objective that is being typed and texts in closed menus;
//   2. the settings row changes it with a click; back in English every label reads as before;
//   3. the main menu starts in the saved language;
//   4. boxes that are too small are listed (a hint for the design, not a failure). Pictures: Screenshots/LevelShots/33_...
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Axiom.Core;
using Axiom.EditorTools.Autoplay;
using Axiom.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

namespace Axiom.EditorTools
{
    public static class LanguageCheck
    {
        [MenuItem("AXIOM/Debug/Check Language")]
        private static async void Run()
        {
            Application.runInBackground = true;
            LanguageSettings settings = LocalizationSetupTool.LoadOrCreateSettings();
            Language chosen = settings.Current;
            FieldInfo entries = typeof(TextTable).GetField("entries", BindingFlags.NonPublic | BindingFlags.Instance);
            Dictionary<string, TextTable.Entry> pseudo = settings.Table.Entries.ToDictionary(e => e.Key,
                e => new TextTable.Entry(e.Value.English, Pseudo(e.Value.English)));
            entries.SetValue(settings.Table, pseudo);
            var pad = new AutoplayPad();
            EditorApplication.update += pad.Send;
            try
            {
                pad.Stop();
                var prologue = Object.FindFirstObjectByType<Axiom.Story.PrologueDirector>();
                for (int i = 0; i < 20 && prologue.IsPlaying; i++)
                {
                    pad.Tap(GamepadButton.South);
                    await Real(0.5f);
                }
                settings.Select(Language.English);
                await Real(0.3f);
                settings.Select(Language.German); // the objective is still being typed
                await Real(5f);
                Report("Academy");
                Screen("Hud");
                await Real(0.4f);

                pad.Tap(GamepadButton.Start);
                await Real(0.3f);
                Screen("Paused");
                await Real(0.4f);
                Object.FindFirstObjectByType<SettingsMenuView>().Open();
                await Real(0.3f);
                Screen("Settings");
                await Real(0.4f);
                settings.Select(Language.English);
                Dictionary<TMP_Text, string> english = Labels();
                settings.Select(Language.German);
                Object.FindFirstObjectByType<LanguageRow>().GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                await Real(0.3f);
                List<string> changed = english.Where(l => l.Key != null && l.Value != l.Key.text).Select(l => Name(l.Key)).ToList();
                PlayCheck.Report("the row goes back to English and every label is as before", settings.Current == Language.English && changed.Count == 0,
                    $"({english.Count} labels; different: {List(changed)})");

                settings.Select(Language.German);
                SceneManager.LoadScene("MainMenu");
                await Real(1.5f);
                Report("main menu");
                Screen("MainMenu");
                await Real(0.4f);
            }
            finally
            {
                EditorApplication.update -= pad.Send;
                pad.Dispose();
                settings.Table.Reload();
                settings.Select(chosen);
                Time.timeScale = 1f;
                Application.runInBackground = false; // the project's setting
                Debug.Log("[CHECK] end of report");
            }
        }

        private static string Pseudo(string english)
        {
            const string filler = " äöüß ÄÖÜ äöüß ÄÖÜ äöüß ÄÖÜ äöüß ÄÖÜ äöüß ÄÖÜ äöüß ÄÖÜ";
            return $"«{english}{filler.Substring(0, Mathf.Min(filler.Length, Mathf.CeilToInt(english.Length * 0.3f)))}»";
        }

        private static Dictionary<TMP_Text, string> Labels() => Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
            .ToDictionary(l => l, l => l.text);

        private static void Report(string where)
        {
            Dictionary<TMP_Text, string> now = Labels();
            List<string> stuck = now.Where(l => TextCheck.Words.IsMatch(l.Value) && !l.Value.Contains("«")).Select(l => $"{Name(l.Key)} \"{l.Value}\"").ToList();
            int words = now.Count(l => l.Value.Contains("«"));
            PlayCheck.Report($"{where}: every label with words changes with the language", stuck.Count == 0 && words > 10, $"({words} labels; still English: {List(stuck)})");
            List<string> missing = now.Where(l => l.Value.Contains("«") && !l.Key.font.HasCharacters("äöüßÄÖÜ", out List<char> _)).Select(l => Name(l.Key)).ToList();
            PlayCheck.Report($"{where}: the font has the German letters", missing.Count == 0, $"(missing in: {List(missing)})");
            List<string> small = now.Where(l => l.Value.Contains("«") && TooLong(l.Key)).Select(l => Name(l.Key)).ToList();
            Debug.Log($"[CHECK] {where}: too long for the box with a third more text: {List(small)}");
        }

        private static bool TooLong(TMP_Text label)
        {
            label.ForceMeshUpdate(true);
            Vector2 box = label.rectTransform.rect.size;
            return label.isTextOverflowing || label.textBounds.size.y > box.y + 1f || label.textBounds.size.x > box.x + 1f;
        }

        private static string Name(TMP_Text label) => $"{label.transform.parent?.parent?.name}/{label.transform.parent?.name}/{label.name}";

        private static string List(List<string> names) => names.Count == 0 ? "none" : string.Join(", ", names);

        private static async Awaitable Real(float seconds)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end) await Awaitable.NextFrameAsync();
        }

        private static void Screen(string name) => ScreenCapture.CaptureScreenshot($"Screenshots/LevelShots/33_{name}.png");

        [MenuItem("AXIOM/Debug/Check Language", true)]
        private static bool OnlyInPlayMode() => Application.isPlaying;
    }
}
