// Turns the camera target (child of the player) with the mouse or the right stick.
// Cinemachine's Third Person Follow copies this target's rotation, so this script decides where the camera looks;
// PlayerMotor then moves relative to the camera. Yaw and pitch are kept here, so the camera does not spin
// when the character body turns.
// Runs early in LateUpdate (after the motor has turned the body, before the Cinemachine Brain moves the camera).
using UnityEngine;

namespace Axiom.Player
{
    [DefaultExecutionOrder(-100)]
    public class PlayerCameraLook : MonoBehaviour
    {
        [SerializeField] private CameraLookSettings settings;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private Transform cameraTarget;

        private float yaw;
        private float pitch;

        private void Awake()
        {
            yaw = cameraTarget.eulerAngles.y;
            pitch = 0f;
        }

        private void LateUpdate()
        {
            Vector2 look = input.Look;

            // Mouse delta is pixels this frame; stick is -1..1 and must be scaled by time.
            float scale = input.LookIsFromPointer
                ? settings.mouseSensitivity
                : settings.gamepadDegreesPerSecond * Time.deltaTime;

            yaw += look.x * scale;
            pitch += look.y * scale * (settings.invertY ? 1f : -1f);
            pitch = Mathf.Clamp(pitch, settings.minPitch, settings.maxPitch);

            cameraTarget.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }
    }
}
