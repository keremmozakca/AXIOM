// Aims and throws the Acoustic Resonator.
//   Hold Aim (right mouse / LT): the throw arc is drawn (ThrowTrajectory).
//   Use Gadget (left mouse / RT): spends one charge from the GadgetBelt and launches a resonator from the pool.
// Only while the resonator is the belt's selected gadget.
// Throw direction = where the camera looks, tilted up by Throw Up Angle; speed from GadgetData.
// The resonators are pre-placed, disabled objects in the scene (Pools/ResonatorPool); nothing is instantiated.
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
        [SerializeField] private Collider playerCollider;
        [SerializeField] private AcousticResonator[] pool = System.Array.Empty<AcousticResonator>();

        private void OnEnable() => input.UseGadgetPressed += OnUsePressed;

        private void OnDisable()
        {
            input.UseGadgetPressed -= OnUsePressed;
            trajectory.Hide();
        }

        // The arc follows the camera, so it has to be redrawn every frame while aiming (and only then).
        private void Update()
        {
            if (input.AimHeld && belt.Selected == data && belt.GetCharges(data) > 0) trajectory.Show(throwPoint.position, ThrowVelocity());
            else trajectory.Hide();
        }

        private void OnUsePressed()
        {
            if (belt.Selected != data) return;
            AcousticResonator resonator = FreeResonator();
            if (resonator == null || !belt.TryUse(data)) return; // all in flight, or no charges left
            resonator.Launch(throwPoint.position, ThrowVelocity(), playerCollider);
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
