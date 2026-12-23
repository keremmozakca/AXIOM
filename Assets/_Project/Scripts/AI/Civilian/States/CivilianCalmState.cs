// CALM — catching his breath for `Seconds`: hideTime (20 s) in the safe place after running away, calmTime (10 s) after a
// report or cowering. He looks towards the danger; in a hiding place he crouches for most of the time.
// While he hides only AXIOM himself, close by, frightens him again (CivilianPerception, Attention.Hiding).
// Leaves when: the time is up → Routine; AXIOM finds him → Notice.
namespace Axiom.AI.Civilian
{
    public class CivilianCalmState : CivilianState
    {
        private const float CrouchedPart = 0.75f; // then he gets up and listens

        private float timer;
        private bool crouching;

        public CivilianCalmState(CivilianBrain brain) : base(brain) { }

        public override string Name => "Calm";
        public float Seconds { get; set; }
        public bool IsDone => timer >= Seconds;

        public override void Enter()
        {
            timer = 0f;
            Move.Stop();
            Crouch(brain.HidingPlace.HasValue);
        }

        public override void Tick(float deltaTime)
        {
            timer += deltaTime;
            Move.FaceTowards(brain.ThreatPoint, deltaTime);
            if (crouching && timer >= Seconds * CrouchedPart) Crouch(false);
        }

        public override void Exit() => Crouch(false);

        // Another shot: not safe yet.
        public void StartAgain() => timer = 0f;

        private void Crouch(bool value)
        {
            crouching = value;
            brain.SetCrouching(value);
        }
    }
}
