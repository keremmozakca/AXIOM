// The streak of one bullet and the flash of light at the muzzle. A few of these lie disabled under Pools/VfxPool; Show()
// switches one on, a short line runs from the muzzle to the end of the shot, then it switches itself off again.
// Only a picture: the shot itself is decided at once in GuardAttackState.
using UnityEngine;

namespace Axiom.VFX
{
    public class BulletTracer : MonoBehaviour
    {
        [SerializeField] private LineRenderer line;
        [SerializeField] private Light flash;
        [Tooltip("Metres per second. Slower than a real bullet, so the eye can follow it.")]
        [SerializeField, Min(1f)] private float speed = 110f;
        [SerializeField, Min(0.1f)] private float length = 2.5f;
        [SerializeField, Min(0f)] private float flashSeconds = 0.06f;

        private Vector3 start;
        private Vector3 direction;
        private float distance;
        private float shownAt;

        public void Show(Vector3 from, Vector3 to)
        {
            start = from;
            distance = Vector3.Distance(from, to);
            direction = (to - from) / Mathf.Max(distance, 0.01f);
            shownAt = Time.time;
            flash.transform.position = from;
            flash.enabled = true;
            gameObject.SetActive(true);
            Draw(0f);
        }

        private void Update()
        {
            float age = Time.time - shownAt;
            Draw(age * speed);
            flash.enabled = age < flashSeconds;
            if (age * speed - length > distance && !flash.enabled) gameObject.SetActive(false);
        }

        private void Draw(float head)
        {
            line.SetPosition(0, start + direction * Mathf.Clamp(head - length, 0f, distance));
            line.SetPosition(1, start + direction * Mathf.Min(head, distance));
        }
    }
}
