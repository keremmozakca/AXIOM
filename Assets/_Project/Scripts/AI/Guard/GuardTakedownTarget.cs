// TAKEDOWN TARGET — lets the player knock this guard out from behind.
// The rule (GDD: "arkadan yaklaşıp takedown"): the attacker must stand behind the guard, inside a cone
// of maxAngleFromBehind degrees around its back, and the guard must not be fighting (Chase / Attack).
// TakeDown puts the brain into the permanent Unconscious state, switches the body collider off (so the
// player can step over the body) and plays the knock-out animation. The body then waits in UnreportedBodies
// until another guard sees it (GuardBodyDetector).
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

        private static readonly int KnockedOutId = Animator.StringToHash("KnockedOut");
        private static readonly List<GuardTakedownTarget> unreported = new List<GuardTakedownTarget>();
        public static IReadOnlyList<GuardTakedownTarget> UnreportedBodies => unreported;

        public Vector3 Position => transform.position;

        private void OnEnable() => TakedownTargets.Register(this);

        private void OnDisable()
        {
            TakedownTargets.Unregister(this);
            unreported.Remove(this);
        }

        // Called by the guard who found the body: it is reported once, then no one raises the alarm for it again.
        public void MarkReported() => unreported.Remove(this);

        public bool CanBeTakenDownFrom(Vector3 attackerPosition)
        {
            if (brain.IsUnconscious || brain.IsInCombat) return false;
            Vector3 toAttacker = attackerPosition - transform.position;
            toAttacker.y = 0f;
            if (toAttacker.sqrMagnitude < 0.0001f) return false;
            return Vector3.Angle(-transform.forward, toAttacker) <= maxAngleFromBehind;
        }

        public void TakeDown(Vector3 attackerPosition)
        {
            brain.KnockOut();
            bodyCollider.enabled = false;
            if (animator != null) animator.SetTrigger(KnockedOutId);
            unreported.Add(this);
        }
    }
}
