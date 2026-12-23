// DIFFICULTY SETTINGS — which level the player chose and which one is in force. One asset (Data/Difficulty), referenced by
// everything that asks for a multiplier.
//   Selected : the choice in the menu, saved in PlayerPrefs.
//   Active   : what the game uses right now. DifficultyDirector copies Selected to Active when the Academy loads and at every
//              checkpoint, so a change in the pause menu never alters a fight that is already going on.
// Changed fires after both, for the settings row and the hint views.
using System;
using UnityEngine;

namespace Axiom.Core
{
    [CreateAssetMenu(fileName = "DifficultySettings", menuName = "AXIOM/Difficulty Settings")]
    public class DifficultySettings : ScriptableObject
    {
        private const string SaveKey = "options.difficulty";

        [Tooltip("From the easiest to the hardest.")]
        [SerializeField] private DifficultyProfile[] levels = Array.Empty<DifficultyProfile>();
        [SerializeField, Min(0)] private int defaultLevel = 1;

        [NonSerialized] private DifficultyProfile active;

        public event Action Changed;

        public int Count => levels.Length;
        public int SelectedIndex => Mathf.Clamp(PlayerPrefs.GetInt(SaveKey, defaultLevel), 0, levels.Length - 1);
        public DifficultyProfile Selected => levels[SelectedIndex];
        public DifficultyProfile Active => active != null ? active : Selected;

        public DifficultyProfile Level(int index) => levels[index];

        public void Select(int index)
        {
            PlayerPrefs.SetInt(SaveKey, Mathf.Clamp(index, 0, levels.Length - 1));
            Changed?.Invoke();
        }

        public void Apply()
        {
            active = Selected;
            Changed?.Invoke();
        }
    }
}
