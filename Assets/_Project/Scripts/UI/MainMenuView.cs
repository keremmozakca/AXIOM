// Main menu (MainMenu.unity): Start a new game (after choosing the difficulty), Continue from the saved checkpoint,
// Settings, a demo that plays itself (DemoPlayer), or Quit. Continue keeps the difficulty chosen last; it can be changed in Settings.
// Continue is only clickable when a checkpoint was saved. The cursor is freed here, because the
// Academy scene leaves it locked.
using Axiom.Autoplay;
using Axiom.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Axiom.UI
{
    public class MainMenuView : MenuPanel
    {
        [SerializeField] private string gameScene = "Academy";
        [SerializeField] private UnityEngine.UI.Button startButton;
        [SerializeField] private UnityEngine.UI.Button continueButton;
        [SerializeField] private UnityEngine.UI.Button settingsButton;
        [SerializeField] private UnityEngine.UI.Button controlsButton;
        [SerializeField] private UnityEngine.UI.Button creditsButton;
        [SerializeField] private UnityEngine.UI.Button quitButton;
        [SerializeField] private UnityEngine.UI.Button demoButton;
        [SerializeField] private DemoPlayer demo;
        [SerializeField] private SettingsMenuView settings;
        [SerializeField] private DifficultyMenuView difficultyMenu;
        [SerializeField] private MenuPageView controls;
        [SerializeField] private MenuPageView credits;

        private void Awake()
        {
            startButton.onClick.AddListener(OpenDifficulty);
            continueButton.onClick.AddListener(OnContinue);
            quitButton.onClick.AddListener(Application.Quit);
            demoButton.onClick.AddListener(demo.Begin);
            settingsButton.onClick.AddListener(OpenSettings);
            controlsButton.onClick.AddListener(() => OpenPage(controls));
            creditsButton.onClick.AddListener(() => OpenPage(credits));
        }

        private void OnEnable()
        {
            settings.Closed += OnPageClosed;
            controls.Closed += OnPageClosed;
            credits.Closed += OnPageClosed;
            difficultyMenu.Closed += OnPageClosed;
            difficultyMenu.Chosen += StartNewGame;
        }

        private void OnDisable()
        {
            settings.Closed -= OnPageClosed;
            controls.Closed -= OnPageClosed;
            credits.Closed -= OnPageClosed;
            difficultyMenu.Closed -= OnPageClosed;
            difficultyMenu.Chosen -= StartNewGame;
        }

        private void OpenDifficulty()
        {
            Show(false);
            difficultyMenu.Open();
        }

        private void OpenSettings()
        {
            Show(false);
            settings.Open();
        }

        private void OpenPage(MenuPageView page)
        {
            Show(false);
            page.Open();
        }

        private void OnPageClosed() => Show(true);

        private void Start()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            continueButton.interactable = CheckpointManager.HasSave;
            Show(true);
        }

        private void StartNewGame()
        {
            CheckpointManager.StartNewGame();
            SceneManager.LoadScene(gameScene);
        }

        private void OnContinue()
        {
            CheckpointManager.ContinueFromSave();
            SceneManager.LoadScene(gameScene);
        }
    }
}
