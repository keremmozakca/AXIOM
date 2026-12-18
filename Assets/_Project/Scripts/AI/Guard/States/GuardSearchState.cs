// SEARCH — the guard lost the player. It checks 3 random NavMesh points within 8 m of the last known
// position, looking around at each, for at most 15 s. A search that ends empty-handed makes the guard
// more careful for good: its vision range grows by 20 %.
// Leaves when: it sees the player with suspicion ≥ 0.3 → Chase; a new noise → Investigate;
// all points checked or time is up → Patrol.
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.AI.Guard
{
    public class GuardSearchState : GuardState
    {
        private const float LookTimePerPoint = 2f;

        private readonly LookAround lookAround = new LookAround();
        private float timer;
        private int pointsChecked;
        private bool lookingAround;

        public GuardSearchState(GuardBrain brain) : base(brain) { }

        public override string Name => "Search";
        public bool IsDone => timer >= Profile.searchDuration || pointsChecked >= Profile.searchPointCount;

        public override void Enter()
        {
            timer = 0f;
            pointsChecked = 0;
            brain.Bark("Where did they go?");
            GoToNextPoint();
        }

        public override void Tick(float deltaTime)
        {
            timer += deltaTime;

            if (lookingAround)
            {
                lookAround.Tick(brain, deltaTime);
                if (lookAround.Elapsed < LookTimePerPoint) return;
                pointsChecked++;
                if (!IsDone) GoToNextPoint();
                return;
            }

            if (!brain.HasArrived()) return;
            lookingAround = true;
            brain.Stop();
            lookAround.Begin(Transform);
        }

        public override void Exit()
        {
            // Only an empty-handed search (not one interrupted by seeing the player) gives the bonus.
            if (IsDone)
                brain.Vision.RangeMultiplier = Mathf.Max(brain.Vision.RangeMultiplier, Profile.visionBonusAfterSearch);
        }

        // Also called by the StuckDetector when the current search point cannot be reached.
        public void GoToNextPoint()
        {
            lookingAround = false;
            brain.MoveTo(RandomPointNear(brain.LastKnownPlayerPosition, Profile.searchRadius), Profile.investigateSpeed, 0.6f);
        }

        private static Vector3 RandomPointNear(Vector3 center, float radius)
        {
            for (int attempt = 0; attempt < 10; attempt++)
            {
                Vector2 offset = Random.insideUnitCircle * radius;
                Vector3 candidate = center + new Vector3(offset.x, 0f, offset.y);
                if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 1.5f, NavMesh.AllAreas)) return hit.position;
            }
            return center;
        }
    }
}
