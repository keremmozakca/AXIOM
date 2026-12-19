// ROUTINE — normal life: walks between its activity points (a desk to read at, a shelf, a floor to mop) and
// stays at each one for the point's wait time. Without a route it stays at the spot where it was placed.
// Leaves when: it is scared (sees AXIOM, a body, hears a gunshot) → Notice.
namespace Axiom.AI.Civilian
{
    public class CivilianRoutineState : CivilianState
    {
        private int index;
        private bool waiting;
        private float waitTimer;

        public CivilianRoutineState(CivilianBrain brain) : base(brain) { }

        public override string Name => "Routine";

        private bool HasRoute => brain.Route != null && brain.Route.Count > 0;

        public override void Enter()
        {
            if (!HasRoute)
            {
                Move.MoveTo(brain.PostPosition, Profile.walkSpeed);
                return;
            }
            index = brain.Route.Closest(Transform.position);
            GoTo(index);
        }

        public override void Tick(float deltaTime)
        {
            if (!HasRoute)
            {
                if (Move.HasArrived()) Move.FaceRotation(brain.PostRotation, deltaTime);
                return;
            }
            if (!waiting)
            {
                waiting = Move.HasArrived();
                waitTimer = 0f;
                return;
            }
            waitTimer += deltaTime;
            if (waitTimer >= brain.Route.GetWait(index))
            {
                index = brain.Route.Next(index);
                GoTo(index);
            }
        }

        private void GoTo(int waypoint)
        {
            waiting = false;
            Move.MoveTo(brain.Route.GetPosition(waypoint), Profile.walkSpeed);
        }
    }
}
