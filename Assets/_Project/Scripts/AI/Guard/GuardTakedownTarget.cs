// TAKEDOWN TARGET — lets the player knock this guard out from behind.
// The rule (GDD: "arkadan yaklaşıp takedown"): the attacker must stand behind the guard, inside a cone
// of maxAngleFromBehind degrees around its back, and the guard must not be fighting (Chase / Attack). A guard who lies on
// the floor, stunned by a Volta trap or asleep under a Mesmer order, can be reached from every side.
// Seize stops him where he stands while the player steps in; TakeDown (the punch lands) puts the brain into the permanent
// Unconscious state and lets him fall, unless he already lies there. A standing guard is pushed a step forward by the blow, so that he does not fall onto the player: the fall
// clip goes backwards. The body then waits in UnreportedBodies until another guard sees it (GuardBodyDetector).
// While he lies (knocked out, stunned or asleep) his standing collider is off, so the player can step over him: a sleeper at
// the foot of the stairs must not block them.
using System.Collections;
using System.Collections.Generic;
using Axiom.Core;
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class GuardTakedownTarget : MonoBehaviour, ITakedownable
    {
        [SerializeField] private GuardBrain brain;
        [SerializeField] private Collider bodyCollider;
        [Tooltip("Optional. The Animator on the guard's body; gets the KnockedOut trigger.")]
        [SerializeField] private Animator animator;
        [Tooltip("How far (degrees) from straight behind the guard the player may stand. 70 = a 140° cone at its back.")]
        [SerializeField, Range(10f, 90f)] private float maxAngleFromBehind = 70f;
        [Tooltip("How far (m) the blow pushes a standing guard forward while he falls.")]
        [SerializeField, Min(0f)] private float pushDistance = 0.6f;
        [SerializeField, Min(0.05f)] private float pushTime = 0.45f;

        private static readonly int KnockedOutId = Animator.StringToHash("KnockedOut");
        private static readonly List<GuardTakedownTarget> unreported = new List<GuardTakedownTarget>();
        public static IReadOnlyList<GuardTakedownTarget> UnreportedBodies => unreported;

        private Transform hips;

        public bool IsLying => brain.IsUnconscious || brain.IsStunned || brain.IsAsleep;
        public Vector3 Forward => transform.forward;

        // He falls away from the spot he stood on: a lying guard is where his hips are.
        public Vector3 Position => IsLying && hips != null
            ? new Vector3(hips.position.x, transform.position.y, hips.position.z)
            : transform.position;

        private void Awake()
        {
            if (animator != null && animator.isHuman) hips = animator.GetBoneTransform(HumanBodyBones.Hips);
        }

        private void OnEnable()
        {
            TakedownTargets.Register(this);
            brain.StateChanged += OnStateChanged;
        }

        private void OnDisable()
        {
            TakedownTargets.Unregister(this);
            brain.StateChanged -= OnStateChanged;
            unreported.Remove(this);
        }

        private void OnStateChanged(string state) => bodyCollider.enabled = !IsLying;

        // Called by the guard who found the body: it is reported once, then no one raises the alarm for it again.
        public void MarkReported() => unreported.Remove(this);

        // A lying guard reaches from his feet (about where he stood) to his head: his feet or his hips, whichever is nearer.
        public float DistanceFrom(Vector3 attackerPosition) => Mathf.Min(
            Vector3.Distance(attackerPosition, Position), Vector3.Distance(attackerPosition, transform.position));

        public bool CanBeTakenDownFrom(Vector3 attackerPosition)
        {
            if (brain.IsUnconscious || brain.IsInCombat || brain.IsSeized) return false;
            if (IsLying) return true;
            Vector3 toAttacker = attackerPosition - transform.position;
            toAttacker.y = 0f;
            if (toAttacker.sqrMagnitude < 0.0001f) return false;
            return Vector3.Angle(-transform.forward, toAttacker) <= maxAngleFromBehind;
        }

        public void Seize() => brain.Seize();

        public void TakeDown()
        {
            bool wasLying = IsLying;
            brain.KnockOut();
            unreported.Add(this);
            if (wasLying) return;
            if (animator != null) animator.SetTrigger(KnockedOutId);
            StartCoroutine(PushForward());
        }

        // Fast at first, then slower. NavMeshAgent.Move keeps him on the NavMesh, so he never ends up in a wall.
        private IEnumerator PushForward()
        {
            float done = 0f;
            for (float t = 0f; t < pushTime; t += Time.deltaTime)
            {
                float now = 1f - Mathf.Pow(1f - t / pushTime, 2f);
                brain.Agent.Move(transform.forward * (pushDistance * (now - done)));
                done = now;
                yield return null;
            }
        }
    }
}
