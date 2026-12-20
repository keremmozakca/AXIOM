// PROLOGUE ACTOR — a character of the prologue (Lenz, Kessler, his escort) that the Timeline moves around.
// No AI: an ActorWalkTrack clip calls WalkTo and the NavMeshAgent walks there on the NavMesh (round the desks,
// up the aisle ramp); NavAgentAnimator turns that speed into the walk animation. When the agent arrives it turns
// to face the direction the clip asked for. The actors are pre-placed in the scene; the Timeline's activation
// tracks show and hide them.
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.Story
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class PrologueActor : MonoBehaviour
    {
        [SerializeField] private NavMeshAgent agent;
        [SerializeField] private float turnSpeed = 240f;

        private Quaternion facing;
        private bool hasFacing;

        public void WalkTo(Vector3 destination, float speed, float faceYaw)
        {
            if (!agent.isOnNavMesh) return;
            agent.speed = speed;
            agent.isStopped = false;
            agent.SetDestination(destination);
            facing = Quaternion.Euler(0f, faceYaw, 0f);
            hasFacing = true;
        }

        private void Update()
        {
            if (!hasFacing || !agent.isOnNavMesh || agent.pathPending || agent.remainingDistance > agent.stoppingDistance) return;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, turnSpeed * Time.deltaTime);
        }
    }
}
