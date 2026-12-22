// ACOUSTIC RESONATOR — one thrown resonator. It waits disabled in the scene's pool (Pools/ResonatorPool)
// until ResonatorThrower calls Launch. Then it is a normal Rigidbody: gravity and collisions are physics.
// On its FIRST impact it rings: it raises one Resonator noise event on the shared NoiseChannel (the same
// channel footsteps and gunshots use), and its light glows for Effect Duration. Guards whose HearingSensor
// hears the noise walk over to investigate it. After Lifetime seconds it disables itself, back in the pool.
using System.Collections;
using Axiom.Core.Events;
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.Gadgets
{
    [RequireComponent(typeof(Rigidbody))]
    public class AcousticResonator : MonoBehaviour
    {
        [SerializeField] private GadgetData data;
        [SerializeField] private NoiseEventChannel noiseChannel;
        [SerializeField] private Rigidbody body;
        [SerializeField] private Collider ownCollider;
        [Tooltip("Glows while ringing. Optional.")]
        [SerializeField] private Light ringLight;
        [Tooltip("Optional extra source. The ring itself is played by NoiseSoundPlayer from the Resonator noise event.")]
        [SerializeField] private AudioSource ringSound;

        public bool IsAvailable => !gameObject.activeSelf;

        private const float FloorReach = 4f; // m; higher than any crate or bookcase

        private bool hasRung;

        // ignore: the thrower's own collider, so the resonator does not bounce off the player's body.
        public void Launch(Vector3 position, Vector3 velocity, Collider ignore)
        {
            transform.SetPositionAndRotation(position, Random.rotation);
            hasRung = false;
            if (ringLight != null) ringLight.enabled = false;
            gameObject.SetActive(true);
            Physics.IgnoreCollision(ownCollider, ignore); // reset by Unity whenever the object is disabled

            body.linearVelocity = velocity;
            body.angularVelocity = Random.insideUnitSphere * 10f;
            StartCoroutine(ReturnToPoolLater());
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (hasRung) return;
            hasRung = true;
            Vector3 point = WalkableFloor(collision.GetContact(0).point);
            noiseChannel.Raise(new NoiseEvent(point, data.effectRadius, NoiseType.Resonator, gameObject));
            StartCoroutine(Ring());
        }

        // On top of a crate or against a wall the sound counts from the floor next to it: that is where a guard can go to look.
        private static Vector3 WalkableFloor(Vector3 point) =>
            NavMesh.SamplePosition(point, out NavMeshHit hit, FloorReach, NavMesh.AllAreas) ? hit.position : point;

        private IEnumerator Ring()
        {
            if (ringLight != null) ringLight.enabled = true;
            if (ringSound != null) ringSound.Play();
            yield return new WaitForSeconds(data.effectDuration);
            if (ringLight != null) ringLight.enabled = false;
        }

        private IEnumerator ReturnToPoolLater()
        {
            yield return new WaitForSeconds(data.lifetime);
            gameObject.SetActive(false); // also stops the coroutines on this object
        }
    }
}
