// GUARD BRAIN — runs the guard's state machine. Every frame:
//   1. Sense:  VisionSensor measures visibility, SuspicionMeter fills or drains.
//   2. Act:    the current state's Tick moves or turns the guard.
//   3. Decide: ChooseNextState() checks the transitions of the current state (the arrows of the GDD diagram).
// Noises (HearingSensor) and radio calls (AlertBroadcaster) arrive as events; they only set the
// PointOfInterest and a "new stimulus" flag, which ChooseNextState reads.
// A takedown (KnockOut) switches to the permanent Unconscious state: from then on the brain does nothing.
// The helpers at the bottom (MoveTo, Stop, FaceTowards...) are shared by all state classes.
using System;
using Axiom.Core.Events;
using Axiom.Player;
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.AI.Guard
{
    public class GuardBrain : MonoBehaviour
    {
        [SerializeField] private GuardProfile profile;
        [SerializeField] private NavMeshAgent agent;
        [SerializeField] private VisionSensor vision;
        [SerializeField] private HearingSensor hearing;
        [SerializeField] private SuspicionMeter suspicion;
        [SerializeField] private AlertBroadcaster radio;
        [SerializeField] private StuckDetector stuckDetector;
        [SerializeField] private NoiseEventChannel noiseChannel;
        [SerializeField] private StealthTarget target;
        [Tooltip("Leave empty for a stationary guard: it stands at the spot where it was placed.")]
        [SerializeField] private PatrolRoute patrolRoute;
        [Tooltip("Write every state change and attack to the Console (off by default; handy in the demo).")]
        [SerializeField] private bool logTransitions;

        public event Action<string> StateChanged;
        public event Action<string> Barked; // voice lines, for the future bark/audio system

        public GuardProfile Profile => profile;
        public NavMeshAgent Agent => agent;
        public VisionSensor Vision => vision;
        public SuspicionMeter Suspicion => suspicion;
        public StealthTarget Target => target;
        public PatrolRoute Route => patrolRoute;
        public string CurrentStateName => current?.Name ?? "-";
        public bool IsInCombat => current == chase || current == attack;
        public bool IsCalm => current == null || current == patrol;
        public bool IsUnconscious => current == unconscious;

        public Vector3 PointOfInterest { get; private set; }       // last thing seen or heard
        public Vector3 LastKnownPlayerPosition { get; private set; }
        public Vector3 PostPosition { get; private set; }          // where the guard was placed
        public Quaternion PostRotation { get; private set; }

        private GuardPatrolState patrol;
        private GuardSuspiciousState suspicious;
        private GuardInvestigateState investigate;
        private GuardChaseState chase;
        private GuardAttackState attack;
        private GuardSearchState search;
        private GuardUnconsciousState unconscious;
        private IState current;
        private bool hasNewStimulus;

        private void Awake()
        {
            PostPosition = transform.position;
            PostRotation = transform.rotation;
            agent.angularSpeed = profile.turnSpeed;
            patrol = new GuardPatrolState(this);
            suspicious = new GuardSuspiciousState(this);
            investigate = new GuardInvestigateState(this);
            chase = new GuardChaseState(this);
            attack = new GuardAttackState(this);
            search = new GuardSearchState(this);
            unconscious = new GuardUnconsciousState(this);
        }

        private void OnEnable()
        {
            hearing.NoiseHeard += OnNoiseHeard;
            radio.AlertReceived += OnAlertReceived;
            stuckDetector.Stuck += OnStuck;
        }

        private void OnDisable()
        {
            hearing.NoiseHeard -= OnNoiseHeard;
            radio.AlertReceived -= OnAlertReceived;
            stuckDetector.Stuck -= OnStuck;
        }

        private void Start() => ChangeState(patrol);

        private void Update()
        {
            if (IsUnconscious) return; // knocked out: no senses, no decisions
            float dt = Time.deltaTime;

            // 1. Sense
            vision.Sense();
            suspicion.Tick(vision.Visibility, vision.DistanceToTarget, vision.CurrentRange, dt);
            if (vision.CanSeeTarget)
            {
                LastKnownPlayerPosition = target.Position;
                PointOfInterest = target.Position;
            }

            // 2. Act
            current.Tick(dt);

            // 3. Decide
            IState next = ChooseNextState();
            hasNewStimulus = false;
            if (next != current) ChangeState(next);
        }

        // All transitions of the guard state machine, one block per state (same as the GDD diagram).
        private IState ChooseNextState()
        {
            bool sees = vision.CanSeeTarget;
            float level = suspicion.Value;
            bool alertedSighting = sees && level >= profile.suspiciousThreshold;

            if (current == patrol)
            {
                if (level >= profile.suspiciousThreshold) return suspicious;
                if (hasNewStimulus) return investigate;
            }
            else if (current == suspicious)
            {
                if (level >= profile.chaseThreshold) return chase;
                if (level <= 0f) return investigate; // lost interest: go and check the spot
            }
            else if (current == investigate)
            {
                if (alertedSighting) return chase;
                if (investigate.IsDone) return search;
            }
            else if (current == chase)
            {
                if (sees && vision.DistanceToTarget <= profile.engageRange) return attack;
                if (chase.TimeSinceSeen >= profile.loseSightTime) return search;
            }
            else if (current == attack)
            {
                if (!sees || vision.DistanceToTarget > profile.pistolRange) return chase; // wider than engageRange on purpose
            }
            else if (current == search)
            {
                if (alertedSighting) return chase;
                if (hasNewStimulus) return investigate;
                if (search.IsDone) return patrol;
            }
            return current;
        }

        private void ChangeState(IState next)
        {
            Log($"{CurrentStateName} -> {next.Name} (suspicion {suspicion.Value:0.00}, player {vision.DistanceToTarget:0.0} m, " +
                $"{(target.IsLit ? "lit" : "dark")}, vision range {vision.CurrentRange:0.0} m)");
            current?.Exit();
            current = next;
            current.Enter();
            StateChanged?.Invoke(current.Name);
        }

        private void OnNoiseHeard(NoiseEvent noise)
        {
            Log($"heard {noise.Type} {Vector3.Distance(transform.position, noise.Position):0.0} m away");
            ReceiveStimulus(noise.Position);
        }

        private void OnAlertReceived(Vector3 reportedPoint) => ReceiveStimulus(reportedPoint);

        // Noises, radio calls and found bodies all end here: "go and look at this point".
        public void ReceiveStimulus(Vector3 point)
        {
            if (IsInCombat || IsUnconscious) return; // busy with the player, or knocked out
            PointOfInterest = point;
            hasNewStimulus = true;
        }

        // Called by GuardTakedownTarget. Permanent: there is no transition out of Unconscious.
        public void KnockOut()
        {
            if (!IsUnconscious) ChangeState(unconscious);
        }

        private void OnStuck()
        {
            if (current == patrol) patrol.SkipToNextWaypoint();
            else if (current == search) search.GoToNextPoint();
            else if (agent.hasPath) agent.SetDestination(agent.destination);
        }

        // ---------- Helpers used by the states ----------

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

        public void Bark(string line) => Barked?.Invoke(line);

        // Debug output for the demo, only when "Log Transitions" is ticked on this guard.
        public void Log(string message)
        {
            if (logTransitions) Debug.Log($"[AXIOM] {name}: {message}", this);
        }

        public void BroadcastAlert(Vector3 point) => radio.Broadcast(point, profile.radioRadius);

        public void EmitNoise(NoiseType type, float radius) =>
            noiseChannel.Raise(new NoiseEvent(transform.position, radius, type, gameObject));

#if UNITY_EDITOR
        // Shows the current state and suspicion above the guard in the Scene view (handy during the live demo).
        private void OnDrawGizmos()
        {
            string suspicionText = suspicion != null ? $" {suspicion.Value:P0}" : string.Empty;
            UnityEditor.Handles.Label(transform.position + Vector3.up * 2.4f, CurrentStateName + suspicionText);
        }
#endif
    }
}
