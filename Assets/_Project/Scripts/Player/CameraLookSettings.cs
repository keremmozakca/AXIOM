// Tunable camera-look values: mouse and gamepad sensitivity, invert Y and pitch limits.
// Read by PlayerCameraLook. The settings menu will later write sensitivity and invert Y into this asset.
using UnityEngine;

namespace Axiom.Player
{
    [CreateAssetMenu(fileName = "CameraLookSettings", menuName = "AXIOM/Player/Camera Look Settings")]
    public class CameraLookSettings : ScriptableObject
    {
        [Tooltip("Degrees the camera turns per pixel of mouse movement.")]
        [Min(0f)] public float mouseSensitivity = 0.12f;

        [Tooltip("Degrees per second the camera turns with the right stick fully pushed.")]
        [Min(0f)] public float gamepadDegreesPerSecond = 180f;

        public bool invertY;

        [Tooltip("Lowest pitch (looking up), in degrees.")]
        [Range(-89f, 0f)] public float minPitch = -40f;

        [Tooltip("Highest pitch (looking down), in degrees.")]
        [Range(0f, 89f)] public float maxPitch = 70f;
    }
}
