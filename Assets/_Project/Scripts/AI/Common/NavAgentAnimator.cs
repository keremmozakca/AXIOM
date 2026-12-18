// Feeds the Animator's Speed parameter (m/s) from the NavMeshAgent's real velocity, so the walk/run
// animation always matches how fast the NPC actually moves: a guard that switches to Chase speeds up and
// its legs speed up with it. Works for every NPC type (guards now, civilians later).
// The clips are in-place and root motion is off: the agent moves the NPC, the Animator only follows.
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.AI
{
    public class NavAgentAnimator : MonoBehaviour
    {
        [SerializeField] private NavMeshAgent agent;
        [Tooltip("The Animator on the character model (a child of the NPC).")]
        [SerializeField] private Animator animator;
        [Tooltip("Seconds to smooth Speed so starting and stopping blend instead of snapping.")]
        [SerializeField] private float speedDampTime = 0.15f;

        private static readonly int SpeedId = Animator.StringToHash("Speed");

        // Only the horizontal part counts: walking down a ramp should not look faster than walking on flat ground.
        private void Update()
        {
            Vector3 velocity = agent.velocity;
            velocity.y = 0f;
            animator.SetFloat(SpeedId, velocity.magnitude, speedDampTime, Time.deltaTime);
        }
    }
}
