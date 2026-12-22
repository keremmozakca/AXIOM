// SLEEPER CHECK — a guard who sees a colleague asleep on the floor (a Mesmer order) goes to him and wakes him up.
// A few times a second, while this guard is free: a sleeper in his view (the same cone, walls and light as for a body)
//   further away than wakeRange : walk over (ReceiveStimulus → Investigate);
//   within wakeRange            : shake him awake (GuardBrain.WakeUp); both go back to their work.
// No alarm is raised: he only thinks that his colleague dozed off. A knocked-out guard is GuardBodyDetector's business.
using Axiom.World;
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class GuardSleeperCheck : MonoBehaviour
    {
        [SerializeField] private GuardBrain brain;
        [SerializeField] private VisionSensor vision;
        [SerializeField, Min(0.05f)] private float checkInterval = 0.3f;
        [Tooltip("Close enough (m) to shake him awake.")]
        [SerializeField, Min(0.5f)] private float wakeRange = 2f;
        [SerializeField, Min(0f)] private float bodyHeight = 0.3f;

        private float nextCheckTime;

        private void Update()
        {
            if (Time.time < nextCheckTime) return;
            nextCheckTime = Time.time + checkInterval;
            if (!brain.CanAnswer) return;

            foreach (GuardBrain other in GuardSquad.Guards)
            {
                if (!other.IsAsleep) continue;
                Vector3 point = other.transform.position + Vector3.up * bodyHeight;
                bool near = (point - transform.position).sqrMagnitude <= wakeRange * wakeRange;
                if (!near && !vision.CanSeePoint(point, LightZone.IsLit(point))) continue;
                if (near) WakeUp(other);
                else if (!brain.IsHeadingTo(other.transform.position)) brain.ReceiveStimulus(other.transform.position);
                return;
            }
        }

        private void WakeUp(GuardBrain sleeper)
        {
            brain.Bark("Hey! On your feet!");
            brain.Log($"wakes {sleeper.name}");
            sleeper.WakeUp();
        }
    }
}
