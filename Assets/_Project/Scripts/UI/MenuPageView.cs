// Controls page (GDD: "the controls are taught on the blackboard in the prologue and on the Controls page of the
// pause menu"): a table of every action with its keyboard + mouse and gamepad input, and a Back button. The table
// is static text written by the builder from the Input Actions bindings. Opened from the pause menu, which
// listens to Closed to show itself again; it also closes when the game is unpaused (Esc).
using System;
using Axiom.Core;
using UnityEngine;

namespace Axiom.UI
{
    public class ControlsMenuView : MenuPanel
    {
        [SerializeField] private UnityEngine.UI.Button backButton;
        [Tooltip("Optional (Academy only): closes the page when the game stops being paused.")]
        [SerializeField] private GameStateManager gameState;

        public event Action Closed;

        private bool isOpen;

        private void Awake()
        {
            backButton.onClick.AddListener(Close);
            Show(false);
        }

        private void OnEnable()
        {
            if (gameState != null) gameState.StateChanged += OnStateChanged;
        }

        private void OnDisable()
        {
            if (gameState != null) gameState.StateChanged -= OnStateChanged;
        }

        public void Open()
        {
            isOpen = true;
            Show(true);
        }

        private void Close()
        {
            isOpen = false;
            Show(false);
            Closed?.Invoke();
        }

        private void OnStateChanged(GameState state)
        {
            if (!isOpen || state == GameState.Paused) return;
            isOpen = false;
            Show(false);
        }
    }
}
