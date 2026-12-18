// TAKEDOWN — Lucian's non-lethal knock-out from behind (GDD: hold E / X).
// Every frame it picks the closest target within reach that allows a takedown from where the player stands
// (GuardTakedownTarget: behind the guard, guard not fighting). TargetChanged fires only when that answer
// flips, so the HUD prompt updates from an event. When the Interact hold completes (the Input System's
// Hold interaction), the player turns to the guard and is rooted for lockTime seconds, the guard is
// knocked out, and a small Takedown noise goes out: a guard standing close by may hear the scuffle.
using System;
using Axiom.Core;
using Axiom.Core.Events;
using UnityEngine;

namespace Axiom.Player
{
    public class PlayerTakedown : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private NoiseEventChannel noiseChannel;
        [Tooltip("Furthest distance (m, feet to feet) at which a takedown can start.")]
        [SerializeField, Min(0.5f)] private float reach = 1.6f;
        [Tooltip("Seconds the player cannot move while the takedown plays.")]
        [SerializeField, Min(0f)] private float lockTime = 1.1f;
        [Tooltip("Radius (m) of the scuffle noise that nearby guards can hear.")]
        [SerializeField, Min(0f)] private float noiseRadius = 3f;

        public event Action<bool> TargetChanged; // true = a takedown is possible right now (HUD prompt)
        public event Action Performed;           // the takedown started (animation, sound)

        public bool HasTarget => target != null;

        private ITakedownable target;
        private float lockedUntil;

        private void OnEnable() => input.InteractPerformed += OnInteractPerformed;

        private void OnDisable()
        {
            input.InteractPerformed -= OnInteractPerformed;
            motor.MovementLocked = false;
        }

        private void Update()
        {
            bool busy = Time.time < lockedUntil;
            motor.MovementLocked = busy;
            SetTarget(busy ? null : FindTarget());
        }

        // A short list (only the guards of this level), so checking all of them every frame is cheap.
        private ITakedownable FindTarget()
        {
            ITakedownable best = null;
            float bestDistance = reach;
            Vector3 position = transform.position;
            foreach (ITakedownable candidate in TakedownTargets.All)
            {
                float distance = Vector3.Distance(position, candidate.Position);
                if (distance > bestDistance || !candidate.CanBeTakenDownFrom(position)) continue;
                best = candidate;
                bestDistance = distance;
            }
            return best;
        }

        private void SetTarget(ITakedownable next)
        {
            bool hadTarget = target != null;
            target = next;
            if (hadTarget != (target != null)) TargetChanged?.Invoke(target != null);
        }

        private void OnInteractPerformed()
        {
            if (target == null || Time.time < lockedUntil) return;

            Vector3 toTarget = target.Position - transform.position;
            toTarget.y = 0f;
            if (toTarget.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(toTarget);

            lockedUntil = Time.time + lockTime;
            target.TakeDown(transform.position);
            noiseChannel.Raise(new NoiseEvent(transform.position, noiseRadius, NoiseType.Takedown, gameObject));
            Performed?.Invoke();
            SetTarget(null);
        }
    }
}
