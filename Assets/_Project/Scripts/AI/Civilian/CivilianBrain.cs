// CIVILIAN BRAIN — runs the state machine of a student, a professor or a janitor (GDD NPC type B, 8 states). Every frame:
//   1. Sense:  CivilianPerception (vision + suspicion like a guard's, bodies, fights, other people's panic).
//   2. Act:    the current state's Tick (walking and turning through NpcMovement).
//   3. Decide: ChooseNextState() — every transition in one place (the GDD's civilian table).
// A civilian never fights. He freezes (Notice) and then reacts by his role (ChooseReaction): a student runs away and hides
// (Flee), a professor takes shelter behind a guard (Shelter) or cowers (Cower), a janitor reports to the nearest guard
// (Report). Everybody calms down later (Calm) and goes back to his place (Routine).
// The general alarm (Withdraw) sends everybody to a safe place until it is over (Retreat).
using System;
using System.Collections.Generic;
using Axiom.AI.Guard;
using Axiom.Core.Events;
using Axiom.Player;
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.AI.Civilian
{
    public class CivilianBrain : MonoBehaviour
    {
        private static readonly int CrouchId = Animator.StringToHash("Crouch"), PointId = Animator.StringToHash("Point");

        [SerializeField] private CivilianProfile profile;
        [SerializeField] private NavMeshAgent agent;
        [SerializeField] private VisionSensor vision;
        [SerializeField] private HearingSensor hearing;
        [SerializeField] private SuspicionMeter suspicion;
        [SerializeField] private AlertBroadcaster radio;
        [SerializeField] private StuckDetector stuckDetector;
        [Tooltip("Optional. Crouch = cowering and hiding, Point = showing a guard where the danger is.")]
        [SerializeField] private Animator animator;
        [Tooltip("Optional. How he stands or sits at his place.")]
        [SerializeField] private NpcPose pose;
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
        public Vector3 ThreatPoint => perception.ThreatPoint;
        public Vector3? HidingPlace { get; set; } // the safe place he runs to or hides at, so that others choose another one
        public bool IsRelaxed => current == null || current == routine || current == retreat;
        public bool IsScared => !IsRelaxed && current != calm;
        public bool IsPanicking => (current == notice || current == flee || current == report) && !perception.IsSecondHand;
        public bool IsCowering => current == cower;
        public Vector3 TargetPosition => target.Position;
        public float DistanceToPlayer => Vector3.Distance(transform.position, target.Position);

        private CivilianPerception perception;
        private CivilianRoutineState routine;
        private CivilianNoticeState notice;
        private CivilianFleeState flee;
        private CivilianReportState report;
        private CivilianShelterState shelter;
        private CivilianCowerState cower;
        private CivilianCalmState calm;
        private CivilianRetreatState retreat;
        private IState current;
        private float alarmUntil = float.NegativeInfinity;

        private void Awake()
        {
            PostPosition = transform.position;
            PostRotation = transform.rotation;
            Movement = new NpcMovement(agent, transform, profile.turnSpeed);
            perception = new CivilianPerception(this, vision, suspicion, target);
            routine = new CivilianRoutineState(this);
            notice = new CivilianNoticeState(this);
            flee = new CivilianFleeState(this);
            report = new CivilianReportState(this);
            shelter = new CivilianShelterState(this);
            cower = new CivilianCowerState(this);
            calm = new CivilianCalmState(this);
            retreat = new CivilianRetreatState(this);
        }

        private void OnEnable()
        {
            hearing.NoiseHeard += OnNoiseHeard;
            stuckDetector.Stuck += Movement.Repath;
            CivilianCrowd.Join(this);
        }

        private void OnDisable()
        {
            hearing.NoiseHeard -= OnNoiseHeard;
            stuckDetector.Stuck -= Movement.Repath;
            CivilianCrowd.Leave(this);
        }

        private void Start() => ChangeState(routine);

        private void Update()
        {
            perception.Sense(IsRelaxed ? CivilianPerception.Attention.Relaxed
                : current == calm ? CivilianPerception.Attention.Hiding : CivilianPerception.Attention.Scared, Time.deltaTime);
            current.Tick(Time.deltaTime);
            IState next = ChooseNextState();
            perception.ClearNewThreat();
            if (next != current) ChangeState(next);
        }

        // All transitions of the civilian state machine (same as the GDD table).
        private IState ChooseNextState()
        {
            if (current == routine || current == retreat || current == calm)
            {
                if (perception.HasNewThreat) return notice;
                bool alarm = Time.time < alarmUntil;
                if (current == routine && alarm) return retreat;
                if (current == retreat && !alarm) return routine;
                if (current == calm && calm.IsDone) return routine;
            }
            else if (current == notice)
            {
                if (notice.IsDone) return ChooseReaction();
            }
            else if (current == flee)
            {
                if (flee.IsCornered) return DistanceToPlayer < profile.cowerReleaseDistance ? cower : CalmFor(profile.hideTime);
                if (flee.IsDone) return CalmFor(profile.hideTime);
            }
            else if (current == report)
            {
                if (report.IsDone) return CalmFor(profile.calmTime);
                if (report.Failed) return flee;
            }
            else if (current == shelter)
            {
                if (shelter.IsDone) return cower;
            }
            else if (current == cower)
            {
                if (DistanceToPlayer > profile.cowerReleaseDistance) return flee;
                if (cower.IsOver(perception.TimeSinceSeen)) return CalmFor(profile.calmTime);
            }
            return current;
        }

        // The freeze is over. AXIOM within reach: no use running. Otherwise it depends on the role.
        private IState ChooseReaction()
        {
            if (profile.role == CivilianRole.Professor && shelter.TryFindSpot()) return shelter;
            if (perception.ThreatIsPlayer && DistanceToPlayer < profile.cowerDistance) return cower;
            if (profile.role == CivilianRole.Janitor && NearestGuard(profile.reportGuardRange, false) != null) return report;
            return flee;
        }

        private CivilianCalmState CalmFor(float seconds)
        {
            calm.Seconds = seconds;
            return calm;
        }

        private void ChangeState(IState next)
        {
            Log($"{CurrentStateName} -> {next.Name}");
            current?.Exit();
            current = next;
            current.Enter();
            StateChanged?.Invoke(current.Name);
        }

        private void OnNoiseHeard(NoiseEvent noise)
        {
            if (IsRelaxed) perception.Hear(noise);
            else if (current == calm && noise.Type == NoiseType.Gunshot) calm.StartAgain(); // still not safe: he stays hidden
        }

        // The masked AXIOM walked into the room (RoomEntryAlert): no need to look twice.
        public void Notice(Vector3 point)
        {
            if (IsRelaxed) perception.Frighten(point, true);
        }

        // The Mesmer order "Forget" (CivilianCommandReceiver): back to work as if nothing had happened.
        public void Forget(float seconds)
        {
            perception.Forget(seconds);
            ChangeState(routine);
        }

        // The general alarm (GeneralAlarm): off the corridors and away from the windows until it is over.
        public void Withdraw(float seconds) => alarmUntil = Time.time + seconds;

        // ---------- Helpers used by the states ----------

        // The nearest guard who is awake. One who fights AXIOM knows already (no report), but he is good shelter.
        public GuardBrain NearestGuard(float range, bool includeFighting)
        {
            GuardBrain nearest = null;
            float best = range * range;
            foreach (GuardBrain guard in guards)
            {
                if (guard == null || guard.IsUnconscious || guard.IsStunned || guard.IsAsleep) continue;
                if (guard.IsInCombat && !includeFighting) continue;
                float distance = (guard.transform.position - transform.position).sqrMagnitude;
                if (distance > best) continue;
                best = distance;
                nearest = guard;
            }
            return nearest;
        }

        // Could AXIOM see somebody who crouches at this place, from where he stands now?
        public bool PlayerCouldSee(Vector3 place) => !vision.IsBlocked(target.Position + Vector3.up * 1.6f, place + Vector3.up * 0.9f);

        // The report: "intruder at ThreatPoint", on the radio channel, heard by the guard next to the civilian.
        public void ReportThreat() => radio.Broadcast(ThreatPoint, profile.reportRadioRadius);

        public bool IsUp => pose == null || pose.IsUp; // on his feet, ready to walk
        public bool Sits => pose != null && pose.Sits;

        public void TakePose()
        {
            if (pose != null) pose.Take();
        }

        public void ReleasePose()
        {
            if (pose != null) pose.Release();
        }

        public void SetCrouching(bool crouching) => SetAnimator(CrouchId, crouching);

        public void SetPointing(bool pointing) => SetAnimator(PointId, pointing);

        private void SetAnimator(int parameter, bool value)
        {
            if (animator != null) animator.SetBool(parameter, value);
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
