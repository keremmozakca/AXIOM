// VOLTA TRAP — GDD: "placed on the floor, it stuns the guard who steps into it". One of the pre-placed, disabled
// traps in Pools/VoltaPool. Place() puts it down; it arms after armDelay (the blue coil light flickers while armed).
// A guard (IStunnable, on the NPC layers) inside the trigger (GadgetData Effect Radius, 1.5 m) is stunned for
// Effect Duration x difficulty (7 s on Normal: time to reach him from 6 m away and take him down); the trap discharges with a flash and a crack (a short Machinery noise, so guards nearby
// hear it) and goes back to the pool. Trigger messages need a Rigidbody on one side: the trap has a kinematic one.
// The discharge draws a crackling arc to the guard (VoltaArc) and sends a camera impulse that fades with distance.
using System.Collections;
using Axiom.Audio;
using Axiom.Core;
using Axiom.Core.Events;
using Axiom.VFX;
using Unity.Cinemachine;
using UnityEngine;

namespace Axiom.Gadgets
{
    [RequireComponent(typeof(SphereCollider))]
    public class VoltaTrap : MonoBehaviour
    {
        [SerializeField] private GadgetData data;
        [Tooltip("Its level multiplies how long the guard lies.")]
        [SerializeField] private DifficultySettings difficulty;
        [SerializeField] private SphereCollider trigger;
        [Tooltip("Layers that can be stunned (the NPC layer).")]
        [SerializeField] private LayerMask targetLayers;
        [SerializeField, Min(0f)] private float armDelay = 0.6f;
        [SerializeField] private Light coilLight;
        [SerializeField] private Light flashLight;
        [SerializeField] private VoltaArc arc;
        [Tooltip("Camera shake of the discharge (dissipates with distance from the trap).")]
        [SerializeField] private CinemachineImpulseSource impulse;

        [Header("Noise and sound")]
        [SerializeField] private NoiseEventChannel noiseChannel;
        [SerializeField, Min(0f)] private float noiseRadius = 6f;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private SoundSet armSound;
        [SerializeField] private SoundSet zapSound;

        public bool IsAvailable => !gameObject.activeSelf;

        private float armedAt;
        private bool discharged;

        public void Place(Vector3 position, Quaternion rotation)
        {
            transform.SetPositionAndRotation(position, rotation);
            trigger.radius = data.effectRadius;
            armedAt = Time.time + armDelay;
            discharged = false;
            coilLight.enabled = true;
            flashLight.enabled = false;
            gameObject.SetActive(true);
            if (armSound != null) armSound.PlayOn(audioSource);
        }

        private void OnTriggerStay(Collider other)
        {
            if (discharged || Time.time < armedAt || (targetLayers.value & (1 << other.gameObject.layer)) == 0) return;
            if (!other.TryGetComponent(out IStunnable target) || !target.TryStun(data.effectDuration * difficulty.Active.voltaDuration)) return;
            discharged = true;
            StartCoroutine(Discharge(other.bounds.center));
        }

        private IEnumerator Discharge(Vector3 target)
        {
            if (arc != null) arc.Strike(target);
            if (impulse != null) impulse.GenerateImpulse();
            if (zapSound != null) zapSound.PlayOn(audioSource);
            if (noiseChannel != null)
                noiseChannel.Raise(new NoiseEvent(transform.position, noiseRadius, NoiseType.Machinery, gameObject));
            coilLight.enabled = false;
            flashLight.enabled = true;
            yield return new WaitForSeconds(0.25f);
            flashLight.enabled = false;
            yield return new WaitForSeconds(0.75f); // let the crack finish before the trap (and its audio) goes
            gameObject.SetActive(false);
        }
    }
}
