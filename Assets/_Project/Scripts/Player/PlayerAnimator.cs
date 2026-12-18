// Drives the player's Animator from the movement scripts: Speed (m/s), Crouch, Grounded and the Jump and
// Takedown triggers.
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
        [Tooltip("Optional. Plays the takedown clip when PlayerTakedown starts one.")]
        [SerializeField] private PlayerTakedown takedown;
        [Tooltip("Seconds to smooth Speed so the blend tree does not snap between clips.")]
        [SerializeField] private float speedDampTime = 0.1f;
        [Tooltip("Seconds in the air before Grounded turns false. Walking down slopes or steps leaves the ground for " +
                 "a frame or two; without this grace the falling pose would flicker.")]
        [SerializeField] private float groundedGrace = 0.15f;

        private static readonly int SpeedId = Animator.StringToHash("Speed");
        private static readonly int CrouchId = Animator.StringToHash("Crouch");
        private static readonly int GroundedId = Animator.StringToHash("Grounded");
        private static readonly int JumpId = Animator.StringToHash("Jump");
        private static readonly int TakedownId = Animator.StringToHash("Takedown");

        private float airTime;

        private void OnEnable()
        {
            motor.Jumped += OnJumped;
            stance.CrouchChanged += OnCrouchChanged;
            if (takedown != null) takedown.Performed += OnTakedown;
            animator.SetBool(CrouchId, stance.IsCrouching);
        }

        private void OnDisable()
        {
            motor.Jumped -= OnJumped;
            stance.CrouchChanged -= OnCrouchChanged;
            if (takedown != null) takedown.Performed -= OnTakedown;
        }

        // Speed and Grounded change every frame, so they are copied every frame (no lookups, just two setters).
        private void Update()
        {
            animator.SetFloat(SpeedId, motor.CurrentSpeed, speedDampTime, Time.deltaTime);
            airTime = motor.IsGrounded ? 0f : airTime + Time.deltaTime;
            animator.SetBool(GroundedId, airTime < groundedGrace);
        }

        // A jump leaves the ground on purpose, so the grace time is skipped and the jump pose starts at once.
        private void OnJumped()
        {
            airTime = groundedGrace;
            animator.SetTrigger(JumpId);
        }

        private void OnCrouchChanged(bool crouching) => animator.SetBool(CrouchId, crouching);

        private void OnTakedown() => animator.SetTrigger(TakedownId);
    }
}
