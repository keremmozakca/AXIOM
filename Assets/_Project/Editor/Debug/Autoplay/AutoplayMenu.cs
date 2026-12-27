// AUTOPLAY — Play-mode test tool. Menu: AXIOM/Debug/Autoplay/...
//   Sneak (new game) / Rush (new game) : start from the beginning and play to the victory screen without a person.
//   Sneak (from the main menu)         : the same run, but it opens the main menu and presses Start itself.
//   Sneak And Die At Every Checkpoint   : tests the seven restarts, and Continue in the main menu.
//   Sneak From Here                    : the same from the current spot and objective.
//   Stop                               : give the controls back.
// It drives the real player with a virtual gamepad (AutoplayPad) towards the current objective (AutoplayGoals), so walls,
// doors, stairs, interaction, guards, damage, Game Over and checkpoints are all the real thing. Results go to the
// Console ("[AUTOPLAY]") and Screenshots/Autoplay. The player itself is in Scripts/Autoplay: the main menu's demo uses it, too.
using Axiom.Autoplay;
using Axiom.Core;
using Axiom.Core.Objectives;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Axiom.EditorTools
{
    public static class AutoplayMenu
    {
        private const string Root = "AXIOM/Debug/Autoplay/";
        private const string LastPassedKey = "axiom.autoplay.lastCheckpoint"; // SessionState: kept until the Editor closes

        private static AutoplayPad pad;
        private static AutoplayPilot pilot;

        [MenuItem(Root + "Sneak (new game)")]
        private static void Sneak() => Begin(rush: false, newGame: true);

        [MenuItem(Root + "Rush (new game)")]
        private static void Rush() => Begin(rush: true, newGame: true);

        [MenuItem(Root + "Sneak (from the main menu)")]
        private static void SneakFromMainMenu() => Begin(rush: false, newGame: false, loadsMenu: true);

        [MenuItem(Root + "Sneak And Die At Every Checkpoint")]
        private static void DieAtCheckpoints() => Begin(rush: false, newGame: true, checkCheckpoints: true);

        [MenuItem(Root + "Continue And Die At Later Checkpoints")]
        private static void DieAtLaterCheckpoints()
        {
            // Pressing Play in Academy already saved the first checkpoint over the real one: put it back.
            string saved = SessionState.GetString(LastPassedKey, "library");
            PlayerPrefs.SetString(CheckpointManager.SaveKey, saved);
            PlayerPrefs.SetInt(ObjectiveManager.SaveKey, SessionState.GetInt(ObjectiveManager.SaveKey, 6));
            Begin(rush: false, newGame: false, checkCheckpoints: true, saved, loadsMenu: true);
        }

        [MenuItem(Root + "Sneak From Here")]
        private static void SneakFromHere() => Begin(rush: false, newGame: false);

        [MenuItem(Root + "Stop")]
        private static void Stop()
        {
            EditorApplication.update -= Tick;
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            pad?.Dispose();
            pad = null;
            pilot = null;
        }

        private static CheckpointManager oldScene; // destroyed (null) once the next scene is loaded

        private static void Begin(bool rush, bool newGame, bool checkCheckpoints = false, string savedCheckpoint = null, bool loadsMenu = false)
        {
            Stop();
            oldScene = loadsMenu || newGame ? Object.FindFirstObjectByType<CheckpointManager>() : null;
            if (loadsMenu) SceneManager.LoadScene("MainMenu");
            else if (newGame) oldScene.ReloadFromStart();
            pad = new AutoplayPad();
            var log = new AutoplayLog(pictures: true);
            AutoplayCheckpointCheck check = checkCheckpoints ? new AutoplayCheckpointCheck(log, savedCheckpoint) : null;
            if (check != null) check.Passed += RememberCheckpoint;
            pilot = new AutoplayPilot(pad, log, rush, checkpointCheck: check);
            EditorApplication.update += Tick;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            Debug.Log($"[AUTOPLAY] started ({(rush ? "rush" : "sneak")})");
        }

        private static void RememberCheckpoint(string id)
        {
            SessionState.SetString(LastPassedKey, id);
            SessionState.SetInt(ObjectiveManager.SaveKey, PlayerPrefs.GetInt(ObjectiveManager.SaveKey, 0));
        }

        private static void Tick()
        {
            if (pad.IsDisposed) // a check has started and has taken the controls
            {
                Stop();
                return;
            }
            if (oldScene != null) return; // the scene is loaded at the end of the frame: the pilot must not act before it
            pilot.Tick();
            pad.Send();
            if (pilot.IsDone) Stop();
        }

        private static void OnPlayModeChanged(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.ExitingPlayMode) Stop();
        }

        [MenuItem(Root + "Sneak (new game)", true)]
        [MenuItem(Root + "Rush (new game)", true)]
        [MenuItem(Root + "Sneak (from the main menu)", true)]
        [MenuItem(Root + "Sneak And Die At Every Checkpoint", true)]
        [MenuItem(Root + "Continue And Die At Later Checkpoints", true)]
        [MenuItem(Root + "Sneak From Here", true)]
        [MenuItem(Root + "Stop", true)]
        private static bool OnlyInPlayMode() => Application.isPlaying;
    }
}
