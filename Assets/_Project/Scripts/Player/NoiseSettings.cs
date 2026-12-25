// How loud the player is. Radii come from the GDD: walking 3 m, sprinting 8 m, crouching silent.
// Read by PlayerNoiseEmitter; guards hear a noise if their NavMesh path to it is short enough.
using UnityEngine;

namespace Axiom.Player
{
    [CreateAssetMenu(fileName = "NoiseSettings", menuName = "AXIOM/Player/Noise Settings")]
    public class NoiseSettings : ScriptableObject
    {
        [Header("Footstep noise radius (m)")]
        [Min(0f)] public float walkRadius = 3f;
        [Min(0f)] public float sprintRadius = 8f;
        [Tooltip("0 = crouch-walking makes no sound at all.")]
        [Min(0f)] public float crouchRadius = 0f;

        [Header("Seconds between footstep noises")]
        [Min(0.05f)] public float walkStepInterval = 0.5f;
        [Min(0.05f)] public float sprintStepInterval = 0.33f;

        [Header("Dragging a body")]
        [Tooltip("The boots scrape over the floor.")]
        [Min(0f)] public float dragRadius = 2.5f;
        [Min(0.05f)] public float dragInterval = 0.8f;

        [Header("Landing after a jump or fall")]
        [Min(0f)] public float landingRadius = 6f;
        [Tooltip("Landings slower than this (m/s) are silent.")]
        [Min(0f)] public float landingMinFallSpeed = 6f;
    }
}
