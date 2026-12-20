// NOISE → VFX. Like NoiseSoundPlayer, it listens to the shared NoiseEventChannel, so what guards hear is also what
// the player sees: a resonator's ring is drawn as expanding sound rings with the size of the noise, a takedown or
// a hard landing kicks up dust, machinery (a Volta discharge, the capacitor blowing, a gate's lock) throws sparks.
// Each entry maps one noise type to one pooled effect. Scale = noise radius / reference radius, clamped.
using System;
using Axiom.Core.Events;
using UnityEngine;

namespace Axiom.VFX
{
    public class NoiseVfxPlayer : MonoBehaviour
    {
        [Serializable]
        public struct Entry
        {
            public NoiseType type;
            public VfxKind effect;
            [Tooltip("Noise radius (m) that plays the effect at scale 1. 0 = always scale 1.")]
            public float referenceRadius;
            [Tooltip("Smallest and largest scale the effect may get.")]
            public Vector2 scaleRange;
        }

        [SerializeField] private NoiseEventChannel noiseChannel;
        [SerializeField] private VfxPool pool;
        [SerializeField] private Entry[] effects;

        private void OnEnable() => noiseChannel.Raised += OnNoise;

        private void OnDisable() => noiseChannel.Raised -= OnNoise;

        private void OnNoise(NoiseEvent noise)
        {
            foreach (Entry entry in effects)
            {
                if (entry.type != noise.Type) continue;
                float scale = entry.referenceRadius > 0f ? noise.Radius / entry.referenceRadius : 1f;
                scale = Mathf.Clamp(scale, entry.scaleRange.x, entry.scaleRange.y);
                pool.Play(entry.effect, noise.Position, Quaternion.identity, scale);
            }
        }
    }
}
