// Game Over screen ("AXIOM HAS FALLEN"): visible only in the GameOver state.
// Last checkpoint, restart from the beginning, or back to the main menu.
using Axiom.Core;
using UnityEngine;

namespace Axiom.UI
{
    public class GameOverView : MenuPanel
    {
        [SerializeField] private GameStateManager gameState;
        [SerializeField] private UnityEngine.UI.Button checkpointButton;
        [SerializeField] private UnityEngine.UI.Button restartButton;
        [SerializeField] private UnityEngine.UI.Button mainMenuButton;

        private void Awake()
        {
            checkpointButton.onClick.AddListener(gameState.RestartFromCheckpoint);
            restartButton.onClick.AddListener(gameState.RestartLevel);
            mainMenuButton.onClick.AddListener(gameState.QuitToMainMenu);
            Show(false);
        }

        private void OnEnable() => gameState.StateChanged += OnStateChanged;

        private void OnDisable() => gameState.StateChanged -= OnStateChanged;

        private void OnStateChanged(GameState state) => Show(state == GameState.GameOver);
    }
}
