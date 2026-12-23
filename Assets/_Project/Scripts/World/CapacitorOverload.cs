// CAPACITOR OVERLOAD — the HELIOS capacitor's control console (OVERLOAD CAPACITOR, hold E).
// Using it starts an overload that builds for overloadSeconds: the capacitor's light flickers harder and
// harder. Then it blows: a loud Machinery noise (every guard in noiseRadius comes to look), the glowing bands
// and the light die for good (liveVisuals off), and the objective is completed, which opens the tower door.
// The player has those seconds to get away from the console.
// After a checkpoint reload (objective reported with instant = true) the capacitor is simply shown dead.
// The blast shakes the camera (a Cinemachine impulse that fades with distance).
using Axiom.Audio;
using Axiom.Core;
using Axiom.Core.Events;
using Axiom.Core.Objectives;
using Unity.Cinemachine;
using UnityEngine;

namespace Axiom.World
{
    public class CapacitorOverload : MonoBehaviour, IInteractable
    {
        [SerializeField] private ObjectiveManager objectives;
        [SerializeField] private ObjectiveData objective;
        [SerializeField] private string promptKey = "prompt.overload";
        [SerializeField] private Transform focusPoint;
        [Tooltip("Glowing bands and lights of the live capacitor (switched off when it blows).")]
        [SerializeField] private GameObject liveVisuals;
        [SerializeField] private Light capacitorLight;
        [SerializeField] private CinemachineImpulseSource blastImpulse;
        [SerializeField, Min(0.5f)] private float overloadSeconds = 4f;
        [Tooltip("How much brighter the light gets at the peak of the overload.")]
        [SerializeField, Min(1f)] private float peakBrightness = 4f;

        [Header("Noise and sound")]
        [SerializeField] private NoiseEventChannel noiseChannel;
        [SerializeField, Min(0f)] private float noiseRadius = 30f;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private SoundSet overloadSound;
        [SerializeField] private SoundSet blastSound;

        public Vector3 Position => (focusPoint != null ? focusPoint : transform).position;
        public string PromptKey => promptKey;
        public bool CanInteract => !started && objectives.IsCurrent(objective);

        private bool started;
        private float t;
        private float baseIntensity;

        private void Awake()
        {
            baseIntensity = capacitorLight.intensity;
            objectives.ObjectiveCompleted += OnObjectiveCompleted;
            Interactables.Register(this);
            enabled = false;
        }

        // Registered in Awake and removed in OnDestroy (not OnEnable/OnDisable, and not Start, which never runs on
        // a disabled component): the component is off whenever the overload is not running.
        private void OnDestroy()
        {
            objectives.ObjectiveCompleted -= OnObjectiveCompleted;
            Interactables.Unregister(this);
        }

        public void Interact(GameObject interactor)
        {
            if (!CanInteract) return;
            started = true;
            t = 0f;
            enabled = true;
            if (overloadSound != null) overloadSound.PlayOn(audioSource);
            Debug.Log("[AXIOM] Capacitor overloading");
        }

        private void Update()
        {
            t += Time.deltaTime / overloadSeconds;
            float flicker = Mathf.PerlinNoise(Time.time * 18f, 0f);
            capacitorLight.intensity = baseIntensity * Mathf.Lerp(1f, peakBrightness, t) * Mathf.Lerp(0.6f, 1.2f, flicker);
            if (t < 1f) return;
            enabled = false;
            Blow();
        }

        private void Blow()
        {
            liveVisuals.SetActive(false);
            if (blastSound != null) blastSound.PlayOn(audioSource);
            if (blastImpulse != null) blastImpulse.GenerateImpulse();
            if (noiseChannel != null)
                noiseChannel.Raise(new NoiseEvent(transform.position, noiseRadius, NoiseType.Machinery, gameObject));
            Interactables.Unregister(this);
            objectives.Complete(objective);
        }

        private void OnObjectiveCompleted(ObjectiveData done, bool instant)
        {
            if (done != objective || !instant) return;
            started = true;
            liveVisuals.SetActive(false);
            Interactables.Unregister(this);
        }
    }
}
