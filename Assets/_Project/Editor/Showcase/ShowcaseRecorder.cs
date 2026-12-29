// SHOWCASE RECORDER — plays every feature of the game and films it for the showcase video. Menu: AXIOM/Art/Record Showcase Scenes
// (it opens MainMenu, starts and ends Play mode itself). Which scenes: the words of Tools/showcase/scenes.txt.
// Everything is the real game: a virtual Xbox gamepad plays, the guards decide for themselves, only the places where people
// start are chosen. Pictures, sound and data: Screenshots/Showcase (see ShowcaseFilm). The cut is made by Tools/showcase.
// The saved game, the options, the language and the volumes of the person are put back at the end. Editor-only.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Axiom.Audio;
using Axiom.Core;
using Axiom.Core.Objectives;
using Axiom.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Axiom.EditorTools
{
    public static class ShowcaseRecorder
    {
        private const string List = "Tools/showcase/scenes.txt", Wanted = "Axiom.RecordShowcase";

        private static readonly Dictionary<string, Func<ShowcaseStage, Awaitable>> Scenes = new Dictionary<string, Func<ShowcaseStage, Awaitable>>
        {
            ["menu"] = ShowcaseMenus.Menu, ["language"] = ShowcaseMenus.LanguagePages, ["language_game"] = ShowcaseMenus.LanguageInGame,
            ["glyphs"] = ShowcaseMenus.Glyphs, ["loop"] = ShowcaseMenus.Loop, ["demo"] = ShowcaseMenus.Demo,
            ["films"] = ShowcaseMenus.Films, ["films_german"] = ShowcaseMenus.LectureInGerman, ["closing"] = ShowcaseMenus.Closing,
            ["sight"] = ShowcaseMinds.Sight, ["light"] = ShowcaseMinds.LightAndDark, ["hearing"] = ShowcaseMinds.Hearing, ["chase"] = ShowcaseMinds.Chase,
            ["body"] = ShowcaseMinds.Body, ["student"] = ShowcaseCivilians.Student, ["janitor"] = ShowcaseCivilians.Janitor, ["professors"] = ShowcaseCivilians.Professors, ["mesmer"] = ShowcaseMinds.Mesmer, ["tweak"] = ShowcaseMinds.Tweak,
            ["player"] = ShowcaseWorld.Player, ["level"] = ShowcaseWorld.Level, ["physics"] = ShowcaseWorld.Physics, ["volta"] = ShowcaseWorld.Volta,
            ["takedown"] = ShowcaseWorld.Takedown, ["audio"] = ShowcaseWorld.Music,
        };

        [MenuItem("AXIOM/Art/Record Showcase Scenes")]
        private static void Record()
        {
            if (Application.isPlaying || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
            foreach (GameObject left in Resources.FindObjectsOfTypeAll<GameObject>()) // of a recording that was broken off
                if (left != null && left.hideFlags == HideFlags.DontSave && (left.name is "ShowcaseLabel" or "ShowcaseInk" or "ShowcaseCamera")) UnityEngine.Object.DestroyImmediate(left);
            SessionState.SetBool(Wanted, true);
            SessionState.SetInt(Wanted + ".Workers", AssetDatabase.DesiredWorkerCount);
            AssetDatabase.DesiredWorkerCount = 0; // the idle import workers hold more than 2 GB; nothing is imported while filming
            AssetDatabase.ForceToDesiredWorkerCount();
            EditorApplication.EnterPlaymode();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void OnPlay()
        {
            if (!SessionState.GetBool(Wanted, false)) return;
            SessionState.EraseBool(Wanted);
            Application.runInBackground = true;
            Run();
        }

        private static async void Run()
        {
            string[] wanted = File.ReadAllLines(List).Select(l => l.Split('#')[0]).SelectMany(l => l.Split(' ')).Where(w => w.Length > 0).ToArray();
            PlayModeWindow.GetRenderingResolution(out uint width, out uint height);
            PlayModeWindow.SetCustomRenderingResolution(ShowcaseFilm.Width, ShowcaseFilm.Height, "AXIOM Showcase");
            LanguageSettings language = LocalizationSetupTool.LoadOrCreateSettings();
            var volume = AssetDatabase.LoadAssetAtPath<VolumeSettings>("Assets/_Project/Data/Audio/VolumeSettings.asset");
            var options = AssetDatabase.LoadAssetAtPath<PlayerOptions>("Assets/_Project/Data/Player/PlayerOptions.asset");
            Language spoken = language.Current;
            bool invert = options.InvertY;
            float look = options.LookSensitivity;
            int quality = options.Quality;
            float[] loud = Enumerable.Range(0, volume.Count).Select(volume.GetVolume).ToArray();
            string checkpoint = PlayerPrefs.GetString(CheckpointManager.SaveKey, "");
            int objective = PlayerPrefs.GetInt(ObjectiveManager.SaveKey, 0), level = DifficultyDebugMenu.Settings.SelectedIndex;
            var held = new List<InputDevice>(); // the person's own mouse and keys must not play along
            float started = Time.realtimeSinceStartup;
            var stage = new ShowcaseStage();
            EditorApplication.LockReloadAssemblies(); // a script that is saved meanwhile must not reload the running game
            try
            {
                foreach (InputDevice device in InputSystem.devices.ToArray())
                    if (device is Mouse or Keyboard && device.enabled) { InputSystem.DisableDevice(device); held.Add(device); }
                language.Select(Language.English);
                DifficultyDebugMenu.Settings.Select(1);
                options.SetInvertY(false);
                options.SetLookSensitivity(1f);
                foreach (string name in wanted)
                {
                    float from = Time.realtimeSinceStartup;
                    try
                    {
                        await Scenes[name](stage);
                    }
                    catch (Exception problem) when (Application.isPlaying)
                    {
                        Debug.LogException(problem);
                    }
                    stage.Film.Stop();
                    language.Select(Language.English);
                    Debug.Log($"[SHOWCASE] scene {name} took {Time.realtimeSinceStartup - from:0} s");
                }
            }
            finally
            {
                stage.Dispose();
                foreach (InputDevice device in held) InputSystem.EnableDevice(device);
                language.Select(spoken);
                DifficultyDebugMenu.Settings.Select(level);
                options.SetInvertY(invert);
                options.SetLookSensitivity(look);
                for (int i = 0; i < options.QualityCount && options.Quality != quality; i++) options.CycleQuality();
                for (int i = 0; i < loud.Length; i++) volume.SetVolume(i, loud[i]);
                if (checkpoint.Length > 0) PlayerPrefs.SetString(CheckpointManager.SaveKey, checkpoint);
                else PlayerPrefs.DeleteKey(CheckpointManager.SaveKey);
                PlayerPrefs.SetInt(ObjectiveManager.SaveKey, objective);
                PlayModeWindow.SetCustomRenderingResolution(width, height, $"{width} x {height}");
                AssetDatabase.DesiredWorkerCount = SessionState.GetInt(Wanted + ".Workers", 2);
                Application.runInBackground = false; // the project's setting
                EditorApplication.UnlockReloadAssemblies();
                Debug.Log($"[SHOWCASE] done in {Time.realtimeSinceStartup - started:0} s");
                EditorApplication.ExitPlaymode();
            }
        }
    }
}
