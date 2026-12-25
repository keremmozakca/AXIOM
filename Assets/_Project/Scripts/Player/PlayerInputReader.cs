// The only player script that talks to the New Input System.
// It turns the "Player" action map into simple properties (Move, Look, SprintHeld, AimHeld) and C# events
// (JumpPressed, CrouchPressed, CrouchReleased, UseGadgetPressed, InteractPerformed, GadgetSlotPressed,
// NextGadgetPressed, PreviousGadgetPressed, MesmerPressed). Other player scripts listen
// to this class, so bindings can change in the Input Actions asset without touching gameplay code.
// HandsFull (he drags a body) keeps the gadgets quiet: no aiming, throwing, placing or Mesmer Lens.
// Disabling this component switches the gameplay actions off. Two owners decide about that, so neither can undo the other:
//   SetGameplayAllowed : GameStateManager (false while paused, dead or after the victory);
//   SetCutscene        : the prologue and the mask moment (true while the scene plays, also after a pause in it).
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Axiom.Player
{
    public class PlayerInputReader : MonoBehaviour
    {
        [Header("Actions from InputSystem_Actions (Player map)")]
        [SerializeField] private InputActionReference move;
        [SerializeField] private InputActionReference look;
        [SerializeField] private InputActionReference sprint;
        [SerializeField] private InputActionReference jump;
        [SerializeField] private InputActionReference crouch;
        [SerializeField] private InputActionReference aim;
        [SerializeField] private InputActionReference useGadget;
        [Tooltip("Has a Hold interaction in the asset: 'performed' fires only after the key is held (default 0.4 s).")]
        [SerializeField] private InputActionReference interact;
        [Header("Gadget choice")]
        [Tooltip("Keys 1, 2, 3: one gadget slot each.")]
        [SerializeField] private InputActionReference[] gadgetSlots = Array.Empty<InputActionReference>();
        [Tooltip("Mouse wheel up / D-pad right.")]
        [SerializeField] private InputActionReference nextGadget;
        [Tooltip("Mouse wheel down / D-pad left.")]
        [SerializeField] private InputActionReference previousGadget;
        [Tooltip("Q / RB: the Mesmer Lens.")]
        [SerializeField] private InputActionReference mesmer;

        public event Action JumpPressed;
        public event Action CrouchPressed;
        public event Action CrouchReleased;
        public event Action UseGadgetPressed;
        public event Action InteractPerformed;
        public event Action<int> GadgetSlotPressed; // 0-based slot
        public event Action NextGadgetPressed;
        public event Action PreviousGadgetPressed;
        public event Action MesmerPressed;

        public Vector2 Move => move.action.ReadValue<Vector2>();
        public Vector2 Look => look.action.ReadValue<Vector2>();
        public bool SprintHeld => sprint.action.IsPressed();
        public bool AimHeld => !HandsFull && aim.action.IsPressed();
        public bool HandsFull { get; set; }

        // Mouse delta is already "per frame", stick values are "per second". PlayerCameraLook needs to know which.
        public bool LookIsFromPointer => look.action.activeControl?.device is Pointer;

        private bool gameplayAllowed = true;
        private bool cutscene;

        public void SetGameplayAllowed(bool allowed)
        {
            gameplayAllowed = allowed;
            enabled = gameplayAllowed && !cutscene;
        }

        public void SetCutscene(bool playing)
        {
            cutscene = playing;
            enabled = gameplayAllowed && !cutscene;
        }

        private void OnEnable()
        {
            jump.action.performed += OnJumpPerformed;
            crouch.action.started += OnCrouchStarted;
            crouch.action.canceled += OnCrouchCanceled;
            useGadget.action.performed += OnUseGadgetPerformed;
            interact.action.performed += OnInteractPerformed;

            move.action.Enable();
            look.action.Enable();
            sprint.action.Enable();
            jump.action.Enable();
            crouch.action.Enable();
            aim.action.Enable();
            useGadget.action.Enable();
            interact.action.Enable();

            if (nextGadget != null) Hook(nextGadget, OnNextGadget, true);
            if (previousGadget != null) Hook(previousGadget, OnPreviousGadget, true);
            if (mesmer != null) Hook(mesmer, OnMesmer, true);
            foreach (InputActionReference slot in gadgetSlots) Hook(slot, OnGadgetSlot, true);
        }

        private void OnDisable()
        {
            jump.action.performed -= OnJumpPerformed;
            crouch.action.started -= OnCrouchStarted;
            crouch.action.canceled -= OnCrouchCanceled;
            useGadget.action.performed -= OnUseGadgetPerformed;
            interact.action.performed -= OnInteractPerformed;

            move.action.Disable();
            look.action.Disable();
            sprint.action.Disable();
            jump.action.Disable();
            crouch.action.Disable();
            aim.action.Disable();
            useGadget.action.Disable();
            interact.action.Disable();

            if (nextGadget != null) Hook(nextGadget, OnNextGadget, false);
            if (previousGadget != null) Hook(previousGadget, OnPreviousGadget, false);
            if (mesmer != null) Hook(mesmer, OnMesmer, false);
            foreach (InputActionReference slot in gadgetSlots) Hook(slot, OnGadgetSlot, false);
        }

        private static void Hook(InputActionReference reference, Action<InputAction.CallbackContext> handler, bool on)
        {
            if (on)
            {
                reference.action.performed += handler;
                reference.action.Enable();
            }
            else
            {
                reference.action.performed -= handler;
                reference.action.Disable();
            }
        }

        // Which slot key was pressed: its position in the gadgetSlots array.
        private void OnGadgetSlot(InputAction.CallbackContext context)
        {
            for (int i = 0; i < gadgetSlots.Length; i++)
                if (gadgetSlots[i].action == context.action) GadgetSlotPressed?.Invoke(i);
        }

        private void OnNextGadget(InputAction.CallbackContext context) => NextGadgetPressed?.Invoke();
        private void OnPreviousGadget(InputAction.CallbackContext context) => PreviousGadgetPressed?.Invoke();
        private void OnMesmer(InputAction.CallbackContext context)
        {
            if (!HandsFull) MesmerPressed?.Invoke();
        }


        private void OnJumpPerformed(InputAction.CallbackContext context) => JumpPressed?.Invoke();
        private void OnCrouchStarted(InputAction.CallbackContext context) => CrouchPressed?.Invoke();
        private void OnCrouchCanceled(InputAction.CallbackContext context) => CrouchReleased?.Invoke();
        private void OnUseGadgetPerformed(InputAction.CallbackContext context)
        {
            if (!HandsFull) UseGadgetPressed?.Invoke();
        }

        private void OnInteractPerformed(InputAction.CallbackContext context) => InteractPerformed?.Invoke();
    }
}
