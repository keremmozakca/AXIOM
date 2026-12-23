// SUSPICIOUS — "Who's there?". The guard saw something (suspicion ≥ 0.3): it stops and turns toward
// the spot where it last saw the player while the suspicion meter keeps filling or draining.
// Leaves when: suspicion reaches 1.0 → Chase; suspicion drains to 0 → Investigate that spot.
namespace Axiom.AI.Guard
{
    public class GuardSuspiciousState : GuardState
    {
        public GuardSuspiciousState(GuardBrain brain) : base(brain) { }

        public override string Name => "Suspicious";

        public override void Enter()
        {
            Move.Stop();
            brain.Bark("guard.suspicious");
        }

        public override void Tick(float deltaTime)
        {
            Move.FaceTowards(brain.PointOfInterest, deltaTime);
        }
    }
}
