// NPC MOVEMENT — how an NPC walks and turns, shared by the guard and civilian states (brain.Movement).
// A plain C# class, not a component: GuardBrain and CivilianBrain create it in Awake with their NavMeshAgent,
// transform and turn speed (degrees per second, from their profile).
//   MoveTo      : walk to a point at a speed (the point is snapped onto the NavMesh first).
//   Stop        : stand still and forget the path (he still brakes over a step).
//   Halt        : the same, but dead on the spot.
//   HasArrived  : the path is done (or there is none).
//   FaceTowards / FaceRotation : turn on the spot at the profile's turn speed.
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.AI
{
    public class NpcMovement
    {
        private readonly NavMeshAgent agent;
        private readonly Transform transform;
        private readonly float turnSpeed;

        public NpcMovement(NavMeshAgent agent, Transform transform, float turnSpeed)
        {
            this.agent = agent;
            this.transform = transform;
            this.turnSpeed = turnSpeed;
            agent.angularSpeed = turnSpeed;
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

        public void Halt()
        {
            Stop();
            agent.velocity = Vector3.zero;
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
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rotation, turnSpeed * deltaTime);
        }
    }
}
