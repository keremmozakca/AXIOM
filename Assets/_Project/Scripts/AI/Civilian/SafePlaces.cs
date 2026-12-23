// SAFE PLACES — where a frightened civilian runs to (CivilianFleeState, CivilianRetreatState). Of the safe points of his
// zone he takes the one with the lowest cost:
//   cost = metres to walk + 40 when AXIOM can see the point from where he stands + 8 when somebody hides there already
// Left out: points closer than 5 m to the threat, points without a path, and ways that lead past the threat.
// No point left: 10 m straight away from the threat, if that is possible. Otherwise false: he is cornered.
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.AI.Civilian
{
    public static class SafePlaces
    {
        private const float MinFromThreat = 5f, PassingDistance = 3f, StraightAway = 10f;
        private const float SeenCost = 40f, TakenCost = 8f;

        private static NavMeshPath path; // reused; made on first use (Unity does not allow it in a static initialiser)

        public static bool TryChoose(CivilianBrain brain, Vector3 threat, out Vector3 place)
        {
            path ??= new NavMeshPath();
            Vector3 me = brain.transform.position;
            place = me;
            float bestCost = float.PositiveInfinity;
            foreach (Transform point in brain.SafePoints)
            {
                Vector3 position = point.position;
                if (Vector3.Distance(position, threat) < MinFromThreat || !IsReachable(me, position, threat, out float walk)) continue;
                float cost = walk + (brain.PlayerCouldSee(position) ? SeenCost : 0f) + (CivilianCrowd.IsTaken(brain, position) ? TakenCost : 0f);
                if (cost >= bestCost) continue;
                bestCost = cost;
                place = position;
            }
            if (bestCost < float.PositiveInfinity) return true;

            Vector3 away = me - threat;
            away.y = 0f;
            if (!NavMesh.SamplePosition(me + away.normalized * StraightAway, out NavMeshHit hit, 4f, NavMesh.AllAreas)) return false;
            place = hit.position;
            return IsReachable(me, place, threat, out _);
        }

        public static bool IsReachable(Vector3 from, Vector3 to, Vector3 threat, out float walk)
        {
            path ??= new NavMeshPath();
            return NavPaths.TryWalkingDistance(from, to, path, out walk) && !LeadsPast(threat, Vector3.Distance(from, threat));
        }

        // Does the way bring him closer to the threat than 3 m? (When he starts closer than that, it only must not get worse.)
        private static bool LeadsPast(Vector3 threat, float startDistance)
        {
            float limit = Mathf.Min(PassingDistance, startDistance - 0.5f);
            Vector3[] corners = path.corners;
            for (int i = 1; i < corners.Length; i++)
            {
                Vector3 a = corners[i - 1], along = corners[i] - a;
                float t = along.sqrMagnitude < 0.0001f ? 0f : Mathf.Clamp01(Vector3.Dot(threat - a, along) / along.sqrMagnitude);
                if (Vector3.Distance(a + along * t, threat) < limit) return true;
            }
            return false;
        }
    }
}
