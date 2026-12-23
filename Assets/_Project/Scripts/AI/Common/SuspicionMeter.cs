// SUSPICION — a value from 0 to 1 that fills while the NPC sees the player and slowly drains when it does not.
//   fill per second = fillRate (k) × difficulty × visibility, and visibility is VisionSensor's formula G · A · I · H · D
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

        public void Tick(float visibility, float deltaTime)
        {
            float perSecond = visibility > 0f
                ? profile.suspicionFillRate * profile.Difficulty.suspicionFill * visibility
                : -profile.suspicionDrainRate;
            Set(Value + perSecond * deltaTime);
        }

        public void SetFull() => Set(1f);

        // Something made him look up: at least this suspicious, never less than he already was.
        public void RaiseTo(float value) => Set(Mathf.Max(Value, value));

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
