// DEMO CHECK — "Play a Demo" in the main menu. Menu: AXIOM/Debug/Check Demo (Play mode, about a minute).
//   1. with a made-up saved game, the button starts the demo: the opening film plays and is not skipped by itself;
//   2. after the person's Enter the player walks and finishes objectives without a person;
//   3. Esc pauses it and the menu stays still, Resume goes on;
//   4. Main Menu ends it: the saved game and the difficulty are as before, Continue can be pressed, the virtual gamepad is gone.
// "Check Demo (to the Victory)" watches the whole demo with its films (about 7 minutes): it ends with the newspaper, whose buttons
// belong to the person again.
// Pictures: Screenshots/LevelShots/42_Demo_... The person's real saved values are put back at the end. Editor-only.
using System;
using System.Linq;
using Axiom.Autoplay;
using Axiom.Core;
using Axiom.Core.Objectives;
using Axiom.Player;
using Axiom.Story;
using Axiom.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Axiom.EditorTools
{
    public static class DemoCheck
    {
        private const string TestCheckpoint = "library";
        private const int TestObjective = 6, TestLevel = 2;

        private static Keyboard keys;

        [MenuItem("AXIOM/Debug/Check Demo")]
        private static void Short() => Run(toTheVictory: false);

        [MenuItem("AXIOM/Debug/Check Demo (to the Victory)")]
        private static void Whole() => Run(toTheVictory: true);

        private static async void Run(bool toTheVictory)
        {
            new AutoplayPad().Dispose(); // stops an automatic run
            Application.runInBackground = true;
            var difficulty = AssetDatabase.LoadAssetAtPath<DifficultySettings>("Assets/_Project/Data/Difficulty/DifficultySettings.asset");
            string checkpoint = PlayerPrefs.GetString(CheckpointManager.SaveKey, string.Empty);
            int objective = PlayerPrefs.GetInt(ObjectiveManager.SaveKey, 0), level = difficulty.SelectedIndex;
            keys = InputSystem.AddDevice<Keyboard>("CheckKeyboard");
            try
            {
                PlayerPrefs.SetString(CheckpointManager.SaveKey, TestCheckpoint);
                PlayerPrefs.SetInt(ObjectiveManager.SaveKey, TestObjective);
                difficulty.Select(TestLevel);
                await SceneManager.LoadSceneAsync("MainMenu");
                await Real(1.5f);
                await Picture("Menu");
                Click(Find("DemoButton"));
                if (toTheVictory) await PlaysToTheVictory();
                else
                {
                    await StartsAndPlays();
                    await Pauses();
                    await Press(Key.Escape);
                }
                await EndsInTheMenu(difficulty, toTheVictory);
            }
            catch (Exception e)
            {
                PlayCheck.Report("the check itself", false, e.ToString());
            }
            finally
            {
                InputSystem.RemoveDevice(keys);
                if (checkpoint.Length > 0) PlayerPrefs.SetString(CheckpointManager.SaveKey, checkpoint);
                else PlayerPrefs.DeleteKey(CheckpointManager.SaveKey);
                PlayerPrefs.SetInt(ObjectiveManager.SaveKey, objective);
                difficulty.Select(level);
                Application.runInBackground = false; // the project's setting
                Debug.Log("[CHECK] end of report");
            }
        }

        private static async Awaitable StartsAndPlays()
        {
            await Until(() => SceneManager.GetActiveScene().name == "Academy", 15f);
            await Real(7f);
            var prologue = Object.FindFirstObjectByType<PrologueDirector>();
            PlayCheck.Report("the opening film plays, the demo does not skip it", prologue != null && prologue.IsFilm, "7 s after the start");
            await Picture("Film");
            for (int i = 0; i < 10 && prologue.IsPlaying; i++) await Press(Key.Enter);
            var objectives = Object.FindFirstObjectByType<ObjectiveManager>();
            ObjectiveData first = objectives.Current;
            float seconds = await Until(() => objectives.Current != first, 25f);
            PlayCheck.Report("it plays without a person", objectives.Current != first, $"{first.name} done after {seconds:0} s");
        }

        private static async Awaitable Pauses()
        {
            var game = Object.FindFirstObjectByType<GameStateManager>();
            Transform player = Object.FindFirstObjectByType<PlayerHealth>().transform;
            await Until(() => player.GetComponent<PlayerMotor>().CurrentSpeed > 1f, 10f); // in the middle of a walk
            await Picture("Playing");
            await Press(Key.Escape);
            GameObject focus = EventSystem.current.currentSelectedGameObject;
            Vector3 stopped = player.position;
            await Real(2f);
            PlayCheck.Report("Esc pauses it and the menu stays still", game.State == GameState.Paused && player.position == stopped &&
                focus != null && EventSystem.current.currentSelectedGameObject == focus, $"state {game.State}, focus {(focus != null ? focus.name : "none")}");
            await Picture("Paused");
            await Press(Key.Escape);
            await Until(() => (player.position - stopped).magnitude > 1f, 12f);
            PlayCheck.Report("Resume goes on with the demo", (player.position - stopped).magnitude > 1f, $"{(player.position - stopped).magnitude:0.0} m walked");
        }

        private static async Awaitable PlaysToTheVictory()
        {
            await Until(() => SceneManager.GetActiveScene().name == "Academy", 15f);
            var game = Object.FindFirstObjectByType<GameStateManager>();
            bool film = false;
            // After a death the scene is loaded again: look for the new manager then.
            float seconds = await Until(() =>
            {
                if (game == null) game = Object.FindFirstObjectByType<GameStateManager>();
                if (game != null && game.State == GameState.Closing) film = true;
                return game != null && game.State == GameState.Victory;
            }, 900f);
            await Real(1f);
            PlayCheck.Report("the demo reaches the victory screen through the closing film", film && game != null && game.State == GameState.Victory, $"{seconds:0} s");
            PlayCheck.Report("then the person has the controls again", Object.FindFirstObjectByType<DemoPlayer>() == null, "");
            await Picture("Victory");
        }

        private static async Awaitable EndsInTheMenu(DifficultySettings difficulty, bool afterVictory)
        {
            MenuPanel panel = afterVictory ? Object.FindFirstObjectByType<VictoryView>() : Object.FindFirstObjectByType<PauseMenuView>();
            Click(panel.GetComponentsInChildren<UnityEngine.UI.Button>().First(b => b.name == "MainMenuButton"));
            await Until(() => SceneManager.GetActiveScene().name == "MainMenu", 15f);
            await Real(4f); // the test pilot would press Start by now
            bool still = SceneManager.GetActiveScene().name == "MainMenu" && Object.FindFirstObjectByType<MainMenuView>().GetComponent<CanvasGroup>().alpha > 0.5f;
            PlayCheck.Report("Main Menu ends the demo", still && Object.FindObjectsByType<DemoPlayer>(FindObjectsSortMode.None).Length == 1
                && !InputSystem.devices.Any(d => d.name.StartsWith("AutoplayPad")), $"scene {SceneManager.GetActiveScene().name}");
            string checkpoint = PlayerPrefs.GetString(CheckpointManager.SaveKey, "none");
            int objective = PlayerPrefs.GetInt(ObjectiveManager.SaveKey, 0);
            PlayCheck.Report("the saved game and the difficulty are as before", checkpoint == TestCheckpoint && objective == TestObjective &&
                difficulty.SelectedIndex == TestLevel && Find("ContinueButton").interactable, $"checkpoint {checkpoint}, objective {objective}, level {difficulty.SelectedIndex}");
        }

        private static UnityEngine.UI.Button Find(string name) =>
            Object.FindObjectsByType<UnityEngine.UI.Button>(FindObjectsSortMode.None).First(b => b.name == name);

        // As Enter on the focused button does it.
        private static void Click(UnityEngine.UI.Button button) =>
            ExecuteEvents.Execute(button.gameObject, new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);

        private static async Awaitable Press(Key key)
        {
            InputSystem.QueueStateEvent(keys, new KeyboardState(key));
            await Real(0.12f);
            InputSystem.QueueStateEvent(keys, new KeyboardState());
            await Real(0.5f);
        }

        private static async Awaitable<float> Until(Func<bool> condition, float longest)
        {
            float start = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - start < longest && !condition()) await Awaitable.NextFrameAsync();
            return Time.realtimeSinceStartup - start;
        }

        private static async Awaitable Real(float seconds) => await Until(() => false, seconds);

        private static async Awaitable Picture(string name)
        {
            ScreenCapture.CaptureScreenshot($"Screenshots/LevelShots/42_Demo_{name}.png");
            await Real(0.4f);
        }

        [MenuItem("AXIOM/Debug/Check Demo", true)]
        [MenuItem("AXIOM/Debug/Check Demo (to the Victory)", true)]
        private static bool OnlyInPlayMode() => Application.isPlaying;
    }
}
