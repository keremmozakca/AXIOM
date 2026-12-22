// A loop of waypoints placed in the scene. Each waypoint can have a wait time (the guard stops and looks around there) and a
// "Look At": what he watches while he stands there (a door, a window, a person). A route with a single waypoint is a post: the
// guard stays on it (GuardPostState). Drawn as a yellow loop in the Scene view, with a blue line to each Look At.
using System;
using UnityEngine;

namespace Axiom.AI
{
    public class PatrolRoute : MonoBehaviour
    {
        [Serializable]
        public struct Waypoint
        {
            public Transform point;
            [Min(0f)] public float waitSeconds;
            [Tooltip("What the guard watches here. Empty = straight on, the way he came.")]
            public Transform lookAt;
        }

        [SerializeField] private Waypoint[] waypoints = Array.Empty<Waypoint>();

        public int Count => waypoints.Length;
        public Vector3 GetPosition(int index) => waypoints[index].point.position;
        public float GetWait(int index) => waypoints[index].waitSeconds;

        // The direction (yaw in degrees) from `from` to the waypoint's Look At. False when it has none.
        public bool TryGetFacing(int index, Vector3 from, out float yaw)
        {
            yaw = 0f;
            Transform lookAt = waypoints[index].lookAt;
            if (lookAt == null) return false;
            Vector3 direction = lookAt.position - from;
            yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            return true;
        }

        public int Next(int index) => (index + 1) % waypoints.Length;

        // Index of the waypoint closest to a position (used when a guard returns to its route).
        public int Closest(Vector3 position)
        {
            int best = 0;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < waypoints.Length; i++)
            {
                float distance = (waypoints[i].point.position - position).sqrMagnitude;
                if (distance >= bestDistance) continue;
                bestDistance = distance;
                best = i;
            }
            return best;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.85f, 0.2f);
            for (int i = 0; i < waypoints.Length; i++)
            {
                if (waypoints[i].point == null || waypoints[Next(i)].point == null) continue;
                Vector3 a = waypoints[i].point.position + Vector3.up * 0.1f;
                if (waypoints[i].lookAt != null)
                {
                    Gizmos.color = new Color(0.4f, 0.7f, 1f);
                    Gizmos.DrawLine(a + Vector3.up * 1.5f, waypoints[i].lookAt.position + Vector3.up * 1.5f);
                    Gizmos.color = new Color(1f, 0.85f, 0.2f);
                }
                Vector3 b = waypoints[Next(i)].point.position + Vector3.up * 0.1f;
                Gizmos.DrawLine(a, b);
                Gizmos.DrawWireSphere(a, waypoints[i].waitSeconds > 0f ? 0.4f : 0.2f);
            }
        }
    }
}
