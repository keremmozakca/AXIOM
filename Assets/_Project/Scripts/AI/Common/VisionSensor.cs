// VISION — answers "how clearly can I see the player right now?" with one number, Visibility:
//   visibility = G · A · I · H · D                          (the whole formula is in Formula(), below)
//   G geometry : sight points seen / 3. Linecasts from the eye to head, chest and feet; walls, hedges and smoke
//                (Environment, VisionBlocker) block them, other NPCs do not.
//   A angle    : 1 straight ahead, falling to 0.6 at the edge of the cone; beyond it weak side vision (0.3, to 95°, 8 m).
//   I light    : 0.35 in the dark .. 1 in a lamp's light, with a soft edge (LightZone).
//   H motion   : crouched and still 0.3 · crouching 0.5 · standing still 0.6 · walking 1 · sprinting 1.4.
//   D distance : 1 - (d / range)². Falls smoothly to 0 at the range, so there is no line where he "pops" into view.
// Near sense: within 1.8 m, in front or beside, A and I count as 1 (you feel someone next to you, even in the dark).
// Straight behind him nothing counts: that is the takedown arc.
// SuspicionMeter multiplies the result by k (suspicionFillRate). The brain calls Sense() once per frame.
// CanSeePoint is a simpler yes/no for anything else worth noticing (a knocked-out body).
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
        public float CurrentRange => profile.visionRange * RangeMultiplier;

        private const float StillSpeed = 0.3f;  // m/s; slower than this counts as standing still
        private const float SprintSpeed = 3.5f; // m/s; faster than this counts as sprinting

        private readonly Vector3[] sightPoints = new Vector3[StealthTarget.SightPointCount];

        public void Sense()
        {
            Visibility = 0f;
            DistanceToTarget = Vector3.Distance(eye.position, target.Position);
            if (target.IsDead || DistanceToTarget > CurrentRange) return;

            // On the ground plane, so looking up or down does not matter.
            Vector3 toTarget = target.Position - transform.position;
            toTarget.y = 0f;
            float angle = Vector3.Angle(transform.forward, toTarget);
            bool near = toTarget.magnitude <= profile.nearRange && angle <= profile.nearAngle;
            float angleFactor = near ? 1f : AngleFactor(angle, DistanceToTarget);
            if (angleFactor <= 0f) return; // cheap checks first: the Linecasts only run when he can be seen at all

            float light = near ? 1f : Mathf.Lerp(profile.darkFactor, 1f, target.LightLevel);
            float result = Formula(SeenFraction(), angleFactor, light, MotionFactor(), DistanceToTarget / CurrentRange);
            Visibility = result >= profile.minVisibility ? result : 0f;
        }

        // G · A · I · H · D
        private static float Formula(float geometry, float angle, float light, float motion, float distance01) =>
            geometry * angle * light * motion * (1f - distance01 * distance01);

        private float AngleFactor(float angle, float distance)
        {
            float half = profile.visionAngle * 0.5f;
            if (angle <= half) return Mathf.Lerp(1f, profile.coneEdgeFactor, angle / half);
            return angle <= profile.sideAngle && distance <= profile.sideRange ? profile.sideFactor : 0f;
        }

        private float MotionFactor()
        {
            bool still = target.Speed < StillSpeed;
            if (target.IsCrouching) return still ? profile.crouchStillFactor : profile.crouchMoveFactor;
            if (still) return profile.standStillFactor;
            return target.Speed > SprintSpeed ? profile.sprintFactor : 1f;
        }

        private float SeenFraction()
        {
            target.GetSightPoints(sightPoints);
            int seen = 0;
            foreach (Vector3 point in sightPoints)
                if (!Physics.Linecast(eye.position, point, occlusionMask, QueryTriggerInteraction.Ignore)) seen++;
            return (float)seen / sightPoints.Length;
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

        // Is there a wall between two points? (SafePlaces: can AXIOM see this hiding place?)
        public bool IsBlocked(Vector3 from, Vector3 to) => Physics.Linecast(from, to, occlusionMask, QueryTriggerInteraction.Ignore);

        // How far he could see in a direction (yaw in degrees) before a wall. Used to find a sensible way to look (LookAround).
        public float FreeDistance(float yaw)
        {
            const float max = 10f;
            Vector3 origin = transform.position;
            origin.y = eye.position.y;
            Vector3 direction = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            return Physics.Raycast(origin, direction, out RaycastHit hit, max, occlusionMask, QueryTriggerInteraction.Ignore) ? hit.distance : max;
        }

        // White/red = clear cone, blue = side vision, orange = near sense.
        private void OnDrawGizmos()
        {
            if (profile == null || eye == null) return;
            float half = profile.visionAngle * 0.5f;
            Gizmos.color = Visibility > 0f ? new Color(1f, 0.3f, 0.2f) : new Color(1f, 1f, 1f, 0.6f);
            DrawArc(-half, half, CurrentRange);
            Gizmos.color = new Color(0.3f, 0.6f, 1f, 0.7f);
            DrawArc(half, profile.sideAngle, profile.sideRange);
            DrawArc(-profile.sideAngle, -half, profile.sideRange);
            Gizmos.color = new Color(1f, 0.6f, 0.1f, 0.9f);
            DrawArc(-profile.nearAngle, profile.nearAngle, profile.nearRange);
        }

        private void DrawArc(float from, float to, float range)
        {
            Vector3 origin = eye.position;
            Vector3 previous = origin + Quaternion.Euler(0f, from, 0f) * transform.forward * range;
            Gizmos.DrawLine(origin, previous);
            const int segments = 16;
            for (int i = 1; i <= segments; i++)
            {
                Vector3 next = origin + Quaternion.Euler(0f, Mathf.Lerp(from, to, i / (float)segments), 0f) * transform.forward * range;
                Gizmos.DrawLine(previous, next);
                previous = next;
            }
            Gizmos.DrawLine(origin, previous);
        }
    }
}
