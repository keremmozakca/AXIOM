// FLEE — runs to the nearest safe point that lies away from the threat (further from it than the civilian is
// now). If no safe point is away from it, the one furthest from the threat; with none at all, 10 m straight away.
// Leaves when: it reaches the point → Calm.
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.AI.Civilian
{
    public class CivilianFleeState : CivilianState
    {
        public CivilianFleeState(CivilianBrain brain) : base(brain) { }

        public override string Name => "Flee";
        public bool IsDone => Move.HasArrived();

        public override void Enter() => Move.MoveTo(ChooseSafePoint(), Profile.runSpeed, 0.5f);

        public override void Tick(float deltaTime) { }

        private Vector3 ChooseSafePoint()
        {
            Vector3 me = Transform.position;
            Vector3 threat = brain.ThreatPoint;
            float myDistance = Vector3.Distance(me, threat);
            Transform best = null, furthest = null;
            float bestDistance = float.MaxValue, furthestDistance = -1f;
            foreach (Transform point in brain.SafePoints)
            {
                float fromThreat = Vector3.Distance(point.position, threat);
                if (fromThreat > furthestDistance) { furthestDistance = fromThreat; furthest = point; }
                if (fromThreat <= myDistance + 2f) continue; // that would mean running towards the threat
                float fromMe = Vector3.Distance(point.position, me);
                if (fromMe < bestDistance) { bestDistance = fromMe; best = point; }
            }
            if (best != null) return best.position;
            if (furthest != null) return furthest.position;
            Vector3 away = me - threat;
            away.y = 0f;
            Vector3 goal = me + away.normalized * 10f;
            return NavMesh.SamplePosition(goal, out NavMeshHit hit, 4f, NavMesh.AllAreas) ? hit.position : me;
        }
    }
}
