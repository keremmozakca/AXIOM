// Aims and throws the Acoustic Resonator.
//   Hold Aim (right mouse / LT): the throw arc is drawn (ThrowTrajectory), and on the floor below the landing point a ring
//     as wide as the sound carries: guards inside it who can walk there will come.
//   Use Gadget (left mouse / RT): spends one charge from the GadgetBelt and starts the throw. The player turns to the
//     target; the resonator leaves his hand releaseDelay seconds later, when the arm of the animation is in front.
// Only while the resonator is the belt's selected gadget.
// Throw direction = where the camera looks, tilted up by Throw Up Angle; speed from GadgetData.
// The resonators are pre-placed, disabled objects in the scene (Pools/ResonatorPool); nothing is instantiated.
using System;
using System.Collections;
using Axiom.Player;
using UnityEngine;

namespace Axiom.Gadgets
{
    public class ResonatorThrower : MonoBehaviour
    {
        [SerializeField] private GadgetData data;
        [SerializeField] private GadgetBelt belt;
        [SerializeField] private PlayerInputReader input;
        [Tooltip("The Main Camera: the throw goes where it looks.")]
        [SerializeField] private Transform aimCamera;
        [Tooltip("Spawn point at the player's right shoulder.")]
        [SerializeField] private Transform throwPoint;
        [SerializeField] private ThrowTrajectory trajectory;
        [Tooltip("Shows on the floor how far the sound will carry.")]
        [SerializeField] private GroundRing hearingRing;
        [SerializeField] private Collider playerCollider;
        [SerializeField] private AcousticResonator[] pool = Array.Empty<AcousticResonator>();
        [Tooltip("Seconds between the button and the moment the resonator leaves the hand (measured on the clip).")]
        [SerializeField, Min(0f)] private float releaseDelay = 0.16f;

        public event Action ThrowStarted;
        public event Action<bool> HandChanged; // true = he holds a resonator, ready to throw

        private bool holding, throwing;

        private void OnEnable() => input.UseGadgetPressed += OnUsePressed;

        private void OnDisable()
        {
            input.UseGadgetPressed -= OnUsePressed;
            trajectory.Hide();
            hearingRing.Hide();
            Hold(false);
        }

        // The arc follows the camera, so it has to be redrawn every frame while aiming (and only then).
        private void Update()
        {
            bool aiming = input.AimHeld && !throwing && belt.Selected == data && belt.GetCharges(data) > 0;
            if (aiming) DrawAim();
            else if (holding)
            {
                trajectory.Hide();
                hearingRing.Hide();
            }
            Hold(aiming || throwing && holding);
        }

        private void DrawAim()
        {
            if (trajectory.Show(throwPoint.position, ThrowVelocity(), out Vector3 floor)) hearingRing.Show(floor, data.effectRadius);
            else hearingRing.Hide();
        }

        private void Hold(bool now)
        {
            if (holding == now) return;
            holding = now;
            HandChanged?.Invoke(now);
        }

        private void OnUsePressed()
        {
            if (belt.Selected != data || throwing) return;
            AcousticResonator resonator = FreeResonator();
            if (resonator == null || !belt.TryUse(data)) return; // all in flight, or no charges left
            StartCoroutine(Throw(resonator));
        }

        private IEnumerator Throw(AcousticResonator resonator)
        {
            throwing = true;
            Hold(true);
            Vector3 facing = Vector3.ProjectOnPlane(aimCamera.forward, Vector3.up);
            transform.rotation = Quaternion.LookRotation(facing);
            ThrowStarted?.Invoke();
            yield return new WaitForSeconds(releaseDelay);
            resonator.Launch(throwPoint.position, ThrowVelocity(), playerCollider);
            Hold(false);
            throwing = false;
        }

        private Vector3 ThrowVelocity()
        {
            Vector3 direction = Quaternion.AngleAxis(-data.throwUpAngle, aimCamera.right) * aimCamera.forward;
            return direction * data.throwSpeed;
        }

        private AcousticResonator FreeResonator()
        {
            foreach (AcousticResonator resonator in pool)
                if (resonator.IsAvailable) return resonator;
            return null;
        }
    }
}
