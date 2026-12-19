// COWER — AXIOM is too close to run: the civilian crouches and covers its head (Animator "Crouch").
// (ROADMAP 3.6: the Mesmer Lens' "Forget" order will work here.)
// Leaves when: AXIOM is further than cowerReleaseDistance → Flee.
namespace Axiom.AI.Civilian
{
    public class CivilianCowerState : CivilianState
    {
        public CivilianCowerState(CivilianBrain brain) : base(brain) { }

        public override string Name => "Cower";

        public override void Enter()
        {
            Move.Stop();
            brain.SetCowering(true);
        }

        public override void Tick(float deltaTime) { }

        public override void Exit() => brain.SetCowering(false);
    }
}
