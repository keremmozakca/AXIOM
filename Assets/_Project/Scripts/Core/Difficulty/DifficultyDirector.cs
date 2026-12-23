// Puts the chosen difficulty into force (on "Systems" in the Academy): when the scene loads, which covers a new game,
// Continue and every restart, and whenever a checkpoint is reached. Runs before everything that reads the difficulty.
using Axiom.World;
using UnityEngine;

namespace Axiom.Core
{
    [DefaultExecutionOrder(-200)]
    public class DifficultyDirector : MonoBehaviour
    {
        [SerializeField] private DifficultySettings difficulty;
        [SerializeField] private CheckpointManager checkpoints;

        private void Awake() => Apply();

        private void OnEnable() => checkpoints.CheckpointReached += OnCheckpointReached;

        private void OnDisable() => checkpoints.CheckpointReached -= OnCheckpointReached;

        private void OnCheckpointReached(Checkpoint checkpoint) => Apply();

        private void Apply()
        {
            difficulty.Apply();
            Debug.Log($"[AXIOM] Difficulty: {difficulty.Active.displayName}");
        }
    }
}
