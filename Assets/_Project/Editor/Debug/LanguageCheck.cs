// LANGUAGE CHECK — plays the game's texts in both languages. Menu: AXIOM/Debug/Check Language (Play mode, Academy).
//   1. every label changes from English to German, also the objective that is being typed and texts in closed menus;
//   2. every text that a HUD box can show (objectives, prompts, hints, notes, dialogue) is put into its box in both languages:
//      nothing is cut off, nothing gets much smaller, and no box leaves the screen (LanguageFitCheck);
//   3. the button in the settings changes the language with a click; back in English every label reads as before;
//   4. the main menu starts in the saved language.
// The player's language is put back at the end. Pictures of the German game: Screenshots/LevelShots/33_...
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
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
        private static readonly Regex Tags = new Regex("<[^>]*>"); // key pictures are not words
        private static LanguageSettings settings;

        [MenuItem("AXIOM/Debug/Language/English")]
        private static void English() => LocalizationSetupTool.LoadOrCreateSettings().Select(Language.English);

        [MenuItem("AXIOM/Debug/Language/German")]
        private static void German() => LocalizationSetupTool.LoadOrCreateSettings().Select(Language.German);

        [MenuItem("AXIOM/Debug/Check Language")]
        private static async void Run()
        {
            Application.runInBackground = true;
            settings = LocalizationSetupTool.LoadOrCreateSettings();
            Language chosen = settings.Current;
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
                await Changes("Academy"); // the objective is still being typed
                await Real(4f);
                await Picture("Hud");

                pad.Tap(GamepadButton.Start);
                await Real(0.3f);
                await Picture("Paused");
                Object.FindFirstObjectByType<SettingsMenuView>().Open();
                await Real(0.3f);
                await Picture("Settings");
                Reachable(Object.FindFirstObjectByType<SettingsMenuView>());
                await RowGoesBack();

                settings.Select(Language.English);
                LanguageFitCheck.Hud(settings, "English");
                settings.Select(Language.German);
                LanguageFitCheck.Hud(settings, "German");
                LanguageFitCheck.ShowOnly(null);
                await Picture("Texts");
                LanguageFitCheck.Hud(settings, "German", showNote: true);
                await Picture("Note");
                foreach (MenuPanel panel in Object.FindObjectsByType<MenuPanel>(FindObjectsSortMode.None))
                {
                    LanguageFitCheck.ShowOnly(panel);
                    await Picture(panel.name);
                }

                SceneManager.LoadScene("MainMenu");
                await Real(1.5f);
                PlayCheck.Report("the main menu starts in the saved language",
                    Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None).Any(l => l.text == settings.Table.Get("menu.quit", Language.German)), "(Beenden)");
                await Picture("MainMenu");
                await Changes("main menu");
                foreach (MenuPanel panel in Object.FindObjectsByType<MenuPanel>(FindObjectsSortMode.None).Where(p => p is not MainMenuView))
                {
                    LanguageFitCheck.ShowOnly(panel);
                    await Picture("MainMenu_" + panel.name);
                }
            }
            finally
            {
                EditorApplication.update -= pad.Send;
                pad.Dispose();
                settings.Select(chosen);
                Time.timeScale = 1f;
                Application.runInBackground = false; // the project's setting
                Debug.Log("[CHECK] end of report");
            }
        }

        // English, then German: which labels with words did not change? Words that are the same in both languages are left out.
        private static async Awaitable Changes(string where)
        {
            settings.Select(Language.English);
            Dictionary<TMP_Text, string> english = Labels();
            settings.Select(Language.German);
            var same = new HashSet<string>(settings.Table.Entries.Values.Where(e => e.English == e.German).Select(e => e.English));
            List<TMP_Text> words = english.Keys.Where(l => TextCheck.Words.IsMatch(Tags.Replace(english[l], ""))).ToList();
            List<string> stuck = words.Where(l => l.text == english[l] && !same.Contains(l.text)).Select(l => $"{LanguageFitCheck.Name(l)} \"{l.text}\"").ToList();
            PlayCheck.Report($"{where}: every label with words changes to German", stuck.Count == 0 && words.Count > 10,
                $"({words.Count} labels; still English: {LanguageFitCheck.List(stuck)})");
            await Real(0.3f);
            LanguageFitCheck.Labels(where + " (German)", words);
        }

        // Walks from the first control of the open page with up and down, as the keyboard and the gamepad do.
        private static void Reachable(MenuPanel panel)
        {
            var all = panel.GetComponentsInChildren<UnityEngine.UI.Selectable>();
            var found = new HashSet<UnityEngine.UI.Selectable> { all[0] };
            var open = new Queue<UnityEngine.UI.Selectable>(found);
            while (open.Count > 0)
            {
                UnityEngine.UI.Selectable from = open.Dequeue();
                foreach (UnityEngine.UI.Selectable next in new[] { from.FindSelectableOnUp(), from.FindSelectableOnDown() })
                    if (next != null && found.Add(next)) open.Enqueue(next);
            }
            List<string> lost = all.Where(s => !found.Contains(s)).Select(s => s.name).ToList();
            PlayCheck.Report($"{panel.name}: every control can be reached with up and down", lost.Count == 0, $"({all.Length} controls; not reached: {LanguageFitCheck.List(lost)})");
        }

        private static async Awaitable RowGoesBack()
        {
            settings.Select(Language.English);
            Dictionary<TMP_Text, string> english = Labels();
            settings.Select(Language.German);
            Object.FindFirstObjectByType<LanguageRow>().GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            await Real(0.3f);
            List<string> changed = english.Where(l => l.Key != null && l.Value != l.Key.text).Select(l => LanguageFitCheck.Name(l.Key)).ToList();
            PlayCheck.Report("the button goes back to English and every label is as before", settings.Current == Language.English && changed.Count == 0,
                $"({english.Count} labels; different: {LanguageFitCheck.List(changed)})");
        }

        private static Dictionary<TMP_Text, string> Labels() => Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
            .ToDictionary(l => l, l => l.text);

        private static async Awaitable Real(float seconds)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end) await Awaitable.NextFrameAsync();
        }

        private static async Awaitable Picture(string name)
        {
            await Awaitable.NextFrameAsync(); // the layout groups place everything at the end of the frame
            ScreenCapture.CaptureScreenshot($"Screenshots/LevelShots/33_{name}.png");
            await Real(0.4f);
        }

        [MenuItem("AXIOM/Debug/Check Language", true)]
        private static bool OnlyInPlayMode() => Application.isPlaying;
    }
}
