// The "Difficulty" button in the settings panel: each click chooses the next level. In the Academy the choice waits for the
// next checkpoint (DifficultyDirector), and the row says so as long as another level is still in force.
using Axiom.Core;
using TMPro;
using UnityEngine;

namespace Axiom.UI
{
    public class DifficultyRow : MonoBehaviour
    {
        [SerializeField] private DifficultySettings difficulty;
        [SerializeField] private UnityEngine.UI.Button button;
        [SerializeField] private TextMeshProUGUI label;
        [Tooltip("On in the Academy, off in the main menu (nothing is running there).")]
        [SerializeField] private bool inGame;

        private void Awake() => button.onClick.AddListener(() => difficulty.Select((difficulty.SelectedIndex + 1) % difficulty.Count));

        private void OnEnable()
        {
            difficulty.Changed += Refresh;
            Refresh();
        }

        private void OnDisable() => difficulty.Changed -= Refresh;

        private void Refresh()
        {
            bool waits = inGame && difficulty.Selected != difficulty.Active;
            label.text = $"Difficulty: {difficulty.Selected.displayName}{(waits ? "  (from the next checkpoint)" : "")}";
        }
    }
}
