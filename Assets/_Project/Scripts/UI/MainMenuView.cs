// Main menu (MainMenu.unity): Start a new game, Continue from the saved checkpoint, or Quit.
// Continue is only clickable when a checkpoint was saved. The cursor is freed here, because the
// Academy scene leaves it locked.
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
        [SerializeField] private UnityEngine.UI.Button quitButton;

        private void Awake()
        {
            startButton.onClick.AddListener(OnStart);
            continueButton.onClick.AddListener(OnContinue);
            quitButton.onClick.AddListener(Application.Quit);
        }

        private void Start()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            continueButton.interactable = CheckpointManager.HasSave;
            Show(true);
        }

        private void OnStart()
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
