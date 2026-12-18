// A loop of waypoints placed in the scene. Each waypoint can have a wait time (the guard stops and
// looks around there). Several guards could share one route. Drawn as a yellow loop in the Scene view.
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
        }

        [SerializeField] private Waypoint[] waypoints = Array.Empty<Waypoint>();

        public int Count => waypoints.Length;
        public Vector3 GetPosition(int index) => waypoints[index].point.position;
        public float GetWait(int index) => waypoints[index].waitSeconds;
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
                Vector3 b = waypoints[Next(i)].point.position + Vector3.up * 0.1f;
                Gizmos.DrawLine(a, b);
                Gizmos.DrawWireSphere(a, waypoints[i].waitSeconds > 0f ? 0.4f : 0.2f);
            }
        }
    }
}
