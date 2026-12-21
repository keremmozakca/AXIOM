// Pause menu: visible only while the game state is Paused. Its buttons call GameStateManager methods;
// the listeners are added in code here, so every button's job can be read in one place.
// Settings and Controls hide this panel and open their page; when that closes, this one comes back.
using Axiom.Core;
using UnityEngine;

namespace Axiom.UI
{
    public class PauseMenuView : MenuPanel
    {
        [SerializeField] private GameStateManager gameState;
        [SerializeField] private UnityEngine.UI.Button resumeButton;
        [SerializeField] private UnityEngine.UI.Button checkpointButton;
        [SerializeField] private UnityEngine.UI.Button settingsButton;
        [SerializeField] private SettingsMenuView settings;
        [SerializeField] private UnityEngine.UI.Button controlsButton;
        [SerializeField] private ControlsMenuView controls;
        [SerializeField] private UnityEngine.UI.Button mainMenuButton;

        private void Awake()
        {
            resumeButton.onClick.AddListener(gameState.Resume);
            checkpointButton.onClick.AddListener(gameState.RestartFromCheckpoint);
            mainMenuButton.onClick.AddListener(gameState.QuitToMainMenu);
            settingsButton.onClick.AddListener(OpenSettings);
            if (controlsButton != null) controlsButton.onClick.AddListener(OpenControls);
            Show(false);
        }

        private void OnEnable()
        {
            gameState.StateChanged += OnStateChanged;
            settings.Closed += OnSettingsClosed;
            if (controls != null) controls.Closed += OnSettingsClosed;
        }

        private void OnDisable()
        {
            gameState.StateChanged -= OnStateChanged;
            settings.Closed -= OnSettingsClosed;
            if (controls != null) controls.Closed -= OnSettingsClosed;
        }

        private void OpenSettings()
        {
            Show(false);
            settings.Open();
        }

        private void OpenControls()
        {
            Show(false);
            controls.Open();
        }

        private void OnSettingsClosed() => Show(gameState.State == GameState.Paused);

        private void OnStateChanged(GameState state) => Show(state == GameState.Paused);
    }
}
