// Moves the player with a CharacterController: camera-relative walking, sprinting, jumping, gravity
// and sliding off slopes that are steeper than the slope limit.
// Reads intent from PlayerInputReader, numbers from PlayerMovementSettings and "am I crouching?" from PlayerStance.
// Other systems (animation, noise, AI) read the public state below or listen to the events.
using System;
using UnityEngine;

namespace Axiom.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMotor : MonoBehaviour
    {
        [SerializeField] private PlayerMovementSettings settings;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private PlayerStance stance;
        [SerializeField] private CharacterController controller;
        [Tooltip("Usually the Main Camera. Movement is relative to where it looks.")]
        [SerializeField] private Transform cameraTransform;

        public event Action Jumped;
        public event Action<float> Landed; // argument: downward speed at the moment of landing

        public Vector3 HorizontalVelocity => horizontalVelocity;
        public float CurrentSpeed => horizontalVelocity.magnitude;
        public bool IsGrounded { get; private set; }
        public bool IsSprinting { get; private set; }
        // Set by actions that root the player for a moment (takedown): no walking, no jumping, gravity still works.
        public bool MovementLocked { get; set; }

        // Set by PlayerBodyDrag: he pulls something heavy, so he goes backwards, slowly, without sprinting or jumping.
        public bool IsDragging { get; set; }

        private Vector3 push;
        private Vector3 horizontalVelocity;
        private float verticalVelocity;
        private float rotationVelocity;
        private float lastGroundedTime = float.NegativeInfinity;
        private float lastJumpPressedTime = float.NegativeInfinity;
        private Vector3 groundNormal = Vector3.up;

        private void Reset() => controller = GetComponent<CharacterController>();

        // Slope limit and step offset are copied from the settings asset once, at start.
        private void Awake() => ApplyControllerSettings();

        private void OnEnable() => input.JumpPressed += OnJumpPressed;

        private void OnDisable() => input.JumpPressed -= OnJumpPressed;

        private void OnJumpPressed() => lastJumpPressedTime = Time.time;

        // An extra step for the next Move, in metres (the takedown glides the player into place). Walls still stop it.
        public void Push(Vector3 step) => push += step;

        private void ApplyControllerSettings()
        {
            controller.slopeLimit = settings.slopeLimit;
            controller.stepOffset = settings.stepOffset;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            UpdateGroundedState();

            Vector3 moveDirection = GetCameraRelativeInput();
            UpdateHorizontalVelocity(moveDirection, dt);
            UpdateVerticalVelocity(dt);

            Vector3 velocity = horizontalVelocity + Vector3.up * verticalVelocity + GetSteepSlopeSlide();
            groundNormal = Vector3.up; // refreshed by OnControllerColliderHit during Move
            controller.Move(velocity * dt + push);
            push = Vector3.zero;

            RotateTowards(moveDirection, dt);
        }

        // controller.isGrounded is the result of the last Move call.
        private void UpdateGroundedState()
        {
            bool wasGrounded = IsGrounded;
            IsGrounded = controller.isGrounded;
            if (IsGrounded) lastGroundedTime = Time.time;
            if (IsGrounded && !wasGrounded) Landed?.Invoke(-verticalVelocity);
        }

        // Turns the 2D stick/WASD value into a world direction on the ground plane, relative to the camera.
        private Vector3 GetCameraRelativeInput()
        {
            if (MovementLocked) return Vector3.zero;
            Vector2 raw = Vector2.ClampMagnitude(input.Move, 1f);
            Vector3 forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            return forward * raw.y + right * raw.x;
        }

        private void UpdateHorizontalVelocity(Vector3 moveDirection, float dt)
        {
            bool hasInput = moveDirection.sqrMagnitude > 0.01f;
            IsSprinting = hasInput && input.SprintHeld && !stance.IsCrouching && !IsDragging;

            float targetSpeed = IsDragging ? settings.dragSpeed
                : stance.IsCrouching ? settings.crouchSpeed
                : IsSprinting ? settings.sprintSpeed
                : settings.walkSpeed;
            Vector3 targetVelocity = moveDirection * targetSpeed; // analog stick: half push = half speed

            float rate = !IsGrounded ? settings.airAcceleration
                : hasInput ? settings.acceleration
                : settings.deceleration;
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, rate * dt);
        }

        private void UpdateVerticalVelocity(float dt)
        {
            if (IsGrounded && verticalVelocity < 0f) verticalVelocity = settings.groundedGravity;

            bool jumpBuffered = Time.time - lastJumpPressedTime <= settings.jumpBufferTime;
            bool canJump = Time.time - lastGroundedTime <= settings.coyoteTime && !stance.IsCrouching;
            if (jumpBuffered && canJump && !MovementLocked && !IsDragging)
            {
                verticalVelocity = Mathf.Sqrt(2f * settings.jumpHeight * -settings.gravity); // v = sqrt(2gh)
                lastJumpPressedTime = float.NegativeInfinity;
                lastGroundedTime = float.NegativeInfinity;
                Jumped?.Invoke();
            }

            verticalVelocity = Mathf.Max(verticalVelocity + settings.gravity * dt, -settings.maxFallSpeed);
        }

        // On a slope steeper than the limit the controller would get stuck, so push it down along the slope.
        private Vector3 GetSteepSlopeSlide()
        {
            if (!IsGrounded || !IsTooSteep(groundNormal) || IsOnlyTouchingAnEdge()) return Vector3.zero;
            return Vector3.ProjectOnPlane(Vector3.down, groundNormal).normalized * settings.steepSlopeSlideSpeed;
        }

        private bool IsTooSteep(Vector3 normal) => Vector3.Angle(normal, Vector3.up) > controller.slopeLimit;

        // The round foot of the controller also reports a "steep" normal on the edge of a step or the side of a staircase,
        // and sliding off it would stop him there. So look straight down under his middle: walkable ground within one step
        // means it is only an edge. (On a real steep slope that ground is steep too; on a high ledge there is none.)
        private bool IsOnlyTouchingAnEdge()
        {
            Vector3 origin = transform.position + Vector3.up * settings.stepOffset;
            return Physics.Raycast(origin, Vector3.down, out RaycastHit ground, settings.stepOffset * 2f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) && !IsTooSteep(ground.normal);
        }

        private void RotateTowards(Vector3 moveDirection, float dt)
        {
            if (moveDirection.sqrMagnitude < 0.01f) return;
            if (IsDragging) moveDirection = -moveDirection; // his back goes first, his face stays on the body
            float targetYaw = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg;
            float yaw = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetYaw, ref rotationVelocity,
                IsDragging ? settings.dragTurnTime : settings.rotationSmoothTime, Mathf.Infinity, dt);
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        // Called by the CharacterController during Move. Only hits below us count as ground.
        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (hit.moveDirection.y < -0.3f) groundNormal = hit.normal;
        }
    }
}
