// CHASE — the guard is sure it saw an intruder. On entering it fills suspicion, shouts, and radios every
// guard within 25 m to investigate. Then it runs to the player's last known position.
// TimeSinceSeen counts how long the player has been out of sight.
// Leaves when: player visible and within engage range (8 m) → Attack; not seen for 4 s → Search.
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class GuardChaseState : GuardState
    {
        private Vector3 requestedTarget;

        public GuardChaseState(GuardBrain brain) : base(brain) { }

        public override string Name => "Chase";
        public float TimeSinceSeen { get; private set; }

        public override void Enter()
        {
            TimeSinceSeen = 0f;
            brain.Suspicion.SetFull();
            brain.Bark("Intruder! Stop right there!");
            brain.BroadcastAlert(brain.LastKnownPlayerPosition);
            RunToLastKnownPosition();
        }

        public override void Tick(float deltaTime)
        {
            if (brain.Vision.CanSeeTarget) TimeSinceSeen = 0f;
            else TimeSinceSeen += deltaTime;

            // The brain refreshes LastKnownPlayerPosition every frame the player is visible.
            // Re-path only when it moved more than 0.5 m, not every frame (path finding is not free).
            if ((requestedTarget - brain.LastKnownPlayerPosition).sqrMagnitude > 0.25f) RunToLastKnownPosition();
        }

        private void RunToLastKnownPosition()
        {
            requestedTarget = brain.LastKnownPlayerPosition;
            brain.MoveTo(requestedTarget, Profile.runSpeed, 0.5f);
        }
    }
}
