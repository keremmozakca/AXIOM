// Tunable movement values for the player (speeds, jump, gravity, crouch sizes).
// One asset lives in Assets/_Project/Data/Player and is shared by PlayerMotor and PlayerStance,
// so every number can be changed in the Inspector, even during Play mode.
using UnityEngine;

namespace Axiom.Player
{
    [CreateAssetMenu(fileName = "PlayerMovementSettings", menuName = "AXIOM/Player/Movement Settings")]
    public class PlayerMovementSettings : ScriptableObject
    {
        [Header("Speeds (m/s)")]
        [Min(0f)] public float walkSpeed = 2.6f;
        [Min(0f)] public float sprintSpeed = 5.5f;
        [Min(0f)] public float crouchSpeed = 2f;
        [Tooltip("Pulling a knocked-out guard, backwards and bent down.")]
        [Min(0f)] public float dragSpeed = 1.3f;

        [Header("Acceleration (m/s²)")]
        [Tooltip("How fast the player reaches the target speed on the ground.")]
        [Min(0f)] public float acceleration = 25f;
        [Tooltip("How fast the player stops on the ground when there is no input.")]
        [Min(0f)] public float deceleration = 30f;
        [Tooltip("Steering strength while in the air. Lower = less air control.")]
        [Min(0f)] public float airAcceleration = 6f;

        [Header("Rotation")]
        [Tooltip("Seconds the character needs to turn towards the move direction.")]
        [Min(0f)] public float rotationSmoothTime = 0.08f;
        [Tooltip("The same while he drags a body: turning takes longer.")]
        [Min(0f)] public float dragTurnTime = 0.3f;

        [Header("Jump and gravity")]
        [Min(0f)] public float jumpHeight = 1.2f;
        [Tooltip("Negative value. Stronger than real gravity so jumps feel snappy.")]
        public float gravity = -22f;
        [Tooltip("Small downward speed while grounded, keeps the controller glued to ramps and stairs.")]
        public float groundedGravity = -4f;
        [Min(0f)] public float maxFallSpeed = 40f;
        [Tooltip("Seconds after leaving a ledge during which a jump is still allowed.")]
        [Min(0f)] public float coyoteTime = 0.12f;
        [Tooltip("Seconds a jump press is remembered before landing.")]
        [Min(0f)] public float jumpBufferTime = 0.12f;

        [Header("Slopes and steps")]
        [Range(0f, 89f)] public float slopeLimit = 45f;
        [Min(0f)] public float stepOffset = 0.4f;
        [Tooltip("Speed at which the player slides down a slope steeper than the slope limit.")]
        [Min(0f)] public float steepSlopeSlideSpeed = 6f;

        [Header("Crouch")]
        [Min(0.5f)] public float standingHeight = 1.8f;
        [Min(0.5f)] public float crouchHeight = 1.1f;
        [Tooltip("Metres per second the capsule height changes when crouching or standing up.")]
        [Min(0.1f)] public float crouchTransitionSpeed = 5f;
        [Tooltip("True: press once to crouch, press again to stand. False: hold to crouch.")]
        public bool crouchIsToggle = true;

        [Header("Camera target height (local, metres above the feet)")]
        [Min(0f)] public float standingCameraHeight = 1.55f;
        [Min(0f)] public float crouchCameraHeight = 0.95f;
    }
}
