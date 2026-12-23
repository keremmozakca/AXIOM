// ROUTINE — normal life: walks between his activity points (a desk, a shelf, a floor to mop), stays at each one for the
// point's wait time and looks at what he does there (the point's "Look At"). Somebody with a pose takes it at his place
// (talking, sitting) and gets up before he walks off. With a single point, or without a route, he stays there.
// Leaves when: he is frightened → Notice; general alarm → Retreat.
using UnityEngine;

namespace Axiom.AI.Civilian
{
    public class CivilianRoutineState : CivilianState
    {
        private enum Step { GettingUp, Walking, Settling, Busy }

        private int index;
        private Step step;
        private float timer;
        private Quaternion facing;

        public CivilianRoutineState(CivilianBrain brain) : base(brain) { }

        public override string Name => "Routine";

        private bool HasRoute => brain.Route != null && brain.Route.Count > 0;
        private Vector3 Place => HasRoute ? brain.Route.GetPosition(index) : brain.PostPosition;

        public override void Enter()
        {
            brain.HidingPlace = null;
            index = HasRoute ? brain.Route.Closest(Transform.position) : 0;
            WalkToPlace();
        }

        public override void Tick(float deltaTime)
        {
            switch (step)
            {
                case Step.GettingUp:
                    if (brain.IsUp) WalkToPlace();
                    break;
                case Step.Walking:
                    if (!Move.HasArrived()) return;
                    Move.Stop();
                    facing = Facing();
                    timer = 0f;
                    step = Step.Settling;
                    break;
                case Step.Settling: // turn to the work; a chair needs the exact spot as well
                    timer += deltaTime;
                    if (!Move.SettleAt(brain.Sits ? Place : Transform.position, facing, deltaTime) && timer < 3f) return;
                    brain.TakePose();
                    timer = 0f;
                    step = Step.Busy;
                    break;
                case Step.Busy:
                    timer += deltaTime;
                    if (!HasRoute || brain.Route.Count < 2 || timer < brain.Route.GetWait(index)) return;
                    index = brain.Route.Next(index);
                    brain.ReleasePose();
                    step = Step.GettingUp;
                    break;
            }
        }

        public override void Exit() => brain.ReleasePose();

        private void WalkToPlace()
        {
            step = Step.Walking;
            Move.MoveTo(Place, Profile.walkSpeed);
        }

        private Quaternion Facing()
        {
            if (!HasRoute) return brain.PostRotation;
            return brain.Route.TryGetFacing(index, Transform.position, out float yaw) ? Quaternion.Euler(0f, yaw, 0f) : Transform.rotation;
        }
    }
}
