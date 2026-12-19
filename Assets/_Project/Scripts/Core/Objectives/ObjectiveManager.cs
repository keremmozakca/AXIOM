// OBJECTIVE MANAGER — the story's to-do list. Objectives are done strictly in order (the sequence array).
//   Complete(objective): called by a trigger or an interactable. Only the current objective counts, so an
//                        item used out of order cannot skip the story.
//   ObjectiveCompleted : fires per finished objective (gates open on it). `instant` is true when progress is
//                        restored after a reload, so a gate snaps open instead of playing its animation.
//   ObjectiveChanged   : fires with the new current objective (null when the list is done); the HUD types it.
//   ObjectiveProgressed: fires when a "collect several" objective (Count > 1) gets one step closer (1/3, 2/3).
//   AllCompleted       : fires once when the last objective is done (the roof escape): the game is won.
// Partial progress (2 of 3 notes) is not saved: after a reload the notes are back and the count starts at 0.
// Checkpoints: "Restart from checkpoint" reloads the scene. When a checkpoint is reached the current objective
// index is saved with it; after a reload at that checkpoint the index is restored, otherwise the list starts
// over. Runs after CheckpointManager (execution order) so CheckpointManager.Current is already known in Start.
using System;
using Axiom.World;
using UnityEngine;

namespace Axiom.Core.Objectives
{
    [DefaultExecutionOrder(100)]
    public class ObjectiveManager : MonoBehaviour
    {
        private const string SaveKey = "axiom.objectiveIndex";

        [SerializeField] private ObjectiveData[] sequence = Array.Empty<ObjectiveData>();
        [SerializeField] private CheckpointManager checkpoints;
        [SerializeField] private bool logChanges = true;

        public event Action<ObjectiveData> ObjectiveChanged;
        public event Action<ObjectiveData, bool> ObjectiveCompleted;
        public event Action<ObjectiveData, int> ObjectiveProgressed;
        public event Action AllCompleted;

        public ObjectiveData Current => index < sequence.Length ? sequence[index] : null;
        public int Progress => progress; // completions of the current objective so far

        private int index;
        private int progress;

        private void OnEnable() => checkpoints.CheckpointReached += OnCheckpointReached;

        private void OnDisable() => checkpoints.CheckpointReached -= OnCheckpointReached;

        private void Start()
        {
            int restored = checkpoints.Current != null ? PlayerPrefs.GetInt(SaveKey, 0) : 0;
            for (index = 0; index < restored && index < sequence.Length; index++)
                ObjectiveCompleted?.Invoke(sequence[index], true);
            Announce();
        }

        public bool IsCurrent(ObjectiveData objective) => objective != null && objective == Current;

        public void Complete(ObjectiveData objective)
        {
            if (!IsCurrent(objective)) return;
            progress++;
            if (progress < objective.Count)
            {
                if (logChanges) Debug.Log($"[AXIOM] Objective progress: {objective.name} {progress}/{objective.Count}");
                ObjectiveProgressed?.Invoke(objective, progress);
                return;
            }
            progress = 0;
            if (logChanges) Debug.Log($"[AXIOM] Objective done: {objective.name}");
            index++;
            ObjectiveCompleted?.Invoke(objective, false);
            Announce();
            if (index == sequence.Length) AllCompleted?.Invoke();
        }

        private void Announce()
        {
            if (logChanges) Debug.Log($"[AXIOM] Objective now: {(Current != null ? Current.name : "none (all done)")}");
            ObjectiveChanged?.Invoke(Current);
        }

        private void OnCheckpointReached(Checkpoint checkpointReached) => PlayerPrefs.SetInt(SaveKey, index);
    }
}
