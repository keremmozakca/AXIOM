// VISION — answers "how well can I see the player right now?" with a number from 0 to 1.
// Three checks, cheapest first:
//   1. Distance: is the player inside the vision range? The range is halved while the player is in the
//      dark (outside every LightZone and searchlight beam), so shadows really hide.
//   2. Angle:    is the player inside the vision cone (e.g. 110°, so 55° each side of forward)?
//   3. Line of sight: three Linecasts from the eye to the player's head, chest and feet.
//      Only Environment and VisionBlocker layers block sight (walls, hedges, smoke), not other NPCs.
// Visibility = (points seen / 3) × crouch multiplier. 2 of 3 points seen = partly hidden behind cover.
// The brain calls Sense() once per frame; the cone is drawn as a gizmo for the demo.
// CanSeePoint uses the same three checks for anything else worth noticing (a knocked-out body).
using Axiom.Player;
using UnityEngine;

namespace Axiom.AI
{
    public class VisionSensor : MonoBehaviour
    {
        [SerializeField] private PerceptionProfile profile;
        [SerializeField] private Transform eye;
        [SerializeField] private StealthTarget target;
        [Tooltip("Layers that block sight. Environment + VisionBlocker.")]
        [SerializeField] private LayerMask occlusionMask;

        public float Visibility { get; private set; }
        public bool CanSeeTarget => Visibility > 0f;
        public float DistanceToTarget { get; private set; }
        public float RangeMultiplier { get; set; } = 1f; // grows after an empty search
        public float LightMultiplier => target == null || target.IsLit ? 1f : profile.darkRangeMultiplier;
        public float CurrentRange => profile.visionRange * RangeMultiplier * LightMultiplier;

        private readonly Vector3[] sightPoints = new Vector3[StealthTarget.SightPointCount];

        public void Sense()
        {
            Visibility = 0f;
            DistanceToTarget = Vector3.Distance(eye.position, target.Position);
            if (target.IsDead) return;

            // 1. Distance
            if (DistanceToTarget > CurrentRange) return;

            // 2. Angle (measured on the ground plane, so looking up or down does not matter)
            Vector3 toTarget = target.Position - transform.position;
            toTarget.y = 0f;
            if (Vector3.Angle(transform.forward, toTarget) > profile.visionAngle * 0.5f) return;

            // 3. Line of sight to head, chest and feet
            target.GetSightPoints(sightPoints);
            int seen = 0;
            foreach (Vector3 point in sightPoints)
                if (!Physics.Linecast(eye.position, point, occlusionMask, QueryTriggerInteraction.Ignore)) seen++;

            float multiplier = target.IsCrouching ? profile.crouchVisibility : 1f;
            Visibility = (float)seen / sightPoints.Length * multiplier;
        }

        // Same cone and walls as for the player, one line of sight; a point in the dark is seen at the dark range.
        public bool CanSeePoint(Vector3 point, bool lit)
        {
            float range = profile.visionRange * RangeMultiplier * (lit ? 1f : profile.darkRangeMultiplier);
            if (Vector3.Distance(eye.position, point) > range) return false;
            Vector3 toPoint = point - transform.position;
            toPoint.y = 0f;
            if (Vector3.Angle(transform.forward, toPoint) > profile.visionAngle * 0.5f) return false;
            return !Physics.Linecast(eye.position, point, occlusionMask, QueryTriggerInteraction.Ignore);
        }

        private void OnDrawGizmos()
        {
            if (profile == null || eye == null) return;
            Gizmos.color = Visibility > 0f ? new Color(1f, 0.3f, 0.2f) : new Color(1f, 1f, 1f, 0.6f);
            float range = CurrentRange;
            float half = profile.visionAngle * 0.5f;
            Vector3 origin = eye.position;
            Vector3 previous = origin + Quaternion.Euler(0f, -half, 0f) * transform.forward * range;
            Gizmos.DrawLine(origin, previous);
            const int segments = 16;
            for (int i = 1; i <= segments; i++)
            {
                float angle = Mathf.Lerp(-half, half, i / (float)segments);
                Vector3 next = origin + Quaternion.Euler(0f, angle, 0f) * transform.forward * range;
                Gizmos.DrawLine(previous, next);
                previous = next;
            }
            Gizmos.DrawLine(origin, previous);
        }
    }
}
