// One difficulty level (Data/Difficulty: Easy, Normal, Hard). It never copies a guard's or a gadget's value: it only says
// by how much to multiply it, so the balance itself stays in one place (GuardProfile, GadgetData) and Normal is x1.
// What is NOT here on purpose: the number of guards, their routes and everything an objective needs. These are the same at
// every level, so every level can be finished.
using UnityEngine;

namespace Axiom.Core
{
    public enum HintMode { Always, UntilLearned, Off }

    [CreateAssetMenu(fileName = "Difficulty", menuName = "AXIOM/Difficulty Profile")]
    public class DifficultyProfile : ScriptableObject
    {
        [Tooltip("Its texts in AXIOM_Texts.csv: <key>.name and <key>.description (main menu).")]
        public string textKey = "difficulty.normal";

        [Header("Guards (multipliers)")]
        [Tooltip("How fast suspicion fills while the player is seen. Civilians too.")]
        [Range(0.1f, 3f)] public float suspicionFill = 1f;
        [Tooltip("Baton and pistol damage.")]
        [Range(0.1f, 3f)] public float guardDamage = 1f;
        [Tooltip("Chance of a pistol hit (never above 100 %).")]
        [Range(0.1f, 2f)] public float pistolAccuracy = 1f;
        [Tooltip("Time a guard aims before his first attack: larger = more time to get away.")]
        [Range(0.1f, 3f)] public float aimTime = 1f;

        [Header("Gadgets")]
        [Tooltip("How long a guard lies after a Volta trap (multiplier).")]
        [Range(0.1f, 3f)] public float voltaDuration = 1f;
        [Tooltip("Share of the start charges the player has after a restart from a checkpoint (rounded up).")]
        [Range(0f, 1f)] public float checkpointCharges = 1f;

        [Header("Hints")]
        [Tooltip("Gadget hints: always on, until the gadget was used twice, or off. Off also lets the objective text fade; " +
                 "it comes back in the pause menu.")]
        public HintMode hints = HintMode.UntilLearned;

        public string NameKey => textKey + ".name";
        public string DescriptionKey => textKey + ".description";
    }
}
