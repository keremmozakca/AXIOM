// A page that is only read, with a Back button: Controls (GDD: "the controls are taught on the blackboard and on the Controls page")
// and Credits. Its texts are put there by the builder (ControlsMenuBuilder, CreditsMenuBuilder). The menu that opened it listens to
// Closed to show itself again; in the Academy it also closes when the game is unpaused (Esc).
using System;
using Axiom.Core;
using UnityEngine;

namespace Axiom.UI
{
    public class MenuPageView : MenuPanel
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
