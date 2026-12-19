// GUARD MOVEMENT — how a guard walks and turns, shared by all guard states (brain.Movement).
// A plain C# class, not a component: GuardBrain creates it in Awake with its NavMeshAgent, transform and profile.
//   MoveTo      : walk to a point at a speed (the point is snapped onto the NavMesh first).
//   Stop        : stand still and forget the path.
//   HasArrived  : the path is done (or there is none).
//   FaceTowards / FaceRotation : turn on the spot at the profile's turn speed.
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.AI.Guard
{
    public class GuardMovement
    {
        private readonly NavMeshAgent agent;
        private readonly Transform transform;
        private readonly GuardProfile profile;

        public GuardMovement(NavMeshAgent agent, Transform transform, GuardProfile profile)
        {
            this.agent = agent;
            this.transform = transform;
            this.profile = profile;
            agent.angularSpeed = profile.turnSpeed;
        }

        public void MoveTo(Vector3 destination, float speed, float stoppingDistance = 0.3f)
        {
            agent.isStopped = false;
            agent.speed = speed;
            agent.stoppingDistance = stoppingDistance;
            if (NavMesh.SamplePosition(destination, out NavMeshHit hit, 2f, NavMesh.AllAreas))
                agent.SetDestination(hit.position);
        }

        public void Stop()
        {
            agent.isStopped = true;
            agent.ResetPath();
        }

        public bool HasArrived() =>
            !agent.pathPending && (!agent.hasPath || agent.remainingDistance <= agent.stoppingDistance + 0.1f);

        // Asks for the same destination again (StuckDetector: the agent stopped moving on its way).
        public void Repath()
        {
            if (agent.hasPath) agent.SetDestination(agent.destination);
        }

        public void FaceTowards(Vector3 point, float deltaTime)
        {
            Vector3 direction = point - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.01f) return;
            FaceRotation(Quaternion.LookRotation(direction), deltaTime);
        }

        public void FaceRotation(Quaternion rotation, float deltaTime)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rotation, profile.turnSpeed * deltaTime);
        }
    }
}
