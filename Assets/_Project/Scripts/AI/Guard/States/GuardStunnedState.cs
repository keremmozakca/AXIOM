// STUNNED — hit by a Volta trap: the guard collapses and lies twitching for the trap's stun time (7 s). He senses
// nothing meanwhile (the brain skips Sense), so this is the moment to slip past or take him down.
// Leaves when: the time is up → Investigate (he gets up and looks around the spot where it happened).
namespace Axiom.AI.Guard
{
    public class GuardStunnedState : GuardState
    {
        private float timer;

        public GuardStunnedState(GuardBrain brain) : base(brain) { }

        public override string Name => "Stunned";
        public float Duration { get; set; } = 7f;
        public bool IsDone => timer >= Duration;

        public override void Enter()
        {
            timer = 0f;
            Move.Stop();
            brain.Suspicion.Clear();
            brain.Bark("guard.stunned");
        }

        public override void Tick(float deltaTime) => timer += deltaTime;
    }
}
