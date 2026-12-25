// BODY DETECTOR — GDD: a knocked-out guard who is seen raises the alarm.
// A few times a second it looks at the bodies nobody has reported yet (GuardTakedownTarget.UnreportedBodies).
// If this guard is awake and not already fighting, and it can see a body with the same cone and walls as for
// the player (a body outside every light zone is only seen at the dark range), it:
//   1. shouts and goes to investigate the body (ReceiveStimulus → Investigate),
//   2. radios every guard within the profile's radio radius to come and look too.
// A body under a canvas sheet (GuardBody.HideIn) has left the list: nobody finds it.
// Each body is reported only once, so one found body means one alarm, not one per guard per frame.
using Axiom.World;
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class GuardBodyDetector : MonoBehaviour
    {
        [SerializeField] private GuardBrain brain;
        [SerializeField] private VisionSensor vision;
        [Tooltip("Seconds between checks. Bodies hardly move, so a few checks per second are enough.")]
        [SerializeField, Min(0.05f)] private float checkInterval = 0.25f;
        [Tooltip("Height above the body's feet that the guard has to see (a body lies close to the floor).")]
        [SerializeField, Min(0f)] private float bodyHeight = 0.3f;

        private float nextCheckTime;

        private void Update()
        {
            if (Time.time < nextCheckTime) return;
            nextCheckTime = Time.time + checkInterval;
            if (brain.IsUnconscious || brain.IsInCombat) return;

            foreach (GuardTakedownTarget body in GuardTakedownTarget.UnreportedBodies)
            {
                Vector3 point = body.Position + Vector3.up * bodyHeight;
                if (!vision.CanSeePoint(point, LightZone.IsLit(point))) continue;
                Report(body);
                return; // the list just changed; the next body (if any) is checked next time
            }
        }

        private void Report(GuardTakedownTarget body)
        {
            body.MarkReported();
            brain.Log($"found a body at {body.Position}");
            brain.Bark("guard.alarm");
            brain.ReceiveStimulus(body.Position);
            brain.BroadcastAlert(body.Position);
        }
    }
}
