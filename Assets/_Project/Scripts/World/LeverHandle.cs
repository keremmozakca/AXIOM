// Swings a lever's handle from its rest angle to its pulled angle when the lever is used, with a latch sound.
// Runs its Update only while the handle is moving (the component switches itself off when done).
using Axiom.Audio;
using UnityEngine;

namespace Axiom.World
{
    public class LeverHandle : MonoBehaviour
    {
        [SerializeField] private ObjectiveInteractable lever;
        [SerializeField] private Transform handle;
        [SerializeField] private Vector3 pulledEuler = new Vector3(60f, 0f, 0f);
        [SerializeField, Min(0.05f)] private float seconds = 0.6f;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private SoundSet sound;

        private Quaternion from;
        private Quaternion to;
        private float t;

        private void Awake()
        {
            from = handle.localRotation;
            to = Quaternion.Euler(pulledEuler);
            enabled = false;
            lever.Used += OnUsed;
        }

        private void OnDestroy() => lever.Used -= OnUsed;

        private void OnUsed()
        {
            t = 0f;
            enabled = true;
            if (sound != null) sound.PlayOn(audioSource);
        }

        private void Update()
        {
            t += Time.deltaTime / seconds;
            handle.localRotation = Quaternion.Slerp(from, to, Mathf.SmoothStep(0f, 1f, t));
            if (t >= 1f) enabled = false;
        }
    }
}
