// Main menu page between "Start" and the game: one card per difficulty level (name and a line on what it means) and Back.
// The level chosen last time has the focus. MainMenuView opens it and starts the game when Chosen fires.
using System;
using Axiom.Core;
using UnityEngine;

namespace Axiom.UI
{
    public class DifficultyMenuView : MenuPanel
    {
        [SerializeField] private DifficultySettings difficulty;
        [Tooltip("One button per level, in the order of DifficultySettings.")]
        [SerializeField] private UnityEngine.UI.Button[] levelButtons;
        [SerializeField] private UnityEngine.UI.Button backButton;

        public event Action Chosen;
        public event Action Closed;

        protected override UnityEngine.UI.Selectable FirstSelected => levelButtons[difficulty.SelectedIndex];

        private void Awake()
        {
            for (int i = 0; i < levelButtons.Length; i++)
            {
                int level = i; // each listener keeps its own index
                levelButtons[i].onClick.AddListener(() => Choose(level));
            }
            backButton.onClick.AddListener(Close);
            Show(false);
        }

        public void Open() => Show(true);

        private void Choose(int level)
        {
            difficulty.Select(level);
            Chosen?.Invoke();
        }

        private void Close()
        {
            Show(false);
            Closed?.Invoke();
        }
    }
}
