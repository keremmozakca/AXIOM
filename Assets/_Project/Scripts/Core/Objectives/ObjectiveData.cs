// One step of the story, e.g. "Release the gate winch in the east arcade". An asset in Data/Objectives;
// ObjectiveManager lists them in order, world objects (triggers, levers) name the one they complete,
// and the HUD types out its text. Count > 1 makes a "collect several" objective ("Find Lenz's notes (1/3)"):
// it is done after Count completions, e.g. three note interactables that all name this objective.
using UnityEngine;

namespace Axiom.Core.Objectives
{
    [CreateAssetMenu(menuName = "AXIOM/Objective", fileName = "Objective")]
    public class ObjectiveData : ScriptableObject
    {
        [Tooltip("Key of the text (AXIOM_Texts.csv), shown top left on the HUD with a typewriter effect.")]
        [SerializeField] private string textKey;

        [Tooltip("How many times it must be completed (e.g. 3 notes). 1 = a single action.")]
        [SerializeField, Min(1)] private int count = 1;

        public string TextKey => textKey;
        public int Count => count;
    }
}
