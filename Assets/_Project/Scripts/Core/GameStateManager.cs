// GAME STATE MANAGER — the one place that decides whether the game is Playing, Paused or Game Over.
//   Esc / Start (Pause action) → toggles Playing ⇄ Paused.
//   Player health reaches 0     → after a short delay, Game Over.
//   Last objective done (escape) → Victory.
// Every change goes through SetState, which applies the rules of that state in one place:
// time scale (0 = frozen world), player input on/off, cursor locked/free. Then StateChanged fires,
// and the menus show or hide themselves. Nothing polls the state every frame.
using System;
using System.Collections;
using Axiom.Core.Objectives;
using Axiom.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Axiom.Core
{
    public class GameStateManager : MonoBehaviour
    {
        [SerializeField] private InputActionReference pauseAction;
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private PlayerInputReader playerInput;
        [SerializeField] private CursorLockController cursorLock;
        [SerializeField] private CheckpointManager checkpoints;
        [Tooltip("When its last objective is done, the game is won.")]
        [SerializeField] private ObjectiveManager objectives;
        [SerializeField] private string mainMenuScene = "MainMenu";
        [Tooltip("Seconds between the player's death and the Game Over screen (real time).")]
        [SerializeField, Min(0f)] private float gameOverDelay = 1.5f;

        public GameState State { get; private set; } = GameState.Playing;
        public event Action<GameState> StateChanged;

        private void OnEnable()
        {
            pauseAction.action.performed += OnPausePressed;
            pauseAction.action.Enable();
            playerHealth.Died += OnPlayerDied;
            if (objectives != null) objectives.AllCompleted += OnAllObjectivesCompleted;
        }

        private void OnDisable()
        {
            pauseAction.action.performed -= OnPausePressed;
            playerHealth.Died -= OnPlayerDied;
            if (objectives != null) objectives.AllCompleted -= OnAllObjectivesCompleted;
        }

        private void Start() => SetState(GameState.Playing);

        // Leaving the scene while paused must not leave the next scene frozen.
        private void OnDestroy() => Time.timeScale = 1f;

        // ---------- Buttons (pause and game over menus) ----------

        public void Resume()
        {
            if (State == GameState.Paused) SetState(GameState.Playing);
        }

        public void RestartFromCheckpoint() => checkpoints.ReloadAtLastCheckpoint();

        public void RestartLevel() => checkpoints.ReloadFromStart();

        public void QuitToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuScene);
        }

        // ---------- Transitions ----------

        private void OnPausePressed(InputAction.CallbackContext context)
        {
            if (State == GameState.Playing) SetState(GameState.Paused);
            else if (State == GameState.Paused) SetState(GameState.Playing);
        }

        private void OnPlayerDied()
        {
            playerInput.SetGameplayAllowed(false); // stop moving at once; the screen comes a moment later
            StartCoroutine(ShowGameOverAfterDelay());
        }

        private void OnAllObjectivesCompleted()
        {
            if (State == GameState.GameOver || State == GameState.Victory) return; // (also wins from Paused)
            Debug.Log("[AXIOM] Victory");
            SetState(GameState.Victory);
        }

        private IEnumerator ShowGameOverAfterDelay()
        {
            yield return new WaitForSecondsRealtime(gameOverDelay);
            SetState(GameState.GameOver);
        }

        private void SetState(GameState next)
        {
            State = next;
            bool playing = next == GameState.Playing;
            Time.timeScale = playing ? 1f : 0f;
            playerInput.SetGameplayAllowed(playing);
            cursorLock.SetLocked(playing);
            StateChanged?.Invoke(next);
        }
    }
}
