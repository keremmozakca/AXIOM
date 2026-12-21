// AMBIENT ZONE — a looping 2D sound bed for one area (the courtyard's wind and crickets, a hall's room tone).
// A trigger box around the area: when the player walks in, the loop fades up to its volume; when they leave, it
// fades out. Neighbouring zones overlap a little at the doors, so one bed blends into the next.
// Driven only by OnTriggerEnter / OnTriggerExit; the zone has a kinematic Rigidbody so the trigger also reports a
// player who starts inside it (the Amphitheatre at the start of the game). The fade runs in a coroutine.
using System.Collections;
using UnityEngine;

namespace Axiom.Audio
{
    [RequireComponent(typeof(BoxCollider))]
    public class AmbientZone : MonoBehaviour
    {
        [SerializeField] private AudioSource source;
        [SerializeField, Range(0f, 1f)] private float volume = 0.3f;
        [SerializeField, Min(0.1f)] private float fadeSeconds = 2f;
        [Tooltip("Layer of the player's collider.")]
        [SerializeField] private LayerMask playerLayers;

        private void Awake()
        {
            source.volume = 0f;
            source.Stop();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!IsPlayer(other)) return;
            if (!source.isPlaying) source.Play();
            FadeTo(volume);
        }

        private void OnTriggerExit(Collider other)
        {
            if (IsPlayer(other)) FadeTo(0f);
        }

        private bool IsPlayer(Collider other) => (playerLayers.value & (1 << other.gameObject.layer)) != 0;

        private void FadeTo(float target)
        {
            StopAllCoroutines();
            StartCoroutine(Fade(target));
        }

        private IEnumerator Fade(float target)
        {
            float start = source.volume;
            for (float t = 0f; t < fadeSeconds; t += Time.deltaTime)
            {
                source.volume = Mathf.Lerp(start, target, t / fadeSeconds);
                yield return null;
            }
            source.volume = target;
            if (target <= 0f) source.Stop();
        }
    }
}
