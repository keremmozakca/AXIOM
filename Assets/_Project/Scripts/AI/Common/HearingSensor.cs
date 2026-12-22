// HEARING — listens to the NoiseEventChannel. A noise is heard when:
//   1. the straight-line distance is inside the noise radius × hearing multiplier (cheap early exit), and
//   2. the NavMesh path from the NPC to the noise is shorter than radius × pathLengthFactor (1.5).
// Why the path: a sound behind a wall is muffled. The wall itself does not stop the check, but the path
// around it is long, so a guard on the other side of a thick wall does not hear quiet footsteps.
// When a noise is heard, NoiseHeard fires with its position; the brain decides what to do with it.
using System;
using Axiom.Core;
using Axiom.Core.Events;
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.AI
{
    public class HearingSensor : MonoBehaviour, INoiseListener
    {
        [SerializeField] private PerceptionProfile profile;
        [SerializeField] private NoiseEventChannel noiseChannel;

        public event Action<NoiseEvent> NoiseHeard;

        private NavMeshPath path;

        private void Awake() => path = new NavMeshPath();

        private void OnEnable() => noiseChannel.Raised += OnNoise;

        private void OnDisable() => noiseChannel.Raised -= OnNoise;

        public void OnNoise(NoiseEvent noise)
        {
            if (CanHear(noise)) NoiseHeard?.Invoke(noise);
        }

        // The rule itself, without telling the brain. GuardSquad asks it to find out who else heard the noise.
        public bool CanHear(NoiseEvent noise)
        {
            if (noise.Source == gameObject) return false; // ignore our own gunshots
            float radius = noise.Radius * profile.hearingMultiplier;

            // 1. Straight-line distance
            if ((noise.Position - transform.position).sqrMagnitude > radius * radius) return false;

            // 2. Path length on the NavMesh
            if (!NavMesh.SamplePosition(noise.Position, out NavMeshHit hit, 2f, NavMesh.AllAreas)) return false;
            if (!NavPaths.TryWalkingDistance(transform.position, hit.position, path, out float distance)) return false;
            return distance <= radius * profile.pathLengthFactor;
        }
    }
}
