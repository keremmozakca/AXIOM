// GUARD BRAIN — runs the guard's state machine. Every frame:
//   1. Sense:  GuardPerception (vision + suspicion; remembers where the player was seen).
//   2. Act:    the current state's Tick moves or turns the guard (through NpcMovement).
//   3. Decide: ChooseNextState() checks the transitions of the current state (the arrows of the GDD diagram).
// Noises (HearingSensor) and radio calls (AlertBroadcaster) arrive as events; they only set the
// PointOfInterest and a "new stimulus" flag in GuardPerception, which ChooseNextState reads.
// A takedown (KnockOut) switches to the permanent Unconscious state: from then on the brain does nothing.
// A Volta trap (Stun, through GuardStunReceiver) switches to Stunned for a few seconds: no senses, then Investigate.
// A Mesmer order (Command, through GuardCommandReceiver) switches to Commanded: no senses, then Patrol.
// Walking and turning live in NpcMovement, what the guard knows in GuardPerception (both plain classes).
using System;
using Axiom.Core;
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
        public NpcMovement Movement { get; private set; }
        public string CurrentStateName => current?.Name ?? "-";
        public bool IsInCombat => current == chase || current == attack;
        public bool IsCalm => current == null || current == patrol;
        public bool IsUnconscious => current == unconscious;
        public bool IsStunned => current == stunned;
        public bool IsCommanded => current == commanded;

        public Vector3 PointOfInterest => perception.PointOfInterest;       // last thing seen or heard
        public Vector3 LastKnownPlayerPosition => perception.LastKnownPlayerPosition;
        public Vector3 PostPosition { get; private set; }          // where the guard was placed
        public Quaternion PostRotation { get; private set; }

        private GuardPatrolState patrol;
        private GuardSuspiciousState suspicious;
        private GuardInvestigateState investigate;
        private GuardChaseState chase;
        private GuardAttackState attack;
        private GuardSearchState search;
        private GuardUnconsciousState unconscious;
        private GuardStunnedState stunned;
        private GuardCommandedState commanded;
        private IState current;
        private GuardPerception perception;

        private void Awake()
        {
            PostPosition = transform.position;
            PostRotation = transform.rotation;
            Movement = new NpcMovement(agent, transform, profile.turnSpeed);
            perception = new GuardPerception(vision, suspicion, target);
            patrol = new GuardPatrolState(this);
            suspicious = new GuardSuspiciousState(this);
            investigate = new GuardInvestigateState(this);
            chase = new GuardChaseState(this);
            attack = new GuardAttackState(this);
            search = new GuardSearchState(this);
            unconscious = new GuardUnconsciousState(this);
            stunned = new GuardStunnedState(this);
            commanded = new GuardCommandedState(this);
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

            // 1. Sense (a stunned or commanded guard senses nothing)
            if (!IsStunned && !IsCommanded) perception.Sense(dt);

            // 2. Act
            current.Tick(dt);

            // 3. Decide
            IState next = ChooseNextState();
            perception.ClearStimulus();
            if (next != current) ChangeState(next);
        }

        // All transitions of the guard state machine, one block per state (same as the GDD diagram).
        private IState ChooseNextState()
        {
            bool sees = vision.CanSeeTarget;
            float level = suspicion.Value;
            bool alertedSighting = sees && level >= profile.suspiciousThreshold;
            bool hasNewStimulus = perception.HasNewStimulus;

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
            else if (current == stunned)
            {
                if (stunned.IsDone) return investigate; // gets up and looks around where it happened
            }
            else if (current == commanded)
            {
                if (commanded.IsDone) return patrol; // the order is carried out and forgotten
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
            perception.Receive(point);
        }

        // Called by GuardStunReceiver (Volta trap). The spot becomes the point of interest for Investigate.
        public void Stun(float seconds)
        {
            if (IsUnconscious) return;
            stunned.Duration = seconds;
            perception.Receive(transform.position);
            ChangeState(stunned);
        }

        // Called by GuardCommandReceiver (Mesmer Lens). atPoint runs when an OpenDoor order reaches the door.
        public void Command(MesmerOrder order, Vector3 point, float sleepSeconds, Action atPoint)
        {
            if (IsUnconscious) return;
            commanded.Order = order;
            commanded.Point = point;
            commanded.SleepSeconds = sleepSeconds;
            commanded.AtPoint = atPoint;
            ChangeState(commanded);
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
            else Movement.Repath();
        }

        // ---------- Voice, radio and noise (used by the states) ----------

        public void Bark(string line) => Barked?.Invoke(line);

        // Debug output for the demo, only when "Log Transitions" is ticked on this guard.
        public void Log(string message)
        {
            if (logTransitions) Debug.Log($"[AXIOM] {Time.time:0.00}s {name}: {message}", this);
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
