// Turns the camera target (child of the player) with the mouse or the right stick.
// Cinemachine's Third Person Follow copies this target's rotation, so this script decides where the camera looks;
// PlayerMotor then moves relative to the camera. Yaw and pitch are kept here, so the camera does not spin
// when the character body turns.
// Runs early in LateUpdate (after the motor has turned the body, before the Cinemachine Brain moves the camera).
// The player's own choices from the settings menu (PlayerOptions) scale the sensitivity and can flip the Y axis.
using UnityEngine;

namespace Axiom.Player
{
    [DefaultExecutionOrder(-100)]
    public class PlayerCameraLook : MonoBehaviour
    {
        [SerializeField] private CameraLookSettings settings;
        [Tooltip("Optional. The settings menu's look sensitivity and invert Y.")]
        [SerializeField] private PlayerOptions options;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private Transform cameraTarget;

        private float yaw;
        private float pitch;
        private bool wasCursorLocked;
        private int pointerFramesToSkip;

        private void Awake()
        {
            yaw = cameraTarget.eulerAngles.y;
            pitch = 0f;
        }

        // Called after a teleport (checkpoint respawn) so the camera looks the way the player faces.
        public void ResetView(float newYaw)
        {
            yaw = newYaw;
            pitch = 0f;
            cameraTarget.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }

        private void LateUpdate()
        {
            Vector2 look = input.Look;
            bool fromPointer = input.LookIsFromPointer;

            // Ignore the mouse while the cursor is free (menus, clicking in the Editor), and for a few frames
            // after it gets locked: locking warps the cursor to the screen centre, which reads as one huge delta.
            bool cursorLocked = Cursor.lockState == CursorLockMode.Locked;
            if (cursorLocked && !wasCursorLocked) pointerFramesToSkip = 3;
            wasCursorLocked = cursorLocked;
            if (pointerFramesToSkip > 0) pointerFramesToSkip--;
            if (fromPointer && (!cursorLocked || pointerFramesToSkip > 0)) look = Vector2.zero;

            // Mouse delta is pixels this frame; stick is -1..1 and must be scaled by time.
            float scale = fromPointer
                ? settings.mouseSensitivity
                : settings.gamepadDegreesPerSecond * Time.deltaTime;
            bool invert = settings.invertY;
            if (options != null)
            {
                scale *= options.LookSensitivity;
                invert ^= options.InvertY;
            }

            yaw += look.x * scale;
            pitch += look.y * scale * (invert ? 1f : -1f);
            pitch = Mathf.Clamp(pitch, settings.minPitch, settings.maxPitch);

            cameraTarget.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }
    }
}
