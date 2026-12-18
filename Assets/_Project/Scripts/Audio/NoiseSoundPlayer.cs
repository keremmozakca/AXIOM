// NOISE → SOUND. Listens to the same NoiseEventChannel as the guards' HearingSensor and plays a sound for every
// noise event, at the place it happened. So what the player hears and what the guards hear are always the same
// thing (GDD): a sprinting step that carries 8 m to a guard is also louder for the player than a 3 m walking step,
// and a crouched step makes no noise event, so it is silent for both.
// Volume = sqrt(noise radius / reference radius), clamped to 0..1. One noise type may have several sounds
// (a takedown is a punch and a body falling).
using System;
using Axiom.Core.Events;
using UnityEngine;

namespace Axiom.Audio
{
    public class NoiseSoundPlayer : MonoBehaviour
    {
        [Serializable]
        public struct Entry
        {
            public NoiseType type;
            public SoundSet sound;
            [Tooltip("Noise radius (m) that plays at full volume. 0 = always full volume.")]
            public float referenceRadius;
        }

        [SerializeField] private NoiseEventChannel noiseChannel;
        [SerializeField] private AudioOneShotPool pool;
        [SerializeField] private Entry[] sounds;
        [Tooltip("Write every played sound to the Console (off by default; handy in the demo).")]
        [SerializeField] private bool logSounds;

        private void OnEnable() => noiseChannel.Raised += OnNoise;

        private void OnDisable() => noiseChannel.Raised -= OnNoise;

        private void OnNoise(NoiseEvent noise)
        {
            foreach (Entry entry in sounds)
            {
                if (entry.type != noise.Type) continue;
                float volume = entry.referenceRadius > 0f
                    ? Mathf.Clamp01(Mathf.Sqrt(noise.Radius / entry.referenceRadius))
                    : 1f;
                pool.Play(entry.sound, noise.Position, volume);
                if (logSounds) Debug.Log($"[AXIOM] sound {entry.sound.name} (volume {volume:0.00}) at {noise.Position}", this);
            }
        }
    }
}
