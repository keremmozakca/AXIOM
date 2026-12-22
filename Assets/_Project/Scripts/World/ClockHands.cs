// The Clock Tower's hands (REDESIGN_PLAN §5.2, ClockFace_4m). The night starts at startTime (hours, 23.5 = 23:30)
// and the hands move with game time, timeScale times faster than real time. Both hands turn around the dial's
// axis (local Z); a positive angle is clockwise for someone looking at the dial.
using UnityEngine;

namespace Axiom.World
{
    public class ClockHands : MonoBehaviour
    {
        [SerializeField] private Transform hourHand;
        [SerializeField] private Transform minuteHand;
        [Tooltip("Time shown when the level starts, in hours (23.5 = 23:30).")]
        [SerializeField, Range(0f, 24f)] private float startTime = 23.5f;
        [Tooltip("1 = real time.")]
        [SerializeField, Min(0f)] private float timeScale = 1f;

        private void Update()
        {
            float hours = startTime + Time.time * timeScale / 3600f;
            hourHand.localRotation = Quaternion.AngleAxis(hours % 12f * 30f, Vector3.forward);
            minuteHand.localRotation = Quaternion.AngleAxis(hours % 1f * 360f, Vector3.forward);
        }
    }
}
