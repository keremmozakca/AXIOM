// ZONE GATE — the locked door between two zones (Courtyard -> Library ...). It opens when its objective is done:
// the panel slides up over `seconds`, the NavMeshObstacle stops carving so guards can path through, and a loud
// Machinery noise goes out on the noise channel, so nearby guards come to look (opening a gate is a risk).
// After a checkpoint reload ObjectiveManager reports earlier objectives with instant = true: the gate then
// snaps open silently. Close() moves it back the same way (GateShutsBehindPlayer uses it). Update runs only while the panel is moving (the component switches itself off).
using Axiom.Audio;
using Axiom.Core.Events;
using Axiom.Core.Objectives;
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.World
{
    public class ZoneGate : MonoBehaviour
    {
        [SerializeField] private ObjectiveManager objectives;
        [Tooltip("The gate opens when this objective is completed.")]
        [SerializeField] private ObjectiveData opensAfter;
        [SerializeField] private Transform panel;
        [SerializeField] private NavMeshObstacle obstacle;
        [Tooltip("How far the panel moves when open (local space of the gate).")]
        [SerializeField] private Vector3 openOffset = new Vector3(0f, 5.2f, 0f);
        [SerializeField, Min(0.1f)] private float seconds = 3f;
        [Tooltip("Closing is quicker: nobody may slip back through.")]
        [SerializeField, Min(0.1f)] private float closeSeconds = 1.2f;

        [Header("Noise and sound")]
        [SerializeField] private NoiseEventChannel noiseChannel;
        [Tooltip("Guards within this radius (m) hear the gate open.")]
        [SerializeField, Min(0f)] private float noiseRadius = 14f;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private SoundSet openingSound;
        [SerializeField] private SoundSet openedSound;

        public bool IsOpen { get; private set; }

        private Vector3 closedPosition;
        private float t; // 0 = closed, 1 = open

        // Subscribed in Awake (not OnEnable): the component is switched off whenever the panel is not moving.
        private void Awake()
        {
            closedPosition = panel.localPosition;
            objectives.ObjectiveCompleted += OnObjectiveCompleted;
            enabled = false;
        }

        private void OnDestroy() => objectives.ObjectiveCompleted -= OnObjectiveCompleted;

        private void OnObjectiveCompleted(ObjectiveData objective, bool instant)
        {
            if (objective != opensAfter || IsOpen) return;
            IsOpen = true;
            obstacle.carving = false;
            obstacle.enabled = false;
            Move(instant);
            if (instant) return;
            if (noiseChannel != null)
                noiseChannel.Raise(new NoiseEvent(panel.position, noiseRadius, NoiseType.Machinery, gameObject));
        }

        // Guards can no longer path through from this moment, so nobody walks into the moving panel.
        public void Close(bool instant)
        {
            if (!IsOpen) return;
            IsOpen = false;
            obstacle.enabled = true;
            obstacle.carving = true;
            Move(instant);
        }

        private void Move(bool instant)
        {
            enabled = !instant;
            if (instant) Place(IsOpen ? 1f : 0f);
            else if (openingSound != null) openingSound.PlayOn(audioSource);
        }

        private void Place(float opened)
        {
            t = opened;
            panel.localPosition = Vector3.Lerp(closedPosition, closedPosition + openOffset, Mathf.SmoothStep(0f, 1f, t));
        }

        private void Update()
        {
            float end = IsOpen ? 1f : 0f;
            Place(Mathf.MoveTowards(t, end, Time.deltaTime / (IsOpen ? seconds : closeSeconds)));
            if (t != end) return;
            enabled = false;
            if (openedSound != null) openedSound.PlayOn(audioSource);
        }
    }
}
