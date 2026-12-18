// Sweeps a searchlight left and right around the yaw it was placed with, on a smooth sine curve,
// like a soldier slowly turning the lamp. Put it on the searchlight's pivot; the Spot Light is a child or
// on the same object. Visual only for now: the beam does not raise suspicion by itself yet.
using UnityEngine;

namespace Axiom.World
{
    public class SearchlightSweep : MonoBehaviour
    {
        [Tooltip("Degrees the beam turns to each side of its starting direction.")]
        [SerializeField, Range(0f, 90f)] private float sweepAngle = 45f;
        [Tooltip("Seconds for one full left - right - left sweep.")]
        [SerializeField, Min(1f)] private float period = 12f;
        [Tooltip("Downward tilt of the beam in degrees.")]
        [SerializeField, Range(0f, 80f)] private float pitch = 18f;

        private float baseYaw;

        private void Awake()
        {
            baseYaw = transform.eulerAngles.y;
        }

        private void Update()
        {
            float phase = Time.time * (2f * Mathf.PI / period);
            float yaw = baseYaw + Mathf.Sin(phase) * sweepAngle;
            transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }
    }
}
