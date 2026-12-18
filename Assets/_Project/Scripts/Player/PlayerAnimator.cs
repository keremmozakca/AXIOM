// Drives the player's Animator from the movement scripts: Speed (m/s), Crouch, Grounded and a Jump trigger.
// It only reads PlayerMotor / PlayerStance and listens to their events, so animation never changes gameplay:
// the clips are in-place (root motion off) and the CharacterController still does all the moving.
// The locomotion blend tree uses real speeds in m/s as thresholds, so Speed can be passed straight through.
using UnityEngine;

namespace Axiom.Player
{
    public class PlayerAnimator : MonoBehaviour
    {
        [Tooltip("The Animator on the character model (a child of the Player).")]
        [SerializeField] private Animator animator;
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private PlayerStance stance;
        [Tooltip("Seconds to smooth Speed so the blend tree does not snap between clips.")]
        [SerializeField] private float speedDampTime = 0.1f;

        private static readonly int SpeedId = Animator.StringToHash("Speed");
        private static readonly int CrouchId = Animator.StringToHash("Crouch");
        private static readonly int GroundedId = Animator.StringToHash("Grounded");
        private static readonly int JumpId = Animator.StringToHash("Jump");

        private void OnEnable()
        {
            motor.Jumped += OnJumped;
            stance.CrouchChanged += OnCrouchChanged;
            animator.SetBool(CrouchId, stance.IsCrouching);
        }

        private void OnDisable()
        {
            motor.Jumped -= OnJumped;
            stance.CrouchChanged -= OnCrouchChanged;
        }

        // Speed and Grounded change every frame, so they are copied every frame (no lookups, just two setters).
        private void Update()
        {
            animator.SetFloat(SpeedId, motor.CurrentSpeed, speedDampTime, Time.deltaTime);
            animator.SetBool(GroundedId, motor.IsGrounded);
        }

        private void OnJumped() => animator.SetTrigger(JumpId);

        private void OnCrouchChanged(bool crouching) => animator.SetBool(CrouchId, crouching);
    }
}
