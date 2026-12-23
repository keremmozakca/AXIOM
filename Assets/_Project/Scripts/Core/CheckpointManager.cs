// CHECKPOINT MANAGER — remembers the last checkpoint the player reached and handles restarts.
// "Restart from checkpoint" reloads the whole scene, so every guard, door and pickup goes back to how it was
// placed in the editor (nothing has to be reset by hand). The checkpoint id survives the reload in a static
// field; in Start the player is moved to that checkpoint's spawn point.
// The id is also saved in PlayerPrefs, so the main menu's Continue button can use it.
using System;
using Axiom.Player;
using Axiom.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Axiom.Core
{
    public class CheckpointManager : MonoBehaviour
    {
        public const string SaveKey = "axiom.lastCheckpoint";

        [SerializeField] private Checkpoint[] checkpoints = Array.Empty<Checkpoint>();
        [SerializeField] private CharacterController player;
        [SerializeField] private PlayerCameraLook cameraLook;

        public Checkpoint Current { get; private set; }
        public event Action<Checkpoint> CheckpointReached;

        // Set just before a reload; read once in Start of the reloaded scene.
        private static string pendingCheckpointId;

        // True from the reload until Start: this load goes to a checkpoint, not to the beginning (GadgetBelt asks in Awake).
        public static bool StartsAtCheckpoint => !string.IsNullOrEmpty(pendingCheckpointId);

        // Statics are not cleared when Domain Reload is off in the Editor; clear them at every Play.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => pendingCheckpointId = null;

        public static bool HasSave => !string.IsNullOrEmpty(PlayerPrefs.GetString(SaveKey, string.Empty));

        // Main menu: "Continue" starts at the saved checkpoint, "Start" from the beginning.
        public static void ContinueFromSave() => pendingCheckpointId = PlayerPrefs.GetString(SaveKey, null);

        public static void StartNewGame()
        {
            pendingCheckpointId = null;
            PlayerPrefs.DeleteKey(SaveKey);
        }

        // After a victory there is nothing to continue: the main menu's Continue button disappears.
        public static void ClearSave() => StartNewGame();

        private void Awake()
        {
            foreach (Checkpoint checkpoint in checkpoints) checkpoint.Reached += OnCheckpointReached;
        }

        private void OnDestroy()
        {
            foreach (Checkpoint checkpoint in checkpoints)
                if (checkpoint != null) checkpoint.Reached -= OnCheckpointReached;
        }

        private void Start()
        {
            Checkpoint target = Find(pendingCheckpointId);
            pendingCheckpointId = null;
            if (target == null) return;
            Current = target;
            MovePlayerTo(target.SpawnPoint);
        }

        public void ReloadAtLastCheckpoint()
        {
            pendingCheckpointId = Current != null ? Current.Id : null;
            Reload();
        }

        public void ReloadFromStart()
        {
            pendingCheckpointId = null;
            Reload();
        }

        private static void Reload()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        // Checkpoints are listed in level order. Walking back into an earlier one must not undo progress.
        private void OnCheckpointReached(Checkpoint checkpoint)
        {
            if (Array.IndexOf(checkpoints, checkpoint) <= Array.IndexOf(checkpoints, Current)) return;
            Current = checkpoint;
            PlayerPrefs.SetString(SaveKey, checkpoint.Id);
            CheckpointReached?.Invoke(checkpoint);
        }

        private Checkpoint Find(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            foreach (Checkpoint checkpoint in checkpoints)
                if (checkpoint.Id == id) return checkpoint;
            return null;
        }

        // A CharacterController keeps its own copy of the position: switch it off while teleporting.
        private void MovePlayerTo(Transform spawn)
        {
            player.enabled = false;
            player.transform.SetPositionAndRotation(spawn.position, spawn.rotation);
            player.enabled = true;
            cameraLook.ResetView(spawn.eulerAngles.y);
        }
    }
}
