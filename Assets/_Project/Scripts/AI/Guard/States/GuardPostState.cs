// POST — the calm routine of a guard who has one place to be instead of a round to walk (a route with a single point, or no
// route at all). He walks to his post, faces what he watches (the point's "Look At": a door, a yard, or the person he
// escorts) and lets his eyes wander from there. GuardIdlePose folds his arms meanwhile.
// Leaves when: the same as Patrol: suspicion 0.3 → Suspicious; a noise or radio call → Investigate; a noise that others
// answer → Listen. All of these come back here afterwards.
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class GuardPostState : GuardState
    {
        private const float StraightSeconds = 5f, GlanceSeconds = 2f;

        private readonly LookAround lookAround = new LookAround();
        private bool standing;

        public GuardPostState(GuardBrain brain) : base(brain) { }

        public override string Name => "Post";

        private bool HasRoute => brain.Route != null && brain.Route.Count > 0;

        public override void Enter()
        {
            standing = false;
            Move.MoveTo(HasRoute ? brain.Route.GetPosition(0) : brain.PostPosition, Profile.walkSpeed);
        }

        public override void Tick(float deltaTime)
        {
            if (!standing)
            {
                if (!Move.HasArrived()) return;
                standing = true;
                Move.Stop();
                Watch();
            }
            else if (lookAround.Elapsed >= lookAround.RoundSeconds)
            {
                Watch(); // again: the person he escorts may have moved
            }
            lookAround.Tick(Move, deltaTime);
        }

        private void Watch()
        {
            float yaw = brain.PostRotation.eulerAngles.y;
            if (HasRoute && brain.Route.TryGetFacing(0, Transform.position, out float facing)) yaw = facing;
            lookAround.Begin(brain.Vision, yaw, StraightSeconds, GlanceSeconds);
        }
    }
}
