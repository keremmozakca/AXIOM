// INTERACTOR — lets the player use levers, doors and objective items with the Interact input (hold E / Y).
// Every frame it picks the closest usable interactable that is
//   - within reach (feet to the object's point),
//   - roughly in front of the player (so you use what you face, not what is behind you), and
//   - in clear view: a Linecast from the player's chest to the object must not hit a wall.
// An object that gives way (a body on the floor) is only picked when nothing else can be used here.
// A takedown always wins: while PlayerTakedown has a target, nothing is focused, so the two HUD prompts never
// overlap and one press never does both. The same while he drags a body: his hands are full.
// FocusChanged fires only when the focused object changes (HUD prompt).
using System;
using Axiom.Core;
using UnityEngine;

namespace Axiom.Player
{
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private PlayerTakedown takedown;
        [SerializeField] private PlayerMotor motor;
        [Tooltip("Furthest distance (m) from the player's feet to an interactable's point.")]
        [SerializeField, Min(0.5f)] private float reach = 2f;
        [Tooltip("How far (degrees) to either side of the player's facing an interactable may be.")]
        [SerializeField, Range(10f, 180f)] private float maxAngle = 75f;
        [Tooltip("Height of the line-of-sight check above the player's feet.")]
        [SerializeField] private float eyeHeight = 1.2f;
        [Tooltip("Layers that block the line of sight to an interactable (walls, doors).")]
        [SerializeField] private LayerMask blockingLayers;

        public event Action<IInteractable> FocusChanged; // null = nothing to use (hide the prompt)

        public IInteractable Focused { get; private set; }

        private void OnEnable() => input.InteractPerformed += OnInteractPerformed;

        private void OnDisable() => input.InteractPerformed -= OnInteractPerformed;

        private void Update() => SetFocus(takedown.HasTarget || motor.IsDragging ? null : FindBest());

        private IInteractable FindBest()
        {
            IInteractable best = null;
            float bestDistance = reach;
            Vector3 feet = transform.position;
            Vector3 eye = feet + Vector3.up * eyeHeight;
            foreach (IInteractable candidate in Interactables.All)
            {
                if (!candidate.CanInteract) continue;
                Vector3 toTarget = candidate.Position - feet;
                Vector3 flat = new Vector3(toTarget.x, 0f, toTarget.z);
                float distance = flat.magnitude;
                if (distance > reach) continue;
                if (best != null && (best.GivesWay == candidate.GivesWay ? distance > bestDistance : candidate.GivesWay)) continue;
                if (distance > 0.3f && Vector3.Angle(transform.forward, flat) > maxAngle) continue;
                if (Physics.Linecast(eye, candidate.Position, blockingLayers, QueryTriggerInteraction.Ignore)) continue;
                best = candidate;
                bestDistance = distance;
            }
            return best;
        }

        private void SetFocus(IInteractable next)
        {
            if (next == Focused) return;
            Focused = next;
            FocusChanged?.Invoke(Focused);
        }

        private void OnInteractPerformed()
        {
            if (Focused == null || !Focused.CanInteract) return;
            Focused.Interact(gameObject);
            SetFocus(null);
        }
    }
}
