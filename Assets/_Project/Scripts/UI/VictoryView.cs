// Victory screen, a newspaper front page ("THE ALDENMOOR HERALD"): visible only in the Victory state.
// When the state changes to Victory it fills in the run's numbers from RunStats (time, detections, takedowns,
// gadgets used) and stamps the title (GHOST / STRATEGIST / BRUTE), then clears the checkpoint save, because
// the story is over. Buttons: play again from the start, or back to the main menu.
using Axiom.Core;
using TMPro;
using UnityEngine;

namespace Axiom.UI
{
    public class VictoryView : MenuPanel
    {
        [SerializeField] private GameStateManager gameState;
        [SerializeField] private RunStats stats;
        [SerializeField] private TextMeshProUGUI timeLabel;
        [SerializeField] private TextMeshProUGUI detectionsLabel;
        [SerializeField] private TextMeshProUGUI takedownsLabel;
        [SerializeField] private TextMeshProUGUI gadgetsLabel;
        [SerializeField] private LocalizedText titleStamp;
        [SerializeField] private LocalizedText titleLine;
        [SerializeField] private UnityEngine.UI.Button playAgainButton;
        [SerializeField] private UnityEngine.UI.Button mainMenuButton;

        private void Awake()
        {
            playAgainButton.onClick.AddListener(gameState.RestartLevel);
            mainMenuButton.onClick.AddListener(gameState.QuitToMainMenu);
            Show(false);
        }

        private void OnEnable() => gameState.StateChanged += OnStateChanged;

        private void OnDisable() => gameState.StateChanged -= OnStateChanged;

        private void OnStateChanged(GameState state)
        {
            if (state != GameState.Victory) return;
            Fill();
            CheckpointManager.ClearSave();
            Show(true);
        }

        private void Fill()
        {
            int seconds = Mathf.FloorToInt(stats.Seconds);
            timeLabel.text = $"{seconds / 60}:{seconds % 60:00}";
            detectionsLabel.text = stats.Detections.ToString();
            takedownsLabel.text = stats.Takedowns.ToString();
            gadgetsLabel.text = stats.GadgetsUsed.ToString();
            string title = stats.Title switch
            {
                RunTitle.Ghost => "victory.ghost",
                RunTitle.Strategist => "victory.strategist",
                _ => "victory.brute",
            };
            titleStamp.Show(title);
            titleLine.Show(title + ".line");
        }
    }
}
