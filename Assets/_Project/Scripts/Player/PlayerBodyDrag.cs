// BODY DRAG — the player pulls a knocked-out guard out of sight. A new way of moving, with a price:
// he goes backwards, crouched and slowly (PlayerMotor.IsDragging), makes a scraping noise (PlayerNoiseEmitter) and has both hands
// full: no gadget, no takedown, no lever.
//   Take : he steps to the shoulders and bends down (grabTime), then the body follows his hands every frame.
//   End  : hold Interact again = lay him down; beside a free canvas sheet the same key hides him for good (HidingPlace).
//          Run = let go at once. He also drops the body when he is hit, when he falls off something, or when its legs catch.
// PromptChanged carries the text key for the HUD ("prompt.drop_body" / "prompt.hide_body", null = nothing to show).
using System;
using System.Collections;
using Axiom.Core;
using Axiom.World;
using UnityEngine;

namespace Axiom.Player
{
    public class PlayerBodyDrag : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private PlayerStance stance;
        [SerializeField] private PlayerHealth health;

        [Header("Grip")]
        [Tooltip("The body's shoulders are this far (m) in front of the player's feet.")]
        [SerializeField, Min(0.2f)] private float gripDistance = 0.5f;
        [Tooltip("How high (m) he holds the shoulders off the floor.")]
        [SerializeField, Min(0f)] private float gripHeight = 0.42f;
        [Tooltip("Seconds to step to the shoulders and take hold.")]
        [SerializeField, Min(0.1f)] private float grabTime = 0.55f;
        [Tooltip("The body slips out of his hands when its shoulders are further away (m) than this: the legs are caught.")]
        [SerializeField, Min(0.1f)] private float slipDistance = 0.7f;

        [Header("Hiding")]
        [Tooltip("How close (m) the player must be to the middle of a canvas sheet.")]
        [SerializeField, Min(0.5f)] private float hideReach = 1.9f;
        [Tooltip("Seconds in the air after which he lets go.")]
        [SerializeField, Min(0.05f)] private float airTime = 0.35f;

        public event Action<string> PromptChanged;
        public event Action Started;

        public bool IsDragging => body != null;
        public IDraggable Body => body;
        public string Prompt { get; private set; }
        public string LetGoBecause { get; private set; } // why he let go last time (debugging, the demo)
        public float Hold { get; private set; } // 0..1, how firmly he has hold of the body (PlayerDragPose)

        private IDraggable body;
        private HidingPlace place;
        private bool taking;
        private float lastHealth;
        private float inAir;

        private void OnEnable()
        {
            input.InteractPerformed += OnInteract;
            health.HealthChanged += OnHealthChanged;
        }

        private void OnDisable()
        {
            input.InteractPerformed -= OnInteract;
            health.HealthChanged -= OnHealthChanged;
            if (IsDragging) Release();
        }

        // Called by GuardBody when the player uses it.
        public void Take(IDraggable draggable)
        {
            if (IsDragging) return;
            body = draggable;
            lastHealth = health.Current;
            StartCoroutine(StepToShoulders());
        }

        // To the head end, looking down at him. Then the hands take the weight over a moment, so that nothing jumps.
        private IEnumerator StepToShoulders()
        {
            taking = true;
            motor.MovementLocked = true;
            motor.IsDragging = true;
            stance.ForceCrouch = true;
            input.HandsFull = true;
            body.Grab();
            Started?.Invoke();

            Vector3 along = Flat(body.FeetPoint - body.GripPoint).normalized;
            Vector3 start = transform.position, headEnd = body.GripPoint - along * gripDistance;
            Quaternion startFacing = transform.rotation, facing = Quaternion.LookRotation(along);
            float done = 0f;
            for (float t = 0f; done < 1f;)
            {
                yield return null;
                t += Time.deltaTime;
                float now = Mathf.SmoothStep(0f, 1f, t / grabTime);
                motor.Push(Flat(headEnd - start) * (now - done)); // walls still stop him
                transform.rotation = Quaternion.Slerp(startFacing, facing, now);
                done = now;
            }
            Hold = 0f;
            taking = false;
            motor.MovementLocked = false;
            SetPrompt("prompt.drop_body");
        }

        // After PlayerMotor has moved the player and the Animators have posed both.
        private void LateUpdate()
        {
            if (!IsDragging || taking) return;
            Hold = Mathf.MoveTowards(Hold, 1f, Time.deltaTime / 0.3f);
            Vector3 hands = transform.position + transform.forward * gripDistance;
            float slack = body.Follow(Vector3.Lerp(body.GripPoint, hands, Hold), gripHeight * Hold);

            inAir = motor.IsGrounded ? 0f : inAir + Time.deltaTime;
            bool runs = input.SprintHeld && input.Move.sqrMagnitude > 0.01f;
            string reason = runs ? "he runs" : inAir > airTime ? "he falls" : Hold >= 1f && slack > slipDistance ? $"the legs are caught ({slack:0.0} m)" : null;
            if (reason != null)
            {
                LayDown(reason);
                return;
            }
            place = HidingPlace.Nearest(transform.position, hideReach);
            SetPrompt(place != null ? "prompt.hide_body" : "prompt.drop_body");
        }

        private void OnInteract()
        {
            if (!IsDragging || taking || Hold < 1f) return; // Hold: the press that grabbed him does not drop him again
            if (place == null)
            {
                LayDown("the key");
                return;
            }
            IDraggable hidden = body;
            HidingPlace sheet = place;
            Release();
            hidden.HideIn(sheet);
        }

        private void OnHealthChanged(float current, float max)
        {
            if (IsDragging && current < lastHealth) LayDown("he is hit");
            lastHealth = current;
        }

        private void LayDown(string reason)
        {
            LetGoBecause = reason;
            IDraggable dropped = body;
            Release();
            dropped.Drop();
        }

        private void Release()
        {
            StopAllCoroutines();
            body = null;
            place = null;
            taking = false;
            Hold = 0f;
            inAir = 0f;
            motor.MovementLocked = false;
            motor.IsDragging = false;
            stance.ForceCrouch = false;
            input.HandsFull = false;
            SetPrompt(null);
        }

        private void SetPrompt(string key)
        {
            if (key == Prompt) return;
            Prompt = key;
            PromptChanged?.Invoke(key);
        }

        private static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
