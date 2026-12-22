// NAV PATHS — small helpers for questions about walking distance on the NavMesh (a plain static class).
//   TryWalkingDistance : how far an NPC would really walk between two points. False when there is no complete path.
// Used by HearingSensor (a sound behind a wall is a long way round) and GuardSearchState (no search points in the
// room next door). The caller passes its own NavMeshPath, so nothing is allocated per question.
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.AI
{
    public static class NavPaths
    {
        public static bool TryWalkingDistance(Vector3 from, Vector3 to, NavMeshPath path, out float distance)
        {
            distance = float.PositiveInfinity;
            if (!NavMesh.CalculatePath(from, to, NavMesh.AllAreas, path)) return false;
            if (path.status != NavMeshPathStatus.PathComplete) return false;

            distance = 0f;
            Vector3[] corners = path.corners;
            for (int i = 1; i < corners.Length; i++) distance += Vector3.Distance(corners[i - 1], corners[i]);
            return true;
        }
    }
}
