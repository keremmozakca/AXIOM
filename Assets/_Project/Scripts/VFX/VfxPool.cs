// VFX POOL — the one-shot particle effects of the level (sound rings, dust puffs, spark bursts). Every effect is a
// ParticleSystem pre-placed under Pools/VfxPool in edit mode (Play On Awake off), so nothing is created at runtime
// (GDD: temporary objects come from a pool). Play(kind, ...) moves the next system of that kind to the spot and
// restarts it; when all of them are busy the oldest one is reused (round robin).
using System;
using UnityEngine;

namespace Axiom.VFX
{
    public enum VfxKind { SoundRing, Dust, Sparks, MuzzleFlash }

    public class VfxPool : MonoBehaviour
    {
        [Serializable]
        public struct Entry
        {
            public VfxKind kind;
            public ParticleSystem[] systems;
        }

        [SerializeField] private Entry[] effects;

        private int[] next;

        private void Awake() => next = new int[effects.Length];

        public void Play(VfxKind kind, Vector3 position, Quaternion rotation, float scale = 1f)
        {
            for (int i = 0; i < effects.Length; i++)
            {
                if (effects[i].kind != kind || effects[i].systems.Length == 0) continue;
                ParticleSystem system = effects[i].systems[next[i]];
                next[i] = (next[i] + 1) % effects[i].systems.Length;
                system.transform.SetPositionAndRotation(position, rotation);
                system.transform.localScale = Vector3.one * scale; // the systems use Hierarchy scaling
                system.Clear(true);
                system.Play(true);
                return;
            }
        }
    }
}
