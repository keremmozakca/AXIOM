// VOLTA ARC — the lightning bolt of a Volta trap's discharge (GDD: "Volta arkı"). A LineRenderer child of the trap.
// Strike(target) draws a jagged line from the coil to the stunned guard's chest and re-draws it with new random
// kinks every flickerInterval until duration is over, so the bolt crackles instead of standing still.
// The trap's spark burst (a child ParticleSystem) plays at the guard's end.
using System.Collections;
using UnityEngine;

namespace Axiom.VFX
{
    [RequireComponent(typeof(LineRenderer))]
    public class VoltaArc : MonoBehaviour
    {
        [SerializeField] private LineRenderer line;
        [SerializeField] private ParticleSystem sparks;
        [Tooltip("Where the bolt starts (the top of the coil).")]
        [SerializeField] private Transform origin;
        [SerializeField, Min(3)] private int points = 12;
        [Tooltip("How far (m) the kinks may jump sideways at the middle of the bolt.")]
        [SerializeField, Min(0f)] private float jitter = 0.25f;
        [SerializeField, Min(0.01f)] private float flickerInterval = 0.04f;
        [SerializeField, Min(0.05f)] private float duration = 0.35f;

        private void Awake() => line.enabled = false;

        public void Strike(Vector3 target)
        {
            StopAllCoroutines();
            StartCoroutine(Crackle(target));
        }

        private IEnumerator Crackle(Vector3 target)
        {
            line.positionCount = points;
            line.enabled = true;
            if (sparks != null)
            {
                sparks.transform.position = target;
                sparks.Play(true);
            }
            var wait = new WaitForSeconds(flickerInterval);
            for (float t = 0f; t < duration; t += flickerInterval)
            {
                Draw(origin.position, target);
                yield return wait;
            }
            line.enabled = false;
        }

        // Points along the straight line, pushed sideways by a random amount that is largest in the middle.
        private void Draw(Vector3 from, Vector3 to)
        {
            for (int i = 0; i < points; i++)
            {
                float k = i / (points - 1f);
                float bulge = Mathf.Sin(k * Mathf.PI) * jitter;
                line.SetPosition(i, Vector3.Lerp(from, to, k) + Random.insideUnitSphere * bulge);
            }
        }

        private void OnDisable() => line.enabled = false; // the trap goes back to the pool mid-strike
    }
}
