// PATROL — the calm routine of a guard with a round to walk (a guard with a single point stands at it: GuardPostState).
// Walks between the PatrolRoute waypoints in a loop and, at waypoints with a wait time, stops and looks at what is worth
// watching there (the waypoint's "Look At": a door, a window, down a corridor), with a glance to each side.
// Leaves when: suspicion reaches 0.3 → Suspicious; a noise or radio call → Investigate; a noise that others answer → Listen.
namespace Axiom.AI.Guard
{
    public class GuardPatrolState : GuardState
    {
        private const float StraightSeconds = 1.8f, GlanceSeconds = 1.3f;

        private readonly LookAround lookAround = new LookAround();
        private int waypointIndex;
        private bool waiting;

        public GuardPatrolState(GuardBrain brain) : base(brain) { }

        public override string Name => "Patrol";

        public override void Enter()
        {
            waiting = false;
            // Continue from the closest waypoint (after a chase the guard may be far from where it left).
            waypointIndex = brain.Route.Closest(Transform.position);
            Move.MoveTo(brain.Route.GetPosition(waypointIndex), Profile.walkSpeed);
        }

        public override void Tick(float deltaTime)
        {
            if (waiting)
            {
                lookAround.Tick(Move, deltaTime);
                if (lookAround.Elapsed >= brain.Route.GetWait(waypointIndex)) SkipToNextWaypoint();
                return;
            }

            if (!Move.HasArrived()) return;
            if (brain.Route.GetWait(waypointIndex) > 0f)
            {
                waiting = true;
                Move.Stop();
                if (!brain.Route.TryGetFacing(waypointIndex, Transform.position, out float yaw)) yaw = Transform.eulerAngles.y;
                lookAround.Begin(brain.Vision, yaw, StraightSeconds, GlanceSeconds);
            }
            else
            {
                SkipToNextWaypoint();
            }
        }

        // Also called by the StuckDetector when the guard cannot reach the current waypoint.
        public void SkipToNextWaypoint()
        {
            waiting = false;
            waypointIndex = brain.Route.Next(waypointIndex);
            Move.MoveTo(brain.Route.GetPosition(waypointIndex), Profile.walkSpeed);
        }
    }
}
