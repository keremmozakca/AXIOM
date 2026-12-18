// The only player script that talks to the New Input System.
// It turns the "Player" action map into simple properties (Move, Look, SprintHeld, AimHeld) and C# events
// (JumpPressed, CrouchPressed, CrouchReleased, UseGadgetPressed, InteractPerformed). Other player scripts listen
// to this class, so bindings can change in the Input Actions asset without touching gameplay code.
// Disabling this component (GameStateManager does it while paused or dead) switches the gameplay actions off.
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

        public event Action JumpPressed;
        public event Action CrouchPressed;
        public event Action CrouchReleased;
        public event Action UseGadgetPressed;
        public event Action InteractPerformed;

        public Vector2 Move => move.action.ReadValue<Vector2>();
        public Vector2 Look => look.action.ReadValue<Vector2>();
        public bool SprintHeld => sprint.action.IsPressed();
        public bool AimHeld => aim.action.IsPressed();

        // Mouse delta is already "per frame", stick values are "per second". PlayerCameraLook needs to know which.
        public bool LookIsFromPointer => look.action.activeControl?.device is Pointer;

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
        }

        private void OnJumpPerformed(InputAction.CallbackContext context) => JumpPressed?.Invoke();
        private void OnCrouchStarted(InputAction.CallbackContext context) => CrouchPressed?.Invoke();
        private void OnCrouchCanceled(InputAction.CallbackContext context) => CrouchReleased?.Invoke();
        private void OnUseGadgetPerformed(InputAction.CallbackContext context) => UseGadgetPressed?.Invoke();
        private void OnInteractPerformed(InputAction.CallbackContext context) => InteractPerformed?.Invoke();
    }
}
