// SEARCH — the guard lost the player, or found nothing where it investigated. It checks 3 random NavMesh points
// within 8 m of the point of interest (the last thing it saw or heard), looking around at each, for at most 15 s.
// A point only counts if it is a short walk from there, so nobody wanders off into the room behind a wall.
// Two searching guards never take the same point (GuardSquad.IsTaken).
// A search that ends empty-handed makes the guard more careful for good: its vision range grows by 20 %.
// Leaves when: it sees the player with suspicion ≥ 0.3 → Chase; a new noise → Investigate;
// all points checked or time is up → back to Patrol or Post.
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.AI.Guard
{
    public class GuardSearchState : GuardState
    {
        private const float LookTimePerPoint = 2f;
        private const float MaxDetour = 1.5f; // walking distance to a point, at most radius × this

        private readonly LookAround lookAround = new LookAround();
        private readonly NavMeshPath path = new NavMeshPath();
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
                lookAround.Tick(Move, deltaTime);
                if (lookAround.Elapsed < LookTimePerPoint) return;
                pointsChecked++;
                if (!IsDone) GoToNextPoint();
                return;
            }

            if (!Move.HasArrived()) return;
            lookingAround = true;
            Move.Stop();
            lookAround.Begin(brain.Vision, Transform.eulerAngles.y, 0.4f, 0.7f); // short, nervous looks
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
            Move.MoveTo(RandomPointNear(brain.PointOfInterest, Profile.searchRadius), Profile.investigateSpeed, 0.6f);
        }

        private Vector3 RandomPointNear(Vector3 center, float radius)
        {
            if (NavMesh.SamplePosition(center, out NavMeshHit start, 2f, NavMesh.AllAreas)) center = start.position;
            for (int attempt = 0; attempt < 10; attempt++)
            {
                Vector2 offset = Random.insideUnitCircle * radius;
                Vector3 candidate = center + new Vector3(offset.x, 0f, offset.y);
                if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, 1.5f, NavMesh.AllAreas)) continue;
                if (NavPaths.TryWalkingDistance(center, hit.position, path, out float walk) && walk <= radius * MaxDetour &&
                    !GuardSquad.IsTaken(brain, hit.position))
                    return hit.position;
            }
            return center;
        }
    }
}
