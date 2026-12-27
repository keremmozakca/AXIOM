// DEMO PLAYER — "Play a Demo" in the main menu: the game plays itself, from the opening film to the victory screen.
// It stands in MainMenu.unity and stays alive while the Academy is loaded (and reloaded after a death), because it owns the
// automatic player: AutoplayPilot decides where to go, AutoplayPad sends that as the input of a virtual gamepad. So the demo uses
// the same controls, guards and objectives as a person; nothing is scripted.
//   Enter : skips a film, as always.   Esc : pause menu; Resume goes on with the demo, Main Menu ends it.
// The person's own saved game and difficulty are remembered at the start and put back at the end.
using Axiom.Core;
using Axiom.Core.Objectives;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Axiom.Autoplay
{
    public class DemoPlayer : MonoBehaviour
    {
        [SerializeField] private string menuScene = "MainMenu";
        [SerializeField] private string gameScene = "Academy";
        [SerializeField] private DifficultySettings difficulty;
        [Tooltip("The level the demo is played on: 0 = Easy, 1 = Normal, 2 = Hard.")]
        [SerializeField, Min(0)] private int demoLevel = 1;
        [Tooltip("The line in the corner: DEMO, and the key for the menu.")]
        [SerializeField] private GameObject caption;

        private AutoplayPad pad;
        private AutoplayPilot pilot;
        private bool running;

        // What the person had before the demo.
        private string savedCheckpoint;
        private int savedObjective, savedLevel;

        private void Awake() => caption.SetActive(false);

        // Called by the button in the main menu.
        public void Begin()
        {
            if (running) return;
            running = true;
            savedCheckpoint = PlayerPrefs.GetString(CheckpointManager.SaveKey, string.Empty);
            savedObjective = PlayerPrefs.GetInt(ObjectiveManager.SaveKey, 0);
            savedLevel = difficulty.SelectedIndex;

            difficulty.Select(demoLevel);
            CheckpointManager.StartNewGame();
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
            pad = new AutoplayPad();
            pilot = new AutoplayPilot(pad, new AutoplayLog(pictures: false), rush: false, watchFilms: true);
            caption.SetActive(true);
            SceneManager.LoadScene(gameScene);
        }

        private void Update()
        {
            if (!running || SceneManager.GetActiveScene().name != gameScene) return;
            pilot.Tick();
            pad.Send();
            if (pilot.IsDone) End(); // the victory screen is open: its buttons belong to the person again
        }

        // Main Menu was chosen in the pause menu. That scene has its own DemoPlayer; this one has done its work. Its Start has not
        // run yet, so Continue already sees the person's saved game again.
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == menuScene) End();
        }

        private void End()
        {
            Release();
            Destroy(gameObject);
        }

        private void OnDestroy() => Release(); // the game was closed during the demo

        private void Release()
        {
            if (!running) return;
            running = false;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            pad.Dispose();
            if (savedCheckpoint.Length > 0) PlayerPrefs.SetString(CheckpointManager.SaveKey, savedCheckpoint);
            else PlayerPrefs.DeleteKey(CheckpointManager.SaveKey);
            PlayerPrefs.SetInt(ObjectiveManager.SaveKey, savedObjective);
            difficulty.Select(savedLevel);
            PlayerPrefs.Save();
        }
    }
}
