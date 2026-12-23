// COWER — AXIOM is too close to run, or he crouches behind a guard: he covers his head (Animator "Crouch").
// The Mesmer Lens' "Forget" order works here (CivilianCommandReceiver): back to Routine.
// Leaves when: AXIOM is further than cowerReleaseDistance → Flee; not seen for cowerUnseenTime and not near → Calm.
using UnityEngine;

namespace Axiom.AI.Civilian
{
    public class CivilianCowerState : CivilianState
    {
        private float timer;

        public CivilianCowerState(CivilianBrain brain) : base(brain) { }

        public override string Name => "Cower";

        // He has his head down, so AXIOM right beside him counts even when he does not see him.
        public bool IsOver(float unseenFor) =>
            Mathf.Min(timer, unseenFor) >= Profile.cowerUnseenTime && brain.DistanceToPlayer > Profile.disturbDistance;

        public override void Enter()
        {
            timer = 0f;
            Move.Stop();
            brain.SetCrouching(true);
        }

        public override void Tick(float deltaTime) => timer += deltaTime;

        public override void Exit() => brain.SetCrouching(false);
    }
}
