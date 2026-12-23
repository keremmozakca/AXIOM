// DIFFICULTY MENU CHECK — the way of the difficulty through the menus, with a virtual gamepad. Menu: AXIOM/Debug/Check Difficulty Menus.
// Press Play in Academy, wait for the first objective, then run it. It logs "[CHECK]" lines:
//   main menu : Start opens the page with the focus on the saved level; one step down and Submit starts the game on Hard;
//   Hard      : the objective text is gone after 10 s and comes back while the game is paused;
//   settings  : the row says that the new choice waits, the running level stays, and the next checkpoint puts it into force.
// Pictures: Screenshots/LevelShots/31_... The player's saved choice is put back at the end. Editor-only.
using System.Linq;
using Axiom.Core;
using Axiom.EditorTools.Autoplay;
using Axiom.UI;
using Axiom.World;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

namespace Axiom.EditorTools
{
    public static class DifficultyMenuCheck
    {
        [MenuItem("AXIOM/Debug/Check Difficulty Menus")]
        private static async void Run()
        {
            Application.runInBackground = true;
            DifficultySettings settings = DifficultyDebugMenu.Settings;
            int chosen = settings.SelectedIndex;
            settings.Select(1);
            var pad = new AutoplayPad();
            EditorApplication.update += pad.Send;
            try
            {
                pad.Stop();
                await SceneManager.LoadSceneAsync("MainMenu"); // the pause starts when the menu is there, however long the loading takes
                await Real(1.5f);
                Screen("MainMenu");
                pad.Tap(GamepadButton.South);
                await Real(0.6f);
                GameObject focus = EventSystem.current.currentSelectedGameObject;
                Report("Start opens the page on the saved level", focus != null && focus.name == "NormalButton", $"(focus: {(focus != null ? focus.name : "nothing")})");
                Screen("DifficultyPage");
                await Real(0.5f);
                pad.Tap(GamepadButton.DpadDown);
                await Real(0.5f);
                pad.Tap(GamepadButton.South);
                await Real(3f);
                Report("Hard is saved and in force", settings.SelectedIndex == 2 && settings.Active == settings.Level(2), $"({settings.Active.name}, scene {SceneManager.GetActiveScene().name})");
                await InTheAcademy(settings, pad);
            }
            finally
            {
                EditorApplication.update -= pad.Send;
                pad.Dispose();
                settings.Select(chosen);
                Application.runInBackground = false; // the project's setting
                Debug.Log("[CHECK] end of report");
            }
        }

        private static async Awaitable InTheAcademy(DifficultySettings settings, AutoplayPad pad)
        {
            var prologue = Object.FindFirstObjectByType<Axiom.Story.PrologueDirector>();
            for (int i = 0; i < 20 && prologue != null && prologue.IsPlaying; i++)
            {
                pad.Tap(GamepadButton.South);
                await Real(0.5f);
            }
            var objective = Object.FindFirstObjectByType<ObjectiveTextView>().GetComponent<CanvasGroup>();
            await Real(12f);
            bool gone = objective.alpha < 0.05f;
            pad.Tap(GamepadButton.Start);
            await Real(0.5f);
            Report("Hard: the objective text fades and comes back in the pause menu", gone && objective.alpha > 0.9f, $"(gone after 12 s {gone}, paused {objective.alpha:0.0})");
            Screen("Hard_Paused");
            await Real(0.5f);

            Object.FindFirstObjectByType<SettingsMenuView>().Open();
            var row = Object.FindFirstObjectByType<DifficultyRow>();
            var label = row.GetComponentInChildren<TextMeshProUGUI>();
            row.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); // Hard -> Easy
            await Real(0.3f);
            Report("a new choice waits for the next checkpoint", settings.Active == settings.Level(2) && label.text.Contains("Easy") && label.text.Contains("checkpoint"),
                $"(in force: {settings.Active.name}, row: \"{label.text}\")");
            Screen("Settings_Difficulty");
            await Real(0.5f);

            pad.Tap(GamepadButton.Start);
            await Real(0.5f);
            Checkpoint next = Object.FindObjectsByType<Checkpoint>(FindObjectsSortMode.None).First(c => c.Id == "dorm");
            DebugTeleportMenu.Teleport(next.SpawnPoint.position, 90f);
            await Real(0.7f);
            Report("the checkpoint puts it into force", settings.Active == settings.Level(0) && !label.text.Contains("checkpoint"),
                $"(in force: {settings.Active.name}, row: \"{label.text}\")");
        }

        // Real time: the pause menu stops the game's clock.
        private static async Awaitable Real(float seconds)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end) await Awaitable.NextFrameAsync();
        }

        private static void Screen(string name) => ScreenCapture.CaptureScreenshot($"Screenshots/LevelShots/31_{name}.png");

        private static void Report(string what, bool ok, string details) => PlayCheck.Report(what, ok, details);

        [MenuItem("AXIOM/Debug/Check Difficulty Menus", true)]
        private static bool OnlyInPlayMode() => Application.isPlaying;
    }
}
