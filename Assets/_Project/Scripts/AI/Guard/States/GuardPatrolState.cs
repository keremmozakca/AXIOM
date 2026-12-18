// PATROL — the guard's calm routine. Walks between the PatrolRoute waypoints in a loop and, at waypoints
// with a wait time, stops and looks around. A guard without a route walks back to its post and faces
// the direction it was placed in.
// Leaves when: suspicion reaches 0.3 → Suspicious; a noise or radio call → Investigate (see GuardBrain).
namespace Axiom.AI.Guard
{
    public class GuardPatrolState : GuardState
    {
        private readonly LookAround lookAround = new LookAround();
        private int waypointIndex;
        private bool waiting;

        public GuardPatrolState(GuardBrain brain) : base(brain) { }

        public override string Name => "Patrol";

        public override void Enter()
        {
            waiting = false;
            if (brain.Route == null || brain.Route.Count == 0)
            {
                brain.MoveTo(brain.PostPosition, Profile.walkSpeed);
                return;
            }
            // Continue from the closest waypoint (after a chase the guard may be far from where it left).
            waypointIndex = brain.Route.Closest(Transform.position);
            brain.MoveTo(brain.Route.GetPosition(waypointIndex), Profile.walkSpeed);
        }

        public override void Tick(float deltaTime)
        {
            if (brain.Route == null || brain.Route.Count == 0)
            {
                if (brain.HasArrived()) brain.FaceRotation(brain.PostRotation, deltaTime);
                return;
            }

            if (waiting)
            {
                lookAround.Tick(brain, deltaTime);
                if (lookAround.Elapsed >= brain.Route.GetWait(waypointIndex)) SkipToNextWaypoint();
                return;
            }

            if (!brain.HasArrived()) return;
            if (brain.Route.GetWait(waypointIndex) > 0f)
            {
                waiting = true;
                brain.Stop();
                lookAround.Begin(Transform);
            }
            else
            {
                SkipToNextWaypoint();
            }
        }

        // Also called by the StuckDetector when the guard cannot reach the current waypoint.
        public void SkipToNextWaypoint()
        {
            if (brain.Route == null || brain.Route.Count == 0) return;
            waiting = false;
            waypointIndex = brain.Route.Next(waypointIndex);
            brain.MoveTo(brain.Route.GetPosition(waypointIndex), Profile.walkSpeed);
        }
    }
}
