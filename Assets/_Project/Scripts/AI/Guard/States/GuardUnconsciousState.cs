// UNCONSCIOUS — knocked out by the player's takedown. Permanent (GDD): the guard stays down until the end.
// Enter stops the agent and clears suspicion; while in this state the brain skips sensing and every
// transition, and ignores noises and radio calls.
// Leaves when: never.
namespace Axiom.AI.Guard
{
    public class GuardUnconsciousState : GuardState
    {
        public GuardUnconsciousState(GuardBrain brain) : base(brain) { }

        public override string Name => "Unconscious";

        public override void Enter()
        {
            Move.Stop();
            brain.Suspicion.Clear();
            brain.Bark("guard.knocked_out");
        }

        public override void Tick(float deltaTime) { }
    }
}
