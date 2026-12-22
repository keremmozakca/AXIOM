// SUSPICION — a value from 0 to 1 that fills while the NPC sees the player and slowly drains when it does not.
//   fill per second = fillRate × visibility × distance multiplier (near = fast, far edge of vision = slow)
// The brain compares it with the profile thresholds: 0.3 → Suspicious, 1.0 → Chase.
// ValueChanged is the event the world-space suspicion indicator listens to (no polling).
using System;
using UnityEngine;

namespace Axiom.AI
{
    public class SuspicionMeter : MonoBehaviour
    {
        [SerializeField] private PerceptionProfile profile;

        public float Value { get; private set; }
        public event Action<float> ValueChanged;

        public void Tick(float visibility, float distance, float visionRange, float deltaTime)
        {
            float change;
            if (visibility > 0f)
            {
                float closeness = 1f - Mathf.Clamp01(distance / Mathf.Max(visionRange, 0.01f)); // 0 far .. 1 near
                float distanceMultiplier = Mathf.Lerp(profile.distanceFillMultiplier.x, profile.distanceFillMultiplier.y, closeness);
                change = profile.suspicionFillRate * visibility * distanceMultiplier * deltaTime;
            }
            else
            {
                change = -profile.suspicionDrainRate * deltaTime;
            }
            Set(Value + change);
        }

        public void SetFull() => Set(1f);

        // MaskRecognition swaps the fill rules when Lucian puts on the mask (a known student becomes a stranger).
        public void SetProfile(PerceptionProfile newProfile) => profile = newProfile;

        public void Clear() => Set(0f);

        private void Set(float value)
        {
            value = Mathf.Clamp01(value);
            if (Mathf.Approximately(value, Value)) return;
            Value = value;
            ValueChanged?.Invoke(Value);
        }
    }
}
