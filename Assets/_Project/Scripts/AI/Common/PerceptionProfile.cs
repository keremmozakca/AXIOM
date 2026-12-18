// Perception values shared by every NPC type: vision cone, suspicion speed and hearing.
// GuardProfile (and later CivilianProfile) inherit from this, so VisionSensor, SuspicionMeter and
// HearingSensor work for any NPC. Values come from the GDD and can be tuned live in the Inspector.
using UnityEngine;

namespace Axiom.AI
{
    public abstract class PerceptionProfile : ScriptableObject
    {
        [Header("Vision")]
        [Range(10f, 180f)] public float visionAngle = 110f;
        [Min(0f)] public float visionRange = 14f;
        [Tooltip("Visibility multiplier for a crouching player (GDD: 0.5).")]
        [Range(0f, 1f)] public float crouchVisibility = 0.5f;
        [Tooltip("Vision range multiplier while the player stands in the dark, outside every lamp's light (GDD: 14 m → 7 m).")]
        [Range(0f, 1f)] public float darkRangeMultiplier = 0.5f;

        [Header("Suspicion")]
        [Tooltip("Suspicion per second at full visibility (before the distance multiplier).")]
        [Min(0f)] public float suspicionFillRate = 0.6f;
        [Tooltip("Suspicion lost per second while the player is not visible.")]
        [Min(0f)] public float suspicionDrainRate = 0.15f;
        [Tooltip("Fill speed multiplier at the edge of vision (x, far) and right in front (y, near).")]
        public Vector2 distanceFillMultiplier = new Vector2(0.4f, 2.5f);
        [Range(0f, 1f)] public float suspiciousThreshold = 0.3f;
        [Range(0f, 1f)] public float chaseThreshold = 1f;

        [Header("Hearing")]
        [Tooltip("Scales every noise radius for this NPC (the hound will use 2).")]
        [Min(0f)] public float hearingMultiplier = 1f;
        [Tooltip("A noise is heard if the NavMesh path to it is shorter than radius × this (walls make paths longer).")]
        [Min(1f)] public float pathLengthFactor = 1.5f;
    }
}
