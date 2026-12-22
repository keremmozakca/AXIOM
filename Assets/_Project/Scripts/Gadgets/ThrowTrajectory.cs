// Draws the throw arc with a LineRenderer while the player aims.
// It steps the same physics formula the Rigidbody will follow (position + velocity·t + ½·gravity·t²) and
// casts a short ray between every two points, so the line stops where the throw would first hit something.
// A small marker shows the landing spot. Show also reports the floor below that spot (a throw against a wall drops down),
// for the ring that shows who will hear it.
using UnityEngine;

namespace Axiom.Gadgets
{
    [RequireComponent(typeof(LineRenderer))]
    public class ThrowTrajectory : MonoBehaviour
    {
        [SerializeField] private LineRenderer line;
        [SerializeField] private Transform landingMarker;
        [Tooltip("Layers the arc can hit (walls, floor, props).")]
        [SerializeField] private LayerMask collisionMask;
        [SerializeField, Range(10, 120)] private int maxPoints = 60;
        [SerializeField, Min(0.01f)] private float timeStep = 0.05f;

        private Vector3[] points;

        private void Awake()
        {
            points = new Vector3[maxPoints];
            Hide();
        }

        // False = the arc ends in the air: no landing point in reach.
        public bool Show(Vector3 origin, Vector3 velocity, out Vector3 floor)
        {
            int count = 1;
            points[0] = origin;
            bool landed = false;
            floor = default;

            for (int i = 1; i < maxPoints; i++)
            {
                float t = i * timeStep;
                Vector3 next = origin + velocity * t + 0.5f * t * t * Physics.gravity;
                Vector3 previous = points[i - 1];
                if (Physics.Linecast(previous, next, out RaycastHit hit, collisionMask, QueryTriggerInteraction.Ignore))
                {
                    points[count++] = hit.point;
                    landingMarker.SetPositionAndRotation(hit.point + hit.normal * 0.02f,
                        Quaternion.FromToRotation(Vector3.up, hit.normal));
                    landed = true;
                    floor = FloorBelow(hit);
                    break;
                }
                points[count++] = next;
            }

            line.positionCount = count;
            line.SetPositions(points);
            line.enabled = true;
            landingMarker.gameObject.SetActive(landed);
            return landed;
        }

        private Vector3 FloorBelow(RaycastHit hit) =>
            Physics.Raycast(hit.point + hit.normal * 0.1f, Vector3.down, out RaycastHit ground, 20f, collisionMask, QueryTriggerInteraction.Ignore)
                ? ground.point
                : hit.point;

        public void Hide()
        {
            line.enabled = false;
            landingMarker.gameObject.SetActive(false);
        }
    }
}
