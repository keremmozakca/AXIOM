// STUCK DETECTOR — safety net for "NPCs never get stuck". If the agent has somewhere to go but has
// barely moved for StuckTime seconds, Stuck fires; the brain then sends it to the next waypoint or
// asks for a new path.
using System;
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.AI
{
    public class StuckDetector : MonoBehaviour
    {
        [SerializeField] private NavMeshAgent agent;
        [SerializeField, Min(0.1f)] private float stuckTime = 2f;
        [Tooltip("Below this speed (m/s) the agent counts as not moving.")]
        [SerializeField, Min(0f)] private float stuckSpeed = 0.1f;

        public event Action Stuck;

        private float timer;

        private void Update()
        {
            bool wantsToMove = agent.hasPath && !agent.isStopped && !agent.pathPending
                               && agent.remainingDistance > agent.stoppingDistance + 0.1f;
            if (!wantsToMove || agent.velocity.magnitude > stuckSpeed)
            {
                timer = 0f;
                return;
            }

            timer += Time.deltaTime;
            if (timer < stuckTime) return;
            timer = 0f;
            Stuck?.Invoke();
        }
    }
}
