// INVESTIGATE — walks carefully (slower than patrol) to the last thing it saw or heard, then looks around.
// If a new noise arrives on the way, it changes destination to the new point.
// Leaves when: it sees the player with suspicion ≥ 0.3 → Chase; looked around and found nothing → Search.
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class GuardInvestigateState : GuardState
    {
        private readonly LookAround lookAround = new LookAround();
        private Vector3 destination;
        private bool lookingAround;

        public GuardInvestigateState(GuardBrain brain) : base(brain) { }

        public override string Name => "Investigate";
        public bool IsDone => lookingAround && lookAround.Elapsed >= Profile.investigateLookTime;

        public override void Enter()
        {
            brain.Bark("I'd better check that.");
            GoTo(brain.PointOfInterest);
        }

        public override void Tick(float deltaTime)
        {
            // A new noise (or a glimpse of the player) moved the point of interest: go there instead.
            if ((brain.PointOfInterest - destination).sqrMagnitude > 1f)
            {
                GoTo(brain.PointOfInterest);
                return;
            }

            if (lookingAround)
            {
                lookAround.Tick(Move, deltaTime);
                return;
            }

            if (!Move.HasArrived()) return;
            lookingAround = true;
            Move.Stop();
            lookAround.Begin(brain.Vision, Transform.eulerAngles.y, 0.6f, 0.9f); // short, nervous looks
        }

        private void GoTo(Vector3 point)
        {
            destination = point;
            lookingAround = false;
            Move.MoveTo(point, Profile.investigateSpeed, 0.8f);
        }
    }
}
