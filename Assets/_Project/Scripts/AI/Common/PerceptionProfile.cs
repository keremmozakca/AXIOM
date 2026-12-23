// Perception values shared by every NPC type: vision cone, suspicion speed and hearing.
// GuardProfile (and later CivilianProfile) inherit from this, so VisionSensor, SuspicionMeter and
// HearingSensor work for any NPC. Values come from the GDD and can be tuned live in the Inspector.
using Axiom.Core;
using UnityEngine;

namespace Axiom.AI
{
    public abstract class PerceptionProfile : ScriptableObject
    {
        [Header("Difficulty")]
        [Tooltip("The level in force multiplies some of the values below (see DifficultyProfile). The values here are those of Normal.")]
        [SerializeField] private DifficultySettings difficulty;

        public DifficultyProfile Difficulty => difficulty.Active;

        [Header("Vision: where")]
        [Tooltip("Full width of the clear vision cone (110 = 55 degrees to each side).")]
        [Range(10f, 180f)] public float visionAngle = 110f;
        [Min(0f)] public float visionRange = 16f;
        [Tooltip("Angle factor at the edge of the cone (1 = as clear as straight ahead).")]
        [Range(0f, 1f)] public float coneEdgeFactor = 0.6f;
        [Tooltip("Side vision: out to this angle from straight ahead...")]
        [Range(0f, 180f)] public float sideAngle = 95f;
        [Tooltip("...and this far (m)...")]
        [Min(0f)] public float sideRange = 8f;
        [Tooltip("...with this angle factor.")]
        [Range(0f, 1f)] public float sideFactor = 0.3f;
        [Tooltip("Within this distance (m) the player is felt in front and beside the NPC, whatever the light.")]
        [Min(0f)] public float nearRange = 1.8f;
        [Tooltip("Near sense: out to this angle. Must stay outside the takedown arc (180 - 70 = 110).")]
        [Range(0f, 180f)] public float nearAngle = 110f;

        [Header("Vision: how clearly")]
        [Tooltip("Light factor in full darkness (1 = fully lit). In between it blends with the light level.")]
        [Range(0f, 1f)] public float darkFactor = 0.35f;
        [Range(0f, 1f)] public float crouchStillFactor = 0.3f;
        [Range(0f, 1f)] public float crouchMoveFactor = 0.5f;
        [Range(0f, 1f)] public float standStillFactor = 0.6f;
        [Tooltip("Motion factor while sprinting (walking = 1).")]
        [Min(1f)] public float sprintFactor = 1.4f;
        [Tooltip("Below this visibility the player is not noticed at all.")]
        [Range(0f, 0.2f)] public float minVisibility = 0.05f;
        [Tooltip("Knocked-out bodies only: vision range multiplier for a body lying in the dark.")]
        [Range(0f, 1f)] public float darkRangeMultiplier = 0.5f;

        [Header("Suspicion")]
        [Tooltip("k: suspicion per second at visibility 1 (straight ahead, close, lit, walking).")]
        [Min(0f)] public float suspicionFillRate = 0.9f;
        [Tooltip("Suspicion lost per second while the player is not visible.")]
        [Min(0f)] public float suspicionDrainRate = 0.15f;
        [Range(0f, 1f)] public float suspiciousThreshold = 0.3f;
        [Range(0f, 1f)] public float chaseThreshold = 1f;

        [Header("Hearing")]
        [Tooltip("Scales every noise radius for this NPC (the hound will use 2).")]
        [Min(0f)] public float hearingMultiplier = 1f;
        [Tooltip("A noise is heard if the NavMesh path to it is shorter than radius × this (walls make paths longer).")]
        [Min(1f)] public float pathLengthFactor = 1.5f;
    }
}
