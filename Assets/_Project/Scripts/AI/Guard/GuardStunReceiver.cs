// STUN RECEIVER — lets a Volta trap stun this guard (IStunnable). TryStun puts the brain into its Stunned state,
// drops the body (Animator "KnockedOut") and lights the electric sparks. When the brain leaves Stunned the body
// gets up again (Animator "Recover") and the sparks go out; if he was knocked out meanwhile, he stays down.
using Axiom.Core;
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class GuardStunReceiver : MonoBehaviour, IStunnable
    {
        private static readonly int KnockedOutId = Animator.StringToHash("KnockedOut");
        private static readonly int RecoverId = Animator.StringToHash("Recover");

        [SerializeField] private GuardBrain brain;
        [Tooltip("Optional. The Animator on the guard's body.")]
        [SerializeField] private Animator animator;
        [Tooltip("Optional. Flickering blue light shown while stunned.")]
        [SerializeField] private GameObject sparks;

        private void Awake()
        {
            if (sparks != null) sparks.SetActive(false);
            brain.StateChanged += OnStateChanged;
        }

        private void OnDestroy() => brain.StateChanged -= OnStateChanged;

        public bool TryStun(float seconds)
        {
            if (brain.IsUnconscious || brain.IsStunned) return false;
            brain.Stun(seconds);
            if (animator != null) animator.SetTrigger(KnockedOutId);
            if (sparks != null) sparks.SetActive(true);
            return true;
        }

        private void OnStateChanged(string state)
        {
            if (state == "Stunned" || sparks == null || !sparks.activeSelf) return;
            sparks.SetActive(false);
            if (brain.IsUnconscious || animator == null) return; // taken down while stunned: stays down
            animator.ResetTrigger(KnockedOutId);
            animator.SetTrigger(RecoverId);
        }
    }
}
