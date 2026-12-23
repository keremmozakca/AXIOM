// SHELTER — a professor runs behind the nearest guard, who then stands between him and the danger.
// TryFindSpot is asked before the state is entered: it needs a guard who is awake, within shelterRange, and a way to the spot
// behind him that does not lead past the danger.
// Leaves when: he is there (or it takes too long) → Cower.
using Axiom.AI.Guard;
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.AI.Civilian
{
    public class CivilianShelterState : CivilianState
    {
        private const float BehindGuard = 1.6f, Beside = 0.7f, LongestRun = 5f;

        private Vector3 spot;
        private float timer;

        public CivilianShelterState(CivilianBrain brain) : base(brain) { }

        public override string Name => "Shelter";
        public bool IsDone => timer > 0f && Move.HasArrived() || timer > LongestRun;

        public bool TryFindSpot()
        {
            GuardBrain guard = brain.NearestGuard(Profile.shelterRange, true);
            if (guard == null) return false;
            Vector3 behind = guard.transform.position - brain.ThreatPoint;
            behind.y = 0f;
            behind.Normalize();
            Vector3 aside = Vector3.Cross(Vector3.up, behind) * Beside;
            foreach (Vector3 offset in new[] { aside, -aside }) // two professors do not need the same place
            {
                Vector3 wish = guard.transform.position + behind * BehindGuard + offset;
                if (!NavMesh.SamplePosition(wish, out NavMeshHit hit, 0.6f, NavMesh.AllAreas)) continue;
                if (CivilianCrowd.IsTaken(brain, hit.position)) continue;
                if (!SafePlaces.IsReachable(Transform.position, hit.position, brain.ThreatPoint, out _)) continue;
                spot = hit.position;
                return true;
            }
            return false;
        }

        public override void Enter()
        {
            timer = 0f;
            brain.HidingPlace = spot;
            Move.MoveTo(spot, Profile.runSpeed);
        }

        public override void Tick(float deltaTime) => timer += deltaTime;
    }
}
