// BOARD CHECK — the blackboard while Lenz speaks. Menu: AXIOM/Debug/Check Blackboard (Play mode, Academy, from the prologue on).
//   1. in the lines about the lens formula, resonance and the board, only that part of the drawing lights up, and nothing
//      stays lit afterwards;
//   2. every chalk text fits its place in both languages, with keyboard and with gamepad pictures.
// The player's language is put back at the end. Pictures: Screenshots/LevelShots/42_Lecture_...
using System.Linq;
using Axiom.Core;
using Axiom.EditorTools.Autoplay;
using Axiom.Story;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Playables;

namespace Axiom.EditorTools
{
    public static class BoardCheck
    {
        [MenuItem("AXIOM/Debug/Check Blackboard")]
        private static async void Run()
        {
            Application.runInBackground = true;
            LanguageSettings settings = LocalizationSetupTool.LoadOrCreateSettings();
            Language chosen = settings.Current;
            var pad = new AutoplayPad();
            EditorApplication.update += pad.Send;
            try
            {
                pad.Stop();
                settings.Select(Language.English);
                var prologue = Object.FindFirstObjectByType<PrologueDirector>();
                if (prologue.IsFilm) pad.Tap(GamepadButton.South); // past the opening film
                await PlayCheck.Until(() => !prologue.IsFilm, 2f);
                var timeline = prologue.GetComponentInChildren<PlayableDirector>();
                ChalkHighlight[] chalk = prologue.transform.root.GetComponentsInChildren<ChalkHighlight>(true);
                if (timeline.time > BlackboardBuilder.LensTime.start) timeline.time = BlackboardBuilder.LensTime.start - 0.5f;

                await Lit(timeline, chalk, Middle(BlackboardBuilder.LensTime), "Chalk_Lens");
                await Lit(timeline, chalk, Middle(BlackboardBuilder.ResonanceTime), "Chalk_Resonance");
                await Lit(timeline, chalk, BlackboardBuilder.RulesTime.start - 2, null);
                await Lit(timeline, chalk, BlackboardBuilder.RulesTime.start + 1.4, "Chalk_Rules");
                Fits(chalk[0], "English");
                pad.Tap(GamepadButton.East);
                await PlayCheck.Seconds(0.4f);
                Fits(chalk[0], "English, second device");
                settings.Select(Language.German);
                await PlayCheck.Seconds(0.3f);
                Fits(chalk[0], "German, second device");
                Shot("German_Gamepad");
                await PlayCheck.Until(() => timeline.time > BlackboardBuilder.RulesTime.start + BlackboardBuilder.RulesTime.length + 1 || !prologue.IsPlaying, 8f);
                PlayCheck.Report("nothing stays lit", !chalk.Any(c => c.gameObject.activeInHierarchy), "");
            }
            finally
            {
                settings.Select(chosen);
                EditorApplication.update -= pad.Send;
                pad.Dispose();
                Debug.Log("[CHECK] end of report");
            }
        }

        private static double Middle((float start, float length) span) => span.start + span.length * 0.5;

        private static async Awaitable Lit(PlayableDirector timeline, ChalkHighlight[] chalk, double when, string expected)
        {
            await PlayCheck.Until(() => timeline.time >= when, 20f);
            string lit = string.Join(", ", chalk.Where(c => c.gameObject.activeInHierarchy).Select(c => c.name));
            PlayCheck.Report($"lecture at {timeline.time:0.0} s", lit == (expected ?? ""), $"lit: {(lit == "" ? "nothing" : lit)}");
            Shot(expected ?? "Between");
            await PlayCheck.Settle();
        }

        private static void Fits(ChalkHighlight any, string how)
        {
            foreach (TextMeshPro text in any.transform.parent.GetComponentsInChildren<TextMeshPro>())
            {
                text.ForceMeshUpdate();
                Vector2 drawn = text.textBounds.size, place = text.rectTransform.rect.size;
                bool fits = drawn.x <= place.x + 0.01f && drawn.y <= place.y + 0.01f && text.fontSize >= text.fontSizeMax * 0.9f;
                PlayCheck.Report($"{text.name}, {how}", fits, $"{drawn.x:0.00} x {drawn.y:0.00} m in {place.x:0.00} x {place.y:0.00}, size {text.fontSize:0.0} of {text.fontSizeMax:0.0}");
            }
        }

        private static void Shot(string name) => ScreenCapture.CaptureScreenshot($"Screenshots/LevelShots/42_Lecture_{name}.png");

        [MenuItem("AXIOM/Debug/Check Blackboard", true)]
        private static bool OnlyInPlay() => Application.isPlaying;
    }
}
