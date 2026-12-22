// CIVILIAN BRAIN — runs a student's or janitor's state machine (GDD NPC type B, 6 states). Every frame:
//   1. Sense:  the same VisionSensor + SuspicionMeter as a guard: once suspicion is full the civilian is scared
//              of AXIOM. A gunshot or a takedown heard, or a knocked-out guard seen, scares it too.
//   2. Act:    the current state's Tick (walking and turning through NpcMovement).
//   3. Decide: ChooseNextState() — every transition in one place (the GDD's civilian table).
// A civilian never fights. It freezes (Notice), then cowers if AXIOM is close, runs to the nearest guard to
// report (the report goes out on the guards' radio channel), or flees to a safe point; then calms down.
using System;
using System.Collections.Generic;
using Axiom.AI.Guard;
using Axiom.Core.Events;
using Axiom.Player;
using Axiom.World;
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.AI.Civilian
{
    public class CivilianBrain : MonoBehaviour
    {
        private static readonly int CrouchId = Animator.StringToHash("Crouch");

        [SerializeField] private CivilianProfile profile;
        [SerializeField] private NavMeshAgent agent;
        [SerializeField] private VisionSensor vision;
        [SerializeField] private HearingSensor hearing;
        [SerializeField] private SuspicionMeter suspicion;
        [SerializeField] private AlertBroadcaster radio;
        [SerializeField] private StuckDetector stuckDetector;
        [Tooltip("Optional. Its Crouch parameter is used for cowering.")]
        [SerializeField] private Animator animator;
        [SerializeField] private StealthTarget target;
        [Tooltip("Activity points (desk, shelf, mop). Empty = the civilian stays where it was placed.")]
        [SerializeField] private PatrolRoute route;
        [SerializeField] private Transform[] safePoints = Array.Empty<Transform>();
        [Tooltip("Guards this civilian may run to (usually the guards of its zone).")]
        [SerializeField] private GuardBrain[] guards = Array.Empty<GuardBrain>();
        [Tooltip("Write every state change to the Console (handy in the demo).")]
        [SerializeField] private bool logTransitions;

        public event Action<string> StateChanged;

        public CivilianProfile Profile => profile;
        public NpcMovement Movement { get; private set; }
        public PatrolRoute Route => route;
        public IReadOnlyList<Transform> SafePoints => safePoints;
        public string CurrentStateName => current?.Name ?? "-";
        public Vector3 PostPosition { get; private set; }
        public Quaternion PostRotation { get; private set; }
        public Vector3 ThreatPoint { get; private set; }   // what scared it (AXIOM, a gunshot, a body)
        public bool ThreatIsPlayer { get; private set; }
        public bool IsScared => current != null && current != routine && current != calm;
        public bool IsCowering => current == cower;
        public float DistanceToPlayer => Vector3.Distance(transform.position, target.Position);

        private CivilianRoutineState routine;
        private CivilianNoticeState notice;
        private CivilianFleeState flee;
        private CivilianReportState report;
        private CivilianCowerState cower;
        private CivilianCalmState calm;
        private IState current;
        private bool threatNoticed;
        private float nextBodyCheck;
        private float blindUntil; // under the Mesmer order "Forget": does not notice AXIOM until then
        private readonly HashSet<GuardTakedownTarget> seenBodies = new HashSet<GuardTakedownTarget>();

        private void Awake()
        {
            PostPosition = transform.position;
            PostRotation = transform.rotation;
            Movement = new NpcMovement(agent, transform, profile.turnSpeed);
            routine = new CivilianRoutineState(this);
            notice = new CivilianNoticeState(this);
            flee = new CivilianFleeState(this);
            report = new CivilianReportState(this);
            cower = new CivilianCowerState(this);
            calm = new CivilianCalmState(this);
        }

        private void OnEnable()
        {
            hearing.NoiseHeard += OnNoiseHeard;
            stuckDetector.Stuck += Movement.Repath;
        }

        private void OnDisable()
        {
            hearing.NoiseHeard -= OnNoiseHeard;
            stuckDetector.Stuck -= Movement.Repath;
        }

        private void Start() => ChangeState(routine);

        private void Update()
        {
            Sense(Time.deltaTime);
            current.Tick(Time.deltaTime);
            IState next = ChooseNextState();
            threatNoticed = false;
            if (next != current) ChangeState(next);
        }

        // All transitions of the civilian state machine (same as the GDD table).
        private IState ChooseNextState()
        {
            if (current == routine || current == calm)
            {
                if (threatNoticed) return notice;
                if (current == calm && calm.IsDone) return routine;
            }
            else if (current == notice && notice.IsDone)
            {
                if (ThreatIsPlayer && DistanceToPlayer < profile.cowerDistance) return cower;
                return NearestGuard() != null ? report : flee;
            }
            else if (current == flee)
            {
                if (flee.IsDone) return calm;
            }
            else if (current == report)
            {
                if (report.IsDone) return calm;
                if (report.Failed) return flee;
            }
            else if (current == cower)
            {
                if (DistanceToPlayer > profile.cowerReleaseDistance) return flee;
            }
            return current;
        }

        private void ChangeState(IState next)
        {
            Log($"{CurrentStateName} -> {next.Name}");
            current?.Exit();
            current = next;
            current.Enter();
            StateChanged?.Invoke(current.Name);
        }

        private void Sense(float deltaTime)
        {
            vision.Sense();
            bool blind = Time.time < blindUntil;
            suspicion.Tick(blind ? 0f : vision.Visibility, deltaTime);
            if (!blind && vision.CanSeeTarget && (suspicion.Value >= profile.chaseThreshold || ThreatIsPlayer && current != routine))
                SetThreat(target.Position, true); // scared of AXIOM, or keeps track of him while scared
            if (Time.time >= nextBodyCheck) LookForBodies();
        }

        // A knocked-out guard is as frightening as AXIOM (a few checks per second are enough: bodies do not move).
        private void LookForBodies()
        {
            nextBodyCheck = Time.time + 0.25f;
            foreach (GuardTakedownTarget body in GuardTakedownTarget.UnreportedBodies)
            {
                Vector3 point = body.Position + Vector3.up * 0.3f;
                if (seenBodies.Contains(body) || !vision.CanSeePoint(point, LightZone.IsLit(point))) continue;
                seenBodies.Add(body);
                SetThreat(body.Position, false);
                return;
            }
        }

        private void OnNoiseHeard(NoiseEvent noise)
        {
            if (noise.Type == NoiseType.Gunshot || noise.Type == NoiseType.Takedown) SetThreat(noise.Position, false);
        }

        // The masked AXIOM walked into the room (RoomEntryAlert): no need to look twice.
        public void Notice(Vector3 point)
        {
            if (!IsScared && Time.time >= blindUntil) SetThreat(point, true);
        }

        // The Mesmer order "Forget" (CivilianCommandReceiver): back to work as if nothing had happened.
        public void Forget(float seconds)
        {
            blindUntil = Time.time + seconds;
            suspicion.Clear();
            threatNoticed = false;
            ThreatIsPlayer = false;
            ChangeState(routine);
        }

        private void SetThreat(Vector3 point, bool isPlayer)
        {
            ThreatPoint = point;
            ThreatIsPlayer = isPlayer;
            threatNoticed = true;
        }

        // ---------- Helpers used by the states ----------

        // The nearest guard worth reporting to: awake, in reach, and not already fighting AXIOM (he knows).
        public GuardBrain NearestGuard()
        {
            GuardBrain nearest = null;
            float best = profile.reportGuardRange * profile.reportGuardRange;
            foreach (GuardBrain guard in guards)
            {
                if (guard == null || guard.IsUnconscious || guard.IsStunned || guard.IsInCombat) continue;
                float distance = (guard.transform.position - transform.position).sqrMagnitude;
                if (distance > best) continue;
                best = distance;
                nearest = guard;
            }
            return nearest;
        }

        // The report: "intruder at ThreatPoint", on the radio channel, heard by the guard next to the civilian.
        public void ReportThreat() => radio.Broadcast(ThreatPoint, profile.reportRadioRadius);

        public void SetCowering(bool cowering)
        {
            if (animator != null) animator.SetBool(CrouchId, cowering);
        }

        public void Log(string message)
        {
            if (logTransitions) Debug.Log($"[AXIOM] {name}: {message}", this);
        }

#if UNITY_EDITOR
        private void OnDrawGizmos() => UnityEditor.Handles.Label(transform.position + Vector3.up * 2.2f, CurrentStateName);
#endif
    }
}
