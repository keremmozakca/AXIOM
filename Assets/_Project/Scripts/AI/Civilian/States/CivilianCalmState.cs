// CALM — catching its breath: stands still for calmTime seconds (10).
// Leaves when: the time is up → Routine; scared again (sees AXIOM, a body, hears a gunshot) → Notice.
namespace Axiom.AI.Civilian
{
    public class CivilianCalmState : CivilianState
    {
        private float timer;

        public CivilianCalmState(CivilianBrain brain) : base(brain) { }

        public override string Name => "Calm";
        public bool IsDone => timer >= Profile.calmTime;

        public override void Enter()
        {
            timer = 0f;
            Move.Stop();
        }

        public override void Tick(float deltaTime) => timer += deltaTime;
    }
}
