// Standing and crouching. Crouching shrinks the CharacterController, lowers the camera target and the
// placeholder body, and PlayerMotor reads IsCrouching to use the crouch speed.
// The player refuses to stand up while something is above their head (a SphereCast checks the space).
// Later the stealth system will read IsCrouching for the 50 % visibility rule from the GDD.
using System;
using UnityEngine;

namespace Axiom.Player
{
    public class PlayerStance : MonoBehaviour
    {
        [SerializeField] private PlayerMovementSettings settings;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private CharacterController controller;
        [Tooltip("Child that Cinemachine follows. Its height follows the stance.")]
        [SerializeField] private Transform cameraTarget;
        [Tooltip("Optional placeholder body (a 2 m capsule mesh) that is squashed while crouching.")]
        [SerializeField] private Transform placeholderBody;
        [Tooltip("Layers that block standing up. Do not include the Player layer.")]
        [SerializeField] private LayerMask ceilingMask = ~0;

        public bool IsCrouching { get; private set; }
        public event Action<bool> CrouchChanged;
        // Set while he drags a body: he stays bent down, whatever the crouch key says.
        public bool ForceCrouch { get; set; }

        private bool wantsToCrouch;
        private float currentHeight;

        private void Awake()
        {
            currentHeight = settings.standingHeight;
            ApplyHeight(currentHeight);
        }

        private void OnEnable()
        {
            input.CrouchPressed += OnCrouchPressed;
            input.CrouchReleased += OnCrouchReleased;
        }

        private void OnDisable()
        {
            input.CrouchPressed -= OnCrouchPressed;
            input.CrouchReleased -= OnCrouchReleased;
        }

        private void OnCrouchPressed() => wantsToCrouch = !settings.crouchIsToggle || !wantsToCrouch;

        private void OnCrouchReleased()
        {
            if (!settings.crouchIsToggle) wantsToCrouch = false;
        }

        private void Update()
        {
            // Sprinting while crouched means "stand up and run".
            if (IsCrouching && input.SprintHeld && input.Move.sqrMagnitude > 0.01f) wantsToCrouch = false;

            bool crouch = wantsToCrouch || ForceCrouch;
            if (crouch != IsCrouching && (crouch || CanStandUp()))
            {
                IsCrouching = crouch;
                CrouchChanged?.Invoke(IsCrouching);
            }

            float targetHeight = IsCrouching ? settings.crouchHeight : settings.standingHeight;
            if (Mathf.Approximately(currentHeight, targetHeight)) return;
            currentHeight = Mathf.MoveTowards(currentHeight, targetHeight, settings.crouchTransitionSpeed * Time.deltaTime);
            ApplyHeight(currentHeight);
        }

        // Casts a sphere from the top of the crouched capsule up to the standing height.
        private bool CanStandUp()
        {
            float radius = controller.radius * 0.95f;
            Vector3 origin = transform.position + Vector3.up * (currentHeight - controller.radius);
            float distance = settings.standingHeight - currentHeight;
            return !Physics.SphereCast(origin, radius, Vector3.up, out _, distance, ceilingMask,
                QueryTriggerInteraction.Ignore);
        }

        private void ApplyHeight(float height)
        {
            controller.height = height;
            controller.center = new Vector3(0f, height * 0.5f, 0f);

            float t = Mathf.InverseLerp(settings.crouchHeight, settings.standingHeight, height);
            Vector3 targetPos = cameraTarget.localPosition;
            targetPos.y = Mathf.Lerp(settings.crouchCameraHeight, settings.standingCameraHeight, t);
            cameraTarget.localPosition = targetPos;

            if (placeholderBody == null) return;
            placeholderBody.localScale = new Vector3(placeholderBody.localScale.x, height * 0.5f, placeholderBody.localScale.z);
            placeholderBody.localPosition = new Vector3(0f, height * 0.5f, 0f);
        }
    }
}
