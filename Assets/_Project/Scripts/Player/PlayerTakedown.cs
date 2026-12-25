// TAKEDOWN — Lucian's non-lethal knock-out from behind (GDD: hold E / Y).
// Every frame it picks the closest target within reach that allows a takedown from where the player stands
// (GuardTakedownTarget: behind the guard, or any side of one who lies on the floor) and that no wall hides. TargetChanged
// fires only when that answer flips, so the HUD prompt updates from an event.
// When the Interact hold completes (the Input System's Hold interaction) the takedown runs as one short sequence:
//   0 s         : the guard is seized (he stops), the player is rooted, the punch animation starts (Performed);
//   alignTime   : the player glides to standDistance behind him and faces his back, so that the fist meets the body;
//   hitDelay    : the fist lands: the guard falls and the small Takedown noise goes out (guards close by may hear it);
//   lockTime    : the player can walk again.
using System;
using System.Collections;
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
        [Tooltip("Walls between the two that make a takedown impossible.")]
        [SerializeField] private LayerMask blockingLayers;

        [Header("Timing (seconds from the start)")]
        [Tooltip("The player has glided into place behind the guard.")]
        [SerializeField, Min(0.01f)] private float alignTime = 0.22f;
        [Tooltip("The fist reaches the guard: he falls now. Measured on the punch clip.")]
        [SerializeField, Min(0f)] private float hitDelay = 0.34f;
        [Tooltip("The player can move again.")]
        [SerializeField, Min(0f)] private float lockTime = 1.1f;

        [Header("Distances (m)")]
        [Tooltip("From the player to a standing guard when the punch lands.")]
        [SerializeField, Min(0.3f)] private float standDistance = 1.1f;
        [Tooltip("From the player to a guard who lies on the floor.")]
        [SerializeField, Min(0.3f)] private float lyingDistance = 0.95f;
        [Tooltip("Radius of the scuffle noise that nearby guards can hear.")]
        [SerializeField, Min(0f)] private float noiseRadius = 3f;

        public event Action<bool> TargetChanged; // true = a takedown is possible right now (HUD prompt)
        public event Action Performed;           // the takedown started (animation)

        public bool HasTarget => target != null;

        private ITakedownable target;
        private bool busy;

        private void OnEnable() => input.InteractPerformed += OnInteractPerformed;

        private void OnDisable()
        {
            input.InteractPerformed -= OnInteractPerformed;
            motor.MovementLocked = false;
        }

        private void Update() => SetTarget(busy || motor.IsDragging ? null : FindTarget());

        // A short list (only the guards of this level), so checking all of them every frame is cheap.
        private ITakedownable FindTarget()
        {
            ITakedownable best = null;
            float bestDistance = reach;
            Vector3 position = transform.position;
            foreach (ITakedownable candidate in TakedownTargets.All)
            {
                float distance = candidate.DistanceFrom(position);
                if (distance > bestDistance || !candidate.CanBeTakenDownFrom(position)) continue;
                if (Physics.Linecast(position + Vector3.up, candidate.Position + Vector3.up, blockingLayers,
                        QueryTriggerInteraction.Ignore)) continue;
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
            if (target != null && !busy) StartCoroutine(Strike(target));
        }

        private IEnumerator Strike(ITakedownable victim)
        {
            busy = true;
            motor.MovementLocked = true;
            victim.Seize();
            SetTarget(null);
            Performed?.Invoke();

            // Behind a standing guard; a lying one is struck from the side the player came from.
            Vector3 start = transform.position;
            Vector3 toVictim = victim.IsLying ? victim.Position - start : victim.Forward;
            toVictim.y = 0f;
            if (toVictim.sqrMagnitude < 0.0001f) toVictim = transform.forward;
            Quaternion startFacing = transform.rotation, facing = Quaternion.LookRotation(toVictim);
            Vector3 place = victim.Position - toVictim.normalized * (victim.IsLying ? lyingDistance : standDistance);

            float time = 0f, done = 0f;
            bool hit = false;
            while (time < lockTime)
            {
                yield return null;
                time += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, time / alignTime);
                Vector3 step = (place - start) * (t - done);
                done = t;
                if (step != Vector3.zero) motor.Push(new Vector3(step.x, 0f, step.z)); // walls still stop him
                if (time < alignTime + 0.1f) transform.rotation = Quaternion.Slerp(startFacing, facing, t);
                if (hit || time < hitDelay) continue;
                hit = true;
                victim.TakeDown();
                noiseChannel.Raise(new NoiseEvent(transform.position, noiseRadius, NoiseType.Takedown, gameObject));
            }
            motor.MovementLocked = false;
            busy = false;
        }
    }
}
