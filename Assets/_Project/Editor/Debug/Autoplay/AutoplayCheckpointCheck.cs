// AUTOPLAY CHECKPOINT CHECK — proves that every checkpoint works (Editor only).
// Each time the pilot reaches a checkpoint for the first time, the player is killed there; the pilot then presses
// "Restart from checkpoint" on the Game Over screen, and this class checks that the reloaded scene put the player back
// at that checkpoint. At the clock tower it goes to the main menu instead, so the pilot tests Continue as well.
using System.Collections.Generic;
using Axiom.Core;
using Axiom.Core.Objectives;
using Axiom.Player;
using Axiom.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Axiom.EditorTools.Autoplay
{
    public sealed class AutoplayCheckpointCheck
    {
        private const string ContinueCheckpoint = "tower";
        public const string LastPassedKey = "axiom.autoplay.lastCheckpoint";
        public const string ObjectiveIndexKey = "axiom.objectiveIndex"; // ObjectiveManager's own save key
        private const float SettleSeconds = 1.5f;

        private readonly AutoplayLog log;
        private readonly HashSet<string> tested = new HashSet<string>();
        private string expected; // the checkpoint the next scene load must bring back

        private bool continuing; // the next load goes through Continue in the main menu
        private bool menuOpened;

        // savedCheckpoint: start with Continue in the main menu and test only the checkpoints after this one.
        public AutoplayCheckpointCheck(AutoplayLog log, string savedCheckpoint = null)
        {
            this.log = log;
            if (string.IsNullOrEmpty(savedCheckpoint)) return;
            tested.Add(savedCheckpoint);
            expected = savedCheckpoint;
            continuing = true;
        }

        // The way back from the laboratory also leads through the library, past the service walk's checkpoint: go there first.
        public bool NeedsDetour(ObjectiveData objective, out Vector3 point)
        {
            point = default;
            if (objective == null || !objective.name.Contains("ReturnToCourtyard") || tested.Contains("servicewalk")) return false;
            foreach (Checkpoint checkpoint in Object.FindObjectsByType<Checkpoint>(FindObjectsSortMode.None))
                if (checkpoint.Id == "servicewalk") point = checkpoint.SpawnPoint.position;
            return true;
        }

        // True while the pilot has to choose Continue in the main menu.
        public bool WantsContinue => continuing;

        public void OnMenuOpened() => menuOpened = true;

        public void Tick(CheckpointManager checkpoints, PlayerHealth health)
        {
            if (continuing && !menuOpened) return; // still the old scene: the main menu loads next frame
            if (Time.timeSinceLevelLoad < 0.1f) return; // the scene's Start calls have not run yet
            if (expected != null) Verify(checkpoints, health); // at once, before the pilot walks away
            if (Time.timeSinceLevelLoad < SettleSeconds) return;
            Checkpoint current = checkpoints.Current;
            if (current == null || !tested.Add(current.Id)) return;

            expected = current.Id;
            continuing = current.Id == ContinueCheckpoint;
            menuOpened = false;
            if (continuing) SceneManager.LoadScene("MainMenu");
            else health.TakeDamage(health.Max * 10f, health.transform.position + Vector3.forward);
        }

        private void Verify(CheckpointManager checkpoints, PlayerHealth health)
        {
            string found = checkpoints.Current != null ? checkpoints.Current.Id : "none";
            float distance = checkpoints.Current != null
                ? Vector3.Distance(health.transform.position, checkpoints.Current.SpawnPoint.position) : -1f;
            if (found == expected)
            {
                SessionState.SetString(LastPassedKey, expected);
                SessionState.SetInt(ObjectiveIndexKey, PlayerPrefs.GetInt(ObjectiveIndexKey, 0));
            }
            bool ok = found == expected && distance < 1.5f && !health.IsDead;
            log.Write($"CHECKPOINT {expected}: {(ok ? "ok" : "FAILED")} (back at {found}, {distance:0.0} m from its spawn point)");
            expected = null;
            continuing = false;
        }
    }
}
