// One step of the story, e.g. "Release the gate winch in the east arcade". An asset in Data/Objectives;
// ObjectiveManager lists them in order, world objects (triggers, levers) name the one they complete,
// and the HUD types out its text.
using UnityEngine;

namespace Axiom.Core.Objectives
{
    [CreateAssetMenu(menuName = "AXIOM/Objective", fileName = "Objective")]
    public class ObjectiveData : ScriptableObject
    {
        [Tooltip("Shown top left on the HUD with a typewriter effect.")]
        [SerializeField, TextArea(2, 4)] private string text;

        public string Text => text;
    }
}
