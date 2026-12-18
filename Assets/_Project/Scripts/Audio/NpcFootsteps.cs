// Footstep sounds for an NPC, timed by how fast its NavMeshAgent really moves: one step every
// stepLength metres, so a chasing guard's steps come faster than a patrolling guard's.
// These are only sounds: guards do not hear each other's steps (no noise event), only the player hears them.
// A guard that stands still (or lies unconscious) makes no steps.
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.Audio
{
    public class NpcFootsteps : MonoBehaviour
    {
        [SerializeField] private NavMeshAgent agent;
        [Tooltip("3D AudioSource on the NPC.")]
        [SerializeField] private AudioSource source;
        [SerializeField] private SoundSet steps;
        [Tooltip("Metres covered per step.")]
        [SerializeField, Min(0.1f)] private float stepLength = 0.75f;
        [Tooltip("Below this speed (m/s) the NPC counts as standing still.")]
        [SerializeField, Min(0f)] private float minSpeed = 0.3f;

        private float distanceSinceStep;

        private void Update()
        {
            Vector3 velocity = agent.velocity;
            velocity.y = 0f;
            float speed = velocity.magnitude;
            if (speed < minSpeed)
            {
                distanceSinceStep = 0f;
                return;
            }

            distanceSinceStep += speed * Time.deltaTime;
            if (distanceSinceStep < stepLength) return;
            distanceSinceStep = 0f;
            steps.PlayOn(source);
        }
    }
}
