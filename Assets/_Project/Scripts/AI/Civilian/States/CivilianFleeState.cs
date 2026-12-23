// FLEE — runs to a safe place, if possible one that AXIOM cannot see and not on a way that leads past him (SafePlaces).
// Leaves when: he is there → Calm (he hides for hideTime); there is no way out → Cower.
using UnityEngine;

namespace Axiom.AI.Civilian
{
    public class CivilianFleeState : CivilianState
    {
        private const float LongestRun = 15f; // seconds; somebody else may block the very spot

        private float timer;

        public CivilianFleeState(CivilianBrain brain) : base(brain) { }

        public override string Name => "Flee";
        public bool IsCornered { get; private set; }
        public bool IsDone => timer > 0f && Move.HasArrived() || timer > LongestRun;

        public override void Enter()
        {
            timer = 0f;
            IsCornered = !SafePlaces.TryChoose(brain, brain.ThreatPoint, out Vector3 place);
            if (IsCornered) return;
            brain.HidingPlace = place;
            Move.MoveTo(place, Profile.runSpeed, 0.5f);
        }

        public override void Tick(float deltaTime) => timer += deltaTime;
    }
}
