// COWER — AXIOM is too close to run: the civilian crouches and covers its head (Animator "Crouch").
// The Mesmer Lens' "Forget" order works here (CivilianCommandReceiver): back to Routine.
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
