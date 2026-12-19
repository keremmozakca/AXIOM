// VOLTA TRAP — GDD: "placed on the floor, it stuns the guard who steps into it". One of the pre-placed, disabled
// traps in Pools/VoltaPool. Place() puts it down; it arms after armDelay (the blue coil light flickers while armed).
// A guard (IStunnable, on the NPC layers) inside the trigger (GadgetData Effect Radius, 1.5 m) is stunned for
// Effect Duration (5 s); the trap discharges with a flash and a crack (a short Machinery noise, so guards nearby
// hear it) and goes back to the pool. Trigger messages need a Rigidbody on one side: the trap has a kinematic one.
using System.Collections;
using Axiom.Audio;
using Axiom.Core;
using Axiom.Core.Events;
using UnityEngine;

namespace Axiom.Gadgets
{
    [RequireComponent(typeof(SphereCollider))]
    public class VoltaTrap : MonoBehaviour
    {
        [SerializeField] private GadgetData data;
        [SerializeField] private SphereCollider trigger;
        [Tooltip("Layers that can be stunned (the NPC layer).")]
        [SerializeField] private LayerMask targetLayers;
        [SerializeField, Min(0f)] private float armDelay = 0.6f;
        [SerializeField] private Light coilLight;
        [SerializeField] private Light flashLight;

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
            if (!other.TryGetComponent(out IStunnable target) || !target.TryStun(data.effectDuration)) return;
            discharged = true;
            StartCoroutine(Discharge());
        }

        private IEnumerator Discharge()
        {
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
