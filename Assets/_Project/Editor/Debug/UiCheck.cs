// UI CHECK — the new parts of the interface, in a smaller window (1280 x 720). Menu: AXIOM/Debug/Check UI (Play mode, Academy).
//   1. the alarm eye follows the alert level: Calm, Tense (a guard hears a noise), Alarm (the general alarm);
//   2. the key pictures follow the device: keyboard keys after a key press, gamepad buttons after a button press;
//   3. main menu: every button is reached, and Settings, Controls and Credits open and close, once with the gamepad only and
//      once with the keyboard only.
// Pictures: Screenshots/LevelShots/41_... The size of the Game view is put back at the end. Editor-only.
using System.Collections.Generic;
using System.Linq;
using Axiom.AI;
using Axiom.AI.Guard;
using Axiom.Core;
using Axiom.Autoplay;
using Axiom.Core.Events;
using Axiom.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

namespace Axiom.EditorTools
{
    public static class UiCheck
    {
        private static readonly string[] MenuButtons = { "StartButton", "ContinueButton", "SettingsButton", "ControlsButton", "CreditsButton", "QuitButton", "DemoButton" };
        private static AutoplayPad pad;
        private static Keyboard keys;
        private static bool withPad;

        [MenuItem("AXIOM/Debug/Check UI")]
        private static async void Run()
        {
            PlayModeWindow.GetRenderingResolution(out uint width, out uint height);
            PlayModeWindow.SetCustomRenderingResolution(1280, 720, "AXIOM 720p");
            pad = new AutoplayPad();
            keys = InputSystem.AddDevice<Keyboard>("CheckKeyboard");
            EditorApplication.update += pad.Send;
            try
            {
                pad.Stop();
                await Picture("Prologue");
                var prologue = Object.FindFirstObjectByType<Axiom.Story.PrologueDirector>();
                for (int i = 0; i < 20 && prologue.IsPlaying; i++) await Submit(true);
                await Glyphs();
                await AlarmEye();
                await SceneManager.LoadSceneAsync("MainMenu");
                await Real(1.5f);
                await Picture("MainMenu");
                await Walk(true);
                await Walk(false);
            }
            finally
            {
                EditorApplication.update -= pad.Send;
                pad.Dispose();
                InputSystem.RemoveDevice(keys);
                PlayModeWindow.SetCustomRenderingResolution(width, height, $"{width} x {height}");
                Application.runInBackground = false; // the project's setting
                Debug.Log("[CHECK] end of report");
            }
        }

        private static async Awaitable Glyphs()
        {
            // The hint above the gadget wheel; the Controls page always shows both devices.
            TMP_Text hint = Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsSortMode.None)
                .First(l => l.GetComponentInParent<MenuPanel>() == null && (l.text.Contains("xbox_lt") || l.text.Contains("mouse_right")));
            await Press(false, GamepadButton.North, Key.C);
            bool keyboard = hint.text.Contains("mouse_right");
            await Real(0.5f);
            await Picture("Hud_Keyboard");
            await Press(true, GamepadButton.East, Key.C);
            PlayCheck.Report("the key pictures follow the device", keyboard && hint.text.Contains("xbox_lt"), $"(keyboard {keyboard}, then \"{hint.text}\")");
        }

        private static async Awaitable AlarmEye()
        {
            var manager = Object.FindFirstObjectByType<AlertLevelManager>();
            var label = Object.FindFirstObjectByType<AlertLevelView>().GetComponentInChildren<TMP_Text>();
            var seen = new List<string> { label.text };
            AlertLevel calm = manager.Level;
            GuardBrain guard = Object.FindObjectsByType<GuardBrain>(FindObjectsSortMode.None).First(g => g.IsCalm);
            guard.GetComponentInChildren<INoiseListener>().OnNoise(new NoiseEvent(guard.transform.position + guard.transform.forward * 3f, 10f, NoiseType.Resonator, null));
            for (float end = Time.realtimeSinceStartup + 5f; Time.realtimeSinceStartup < end && manager.Level != AlertLevel.Tense;) await Awaitable.NextFrameAsync();
            AlertLevel tense = manager.Level;
            await Real(0.5f);
            seen.Add(label.text);
            await Picture("Eye_Tense");
            manager.RaiseGeneralAlarm(1f);
            await Real(0.5f);
            seen.Add(label.text);
            await Picture("Eye_Alarm");
            PlayCheck.Report("the alarm eye follows the alert level", calm == AlertLevel.Calm && tense == AlertLevel.Tense && seen.Distinct().Count() == 3,
                $"({string.Join(" -> ", seen)})");
        }

        // From the first button down to the last; the three pages are opened and closed on the way.
        private static async Awaitable Walk(bool gamepad)
        {
            var missed = new List<string>();
            var stuck = new List<string>();
            var menu = Object.FindFirstObjectByType<MainMenuView>();
            for (int i = 0; i < 8 && Focus() != MenuButtons[0]; i++) await Press(gamepad, GamepadButton.DpadUp, Key.UpArrow);
            foreach (string button in MenuButtons)
            {
                // Continue is skipped when there is no saved game.
                if (!menu.GetComponentsInChildren<UnityEngine.UI.Button>().First(b => b.name == button).interactable) continue;
                if (Focus() != button) await Press(gamepad, GamepadButton.DpadDown, Key.DownArrow);
                if (Focus() != button) missed.Add($"{button} (focus: {Focus()})");
                if (button is not ("SettingsButton" or "ControlsButton" or "CreditsButton")) continue;
                await Submit(gamepad);
                bool open = menu.GetComponent<CanvasGroup>().alpha < 0.5f;
                if (gamepad) await Picture("Page_" + button.Replace("Button", ""));
                for (int i = 0; i < 14 && Focus() != "BackButton"; i++) await Press(gamepad, GamepadButton.DpadDown, Key.DownArrow);
                await Submit(gamepad);
                if (!open || menu.GetComponent<CanvasGroup>().alpha < 0.5f) stuck.Add(button);
                for (int i = 0; i < 8 && Focus() != button; i++) await Press(gamepad, GamepadButton.DpadDown, Key.DownArrow);
            }
            PlayCheck.Report($"main menu with the {(gamepad ? "gamepad" : "keyboard")} only: every button is reached, every page opens and closes",
                missed.Count + stuck.Count == 0, $"(missed: {LanguageFitCheck.List(missed)}; stuck: {LanguageFitCheck.List(stuck)})");
        }

        private static string Focus()
        {
            GameObject focus = EventSystem.current.currentSelectedGameObject;
            return focus != null ? focus.name : "nothing";
        }

        private static Awaitable Submit(bool gamepad) => Press(gamepad, GamepadButton.South, Key.Enter);

        private static async Awaitable Press(bool gamepad, GamepadButton button, Key key)
        {
            if (gamepad) pad.Tap(button);
            else
            {
                InputSystem.QueueStateEvent(keys, new KeyboardState(key));
                await Real(0.1f);
                await Awaitable.NextFrameAsync();
                InputSystem.QueueStateEvent(keys, new KeyboardState());
            }
            await Real(0.45f);
        }

        private static async Awaitable Real(float seconds)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end) await Awaitable.NextFrameAsync();
        }

        private static async Awaitable Picture(string name)
        {
            await Awaitable.NextFrameAsync();
            ScreenCapture.CaptureScreenshot($"Screenshots/LevelShots/41_{name}.png");
            await Real(0.3f);
        }

        [MenuItem("AXIOM/Debug/Check UI", true)]
        private static bool OnlyInPlayMode() => Application.isPlaying;
    }
}
