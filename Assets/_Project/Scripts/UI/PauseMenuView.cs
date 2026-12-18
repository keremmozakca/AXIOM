// Pause menu: visible only while the game state is Paused. Its buttons call GameStateManager methods;
// the listeners are added in code here, so every button's job can be read in one place.
using Axiom.Core;
using UnityEngine;

namespace Axiom.UI
{
    public class PauseMenuView : MenuPanel
    {
        [SerializeField] private GameStateManager gameState;
        [SerializeField] private UnityEngine.UI.Button resumeButton;
        [SerializeField] private UnityEngine.UI.Button checkpointButton;
        [SerializeField] private UnityEngine.UI.Button mainMenuButton;

        private void Awake()
        {
            resumeButton.onClick.AddListener(gameState.Resume);
            checkpointButton.onClick.AddListener(gameState.RestartFromCheckpoint);
            mainMenuButton.onClick.AddListener(gameState.QuitToMainMenu);
            Show(false);
        }

        private void OnEnable() => gameState.StateChanged += OnStateChanged;

        private void OnDisable() => gameState.StateChanged -= OnStateChanged;

        private void OnStateChanged(GameState state) => Show(state == GameState.Paused);
    }
}
