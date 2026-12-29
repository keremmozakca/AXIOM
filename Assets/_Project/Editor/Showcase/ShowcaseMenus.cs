// SHOWCASE MENUS — the scenes around the game: main menu, settings, controls, credits, both languages, key pictures, the three
// films, game over and checkpoint, pause, the demo and the newspaper at the end. Played with the virtual gamepad.
using System.Linq;
using Axiom.Core;
using Axiom.Story;
using Axiom.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using static Axiom.EditorTools.ShowcaseStage;
using Object = UnityEngine.Object;

namespace Axiom.EditorTools
{
    public static class ShowcaseMenus
    {
        private static LanguageSettings Languages => LocalizationSetupTool.LoadOrCreateSettings();

        public static async Awaitable Menu(ShowcaseStage s)
        {
            await s.MainMenu();
            s.Film.Start("menu.main");
            await Sec(1.8f);
            await s.FocusOn("SettingsButton", pause: 0.5f);
            await s.Press(GamepadButton.South, 0.9f);
            for (int i = 0; i < 4; i++) await s.Press(GamepadButton.DpadLeft, 0.22f);
            for (int i = 0; i < 4; i++) await s.Press(GamepadButton.DpadRight, 0.22f);
            await s.FocusOn("InvertYButton", pause: 0.25f);
            await s.Press(GamepadButton.South, 0.5f);
            await s.Press(GamepadButton.South, 0.4f);
            await s.FocusOn("QualityButton");
            await s.Press(GamepadButton.South, 0.6f);
            await s.Press(GamepadButton.South, 0.5f);
            await s.FocusOn("BackButton", pause: 0.3f);
            await s.Press(GamepadButton.South, 0.6f);

            s.Film.Start("menu.controls");
            await s.FocusOn("ControlsButton");
            await Sec(0.3f);
            await s.Press(GamepadButton.South, 5f);
            await s.Press(GamepadButton.South, 0.6f);

            s.Film.Start("menu.credits");
            await s.FocusOn("CreditsButton");
            await Sec(0.3f);
            await s.Press(GamepadButton.South, 4.5f);
            await s.Press(GamepadButton.South, 0.6f);
            s.Film.Stop();

            await s.FocusOn("StartButton", GamepadButton.DpadUp, 0.2f);
            s.Film.Start("menu.difficulty");
            await Sec(0.4f);
            await s.Press(GamepadButton.South, 1f);
            await s.Press(GamepadButton.DpadUp, 1f);
            await s.Press(GamepadButton.DpadDown, 0.8f);
            await s.Press(GamepadButton.DpadDown, 1f);
            s.Film.Stop();
        }

        // The language button in the settings; then every page once in both languages, for the wipe.
        public static async Awaitable LanguagePages(ShowcaseStage s)
        {
            await s.MainMenu();
            await s.FocusOn("SettingsButton", pause: 0.2f);
            await s.Press(GamepadButton.South, 0.6f);
            await s.FocusOn("LanguageButton", pause: 0.2f);
            s.Film.Start("lang.switch");
            await Sec(1.2f);
            await s.Press(GamepadButton.South, 2.2f);
            await s.Press(GamepadButton.South, 1.2f);
            await s.Press(GamepadButton.South, 1.2f);
            await s.FocusOn("BackButton", pause: 0.25f);
            await s.Press(GamepadButton.South, 1.6f);
            s.Film.Stop();
            await Both(s, "main");
            foreach (string page in new[] { "Settings", "Controls", "Credits" })
            {
                await s.FocusOn(page + "Button", pause: 0.2f);
                await s.Press(GamepadButton.South, 0.6f);
                await Both(s, page.ToLowerInvariant());
                await s.FocusOn("BackButton", pause: 0.2f);
                await s.Press(GamepadButton.South, 0.6f);
            }
        }

        // The same picture twice: a quarter of a second in each language.
        private static async Awaitable Both(ShowcaseStage s, string name)
        {
            foreach (Language language in new[] { Language.English, Language.German })
            {
                Languages.Select(language);
                await Sec(0.4f);
                s.Film.Start($"lang.{name}.{(language == Language.English ? "en" : "de")}");
                await Sec(0.25f);
                s.Film.Stop();
            }
        }

        public static async Awaitable LanguageInGame(ShowcaseStage s)
        {
            await s.Academy();
            s.SkipTo("FindLenzNotes");
            await s.Put(new Vector3(0f, 0f, 60f), 0f);
            s.Pad.Aim = true;
            await Sec(2.5f); // the objective has been typed, the hint of the resonator is there
            Time.timeScale = 0f;
            await Both(s, "hud");
            Time.timeScale = 1f;
            s.Pad.Aim = false;
            Object.FindFirstObjectByType<NoteView>().Show("note.title", "note.helios");
            await Sec(0.5f);
            Time.timeScale = 0f;
            await Both(s, "note");
            Time.timeScale = 1f;
            await s.Press(GamepadButton.Start, 0.6f);
            await Both(s, "pause");
        }

        // The key pictures of the HUD follow the device in the player's hands.
        public static async Awaitable Glyphs(ShowcaseStage s)
        {
            await s.Academy();
            await s.Put(new Vector3(-20f, 0f, 23.5f), 90f);
            Keyboard keys = InputSystem.AddDevice<Keyboard>("ShowcaseKeyboard");
            try
            {
                s.Film.Start("ui.glyphs");
                for (int i = 0; i < 2; i++)
                {
                    s.Film.Log.Key = "C";
                    InputSystem.QueueStateEvent(keys, new KeyboardState(Key.C));
                    await Sec(0.4f);
                    InputSystem.QueueStateEvent(keys, new KeyboardState());
                    await Sec(1.4f);
                    s.Film.Log.Key = "";
                    await s.Press(GamepadButton.East, 1.8f);
                }
                s.Film.Stop();
            }
            finally
            {
                s.Film.Log.Key = "";
                InputSystem.RemoveDevice(keys);
            }
        }

        // Shot, game over, last checkpoint; then the pause menu.
        public static async Awaitable Loop(ShowcaseStage s)
        {
            await s.Academy();
            s.SkipTo("ReleaseGateWinch");
            await s.Put(CourtyardBuilder.WestGate + new Vector3(3f, 0f, 0f), 90f);
            await Sec(1f); // the checkpoint
            s.Wake("Guard_Courtyard_A", "Guard_Courtyard_B", "Guard_Courtyard_Tower");
            await s.Put(new Vector3(-3f, 0f, 44f), 90f);
            await s.Until(() => s.Check.Health.Current < s.Check.Health.Max * 0.55f, 40f);
            s.Film.Start("loop.death");
            await s.Until(() => s.Check.Health.IsDead, 40f);
            await Sec(2.4f);
            var old = Object.FindFirstObjectByType<GameStateManager>();
            await s.Press(GamepadButton.South, 0.2f);
            for (int i = 0; i < 200 && old != null; i++) await Frames(1);
            await Frames(2);
            s.Join();
            await Sec(3f);
            s.Film.Stop();

            s.Wake();
            s.Film.Start("loop.pause");
            await Sec(0.8f);
            await s.Press(GamepadButton.Start, 1.2f);
            for (int i = 0; i < 3; i++) await s.Press(GamepadButton.DpadDown, 0.4f);
            for (int i = 0; i < 3; i++) await s.Press(GamepadButton.DpadUp, 0.3f);
            await s.Press(GamepadButton.South, 1f);
            s.Film.Stop();
        }

        // The game plays itself: the small button in the main menu.
        public static async Awaitable Demo(ShowcaseStage s)
        {
            await s.MainMenu();
            s.Film.Start("demo.button");
            await Sec(0.5f);
            await s.FocusOn("DemoButton", pause: 0.3f);
            await Sec(0.5f);
            await s.Press(GamepadButton.South, 0.5f);
            for (int i = 0; i < 300 && SceneManager.GetActiveScene().name != "Academy"; i++) await Frames(1);
            await Sec(2f);
            s.Film.Stop();
            Keyboard keys = InputSystem.AddDevice<Keyboard>("ShowcaseKeyboard");
            try
            {
                var prologue = Object.FindFirstObjectByType<PrologueDirector>();
                for (int i = 0; i < 20 && prologue.IsPlaying; i++)
                {
                    InputSystem.QueueStateEvent(keys, new KeyboardState(Key.Enter));
                    await Sec(0.3f);
                    InputSystem.QueueStateEvent(keys, new KeyboardState());
                    await Sec(0.5f);
                }
                s.Film.Log.Attach();
                s.Film.Start("demo.play");
                await Sec(24f);
                s.Film.Stop();
            }
            finally
            {
                InputSystem.RemoveDevice(keys);
            }
            await SceneManager.LoadSceneAsync("MainMenu"); // ends the demo
            await Sec(0.5f);
        }

        public static async Awaitable Films(ShowcaseStage s)
        {
            await s.Academy(films: true);
            var prologue = Object.FindFirstObjectByType<PrologueDirector>();
            s.Film.Start("film.opening");
            await s.Until(() => !prologue.IsFilm, 80f);
            s.Film.Start("film.lecture");
            await s.Until(() => !prologue.IsPlaying, 90f);
            s.Film.Stop();
            await Sec(0.6f);
            s.Film.Start("loop.lens"); // the first objective: the lens in the book
            await s.DoObjective();
            await Sec(2f);
            s.Film.Stop();
            await s.Put(new Vector3(9.5f, 0f, -4.2f), 270f);
            s.Film.Start("loop.mask");
            await s.DoObjective();
            await Sec(4.5f);
            s.Film.Stop();
        }

        public static async Awaitable LectureInGerman(ShowcaseStage s)
        {
            Languages.Select(Language.German);
            await s.Academy(films: true);
            await s.Until(s.SkipFilm, 10f);
            s.Film.Start("film.lecture_de");
            await Sec(14f);
            s.Film.Stop();
        }

        public static async Awaitable Closing(ShowcaseStage s)
        {
            await s.Academy();
            while (s.Objectives.Current != null)
            {
                s.Objectives.Complete(s.Objectives.Current);
                if (s.Objectives.Current != null) await Sec(0.15f);
            }
            var game = Object.FindFirstObjectByType<GameStateManager>();
            s.Film.Start("film.closing");
            await s.Until(() => game.State == GameState.Victory, 60f);
            await Sec(6f);
            s.Film.Stop();
            await Both(s, "newspaper");
        }
    }
}
