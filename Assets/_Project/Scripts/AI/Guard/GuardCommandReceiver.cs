// COMMAND RECEIVER — lets the Mesmer Lens give this guard one order (ICommandable, GDD "Emir altında").
// Eligible only with eye contact before the alarm: he is awake, sees the player right now, is not chasing or
// shooting, his suspicion is below the chase threshold, and he was never commanded before (once per NPC).
// The preferred order is OpenDoor when a GuardDoorOrder on him can be used now (the archivist with the key),
// otherwise ForgetAndSleep. Sleeping drops the body (Animator "KnockedOut") and wakes it with "Recover".
using Axiom.Core;
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class GuardCommandReceiver : MonoBehaviour, ICommandable
    {
        private static readonly int KnockedOutId = Animator.StringToHash("KnockedOut");
        private static readonly int RecoverId = Animator.StringToHash("Recover");

        [SerializeField] private GuardBrain brain;
        [SerializeField] private VisionSensor vision;
        [Tooltip("Optional. The Animator on the guard's body (sleep and wake up).")]
        [SerializeField] private Animator animator;
        [Tooltip("Optional. A door this guard can be ordered to open (the archivist's archive door).")]
        [SerializeField] private GuardDoorOrder doorOrder;
        [Tooltip("Height of the eyes above the guard's root, for the lens's line of sight.")]
        [SerializeField] private float eyeHeight = 1.6f;

        public Transform Body => transform;
        public Vector3 EyePosition => transform.position + Vector3.up * eyeHeight;
        public MesmerOrder PreferredOrder => doorOrder != null && doorOrder.IsAvailable ? MesmerOrder.OpenDoor : MesmerOrder.ForgetAndSleep;

        public MesmerBlock Block
        {
            get
            {
                if (brain.IsUnconscious || brain.IsStunned || brain.IsSeized || brain.IsAsleep) return MesmerBlock.Unavailable;
                if (wasCommanded) return MesmerBlock.AlreadyCommanded;
                if (brain.IsInCombat || brain.Suspicion.Value >= brain.Profile.chaseThreshold) return MesmerBlock.Alarmed;
                return vision.CanSeeTarget ? MesmerBlock.None : MesmerBlock.NoEyeContact;
            }
        }

        private bool wasCommanded, sleeping;

        private void OnEnable()
        {
            Commandables.Register(this);
            brain.StateChanged += OnStateChanged;
        }

        private void OnDisable()
        {
            Commandables.Unregister(this);
            brain.StateChanged -= OnStateChanged;
        }

        public bool TryCommand(MesmerOrder order, Vector3 point, float seconds)
        {
            if (Block != MesmerBlock.None || order == MesmerOrder.Forget) return false; // Forget is for civilians
            if (order == MesmerOrder.OpenDoor && (doorOrder == null || !doorOrder.IsAvailable)) return false;
            wasCommanded = true;
            sleeping = order == MesmerOrder.ForgetAndSleep;
            if (order == MesmerOrder.OpenDoor) point = doorOrder.StandPoint;
            brain.Command(order, point, seconds, order == MesmerOrder.OpenDoor ? doorOrder.Execute : null);
            if (sleeping && animator != null) animator.SetTrigger(KnockedOutId);
            return true;
        }

        // Wakes the body when the brain leaves Commanded (unless he was knocked out while asleep).
        private void OnStateChanged(string state)
        {
            if (state == "Commanded" || !sleeping) return;
            sleeping = false;
            if (brain.IsUnconscious || animator == null) return;
            animator.ResetTrigger(KnockedOutId);
            animator.SetTrigger(RecoverId);
        }
    }
}
