// RETREAT — the general alarm: he leaves what he is doing, hurries to a safe place of his zone and waits there.
// Leaves when: the alarm is over → Routine; he is frightened on the way or there → Notice.
using UnityEngine;

namespace Axiom.AI.Civilian
{
    public class CivilianRetreatState : CivilianState
    {
        private bool walking;

        public CivilianRetreatState(CivilianBrain brain) : base(brain) { }

        public override string Name => "Retreat";

        public override void Enter()
        {
            walking = false;
            Move.Stop();
        }

        public override void Tick(float deltaTime)
        {
            if (walking || !brain.IsUp) return; // from a chair he has to get up first
            walking = true;
            if (!SafePlaces.TryChoose(brain, brain.TargetPosition, out Vector3 place)) return;
            brain.HidingPlace = place;
            Move.MoveTo(place, Profile.runSpeed * 0.7f, 0.5f);
        }
    }
}
