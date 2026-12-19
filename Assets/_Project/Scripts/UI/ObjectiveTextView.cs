// HUD objective (top left): "OBJECTIVE" and the current objective's text, typed out letter by letter like a
// telegraph. Listens to ObjectiveManager.ObjectiveChanged; it never polls. Uses unscaled time, so the text
// still finishes while the game is paused. The panel hides when there is no objective.
using System.Collections;
using Axiom.Core.Objectives;
using TMPro;
using UnityEngine;

namespace Axiom.UI
{
    public class ObjectiveTextView : MonoBehaviour
    {
        [SerializeField] private ObjectiveManager objectives;
        [SerializeField] private TextMeshProUGUI label;
        [SerializeField] private CanvasGroup group;
        [Tooltip("Letters typed per second.")]
        [SerializeField, Min(1f)] private float lettersPerSecond = 45f;
        [Tooltip("Pause (s) before a new objective starts typing, after the old one is cleared.")]
        [SerializeField, Min(0f)] private float delay = 0.4f;

        private Coroutine typing;

        private void OnEnable()
        {
            objectives.ObjectiveChanged += OnObjectiveChanged;
            group.alpha = 0f;
        }

        private void OnDisable() => objectives.ObjectiveChanged -= OnObjectiveChanged;

        private void OnObjectiveChanged(ObjectiveData objective)
        {
            if (typing != null) StopCoroutine(typing);
            typing = objective != null ? StartCoroutine(Type(objective.Text)) : null;
            if (objective == null) group.alpha = 0f;
        }

        // TextMeshPro's maxVisibleCharacters reveals the text without rebuilding the string each letter.
        private IEnumerator Type(string text)
        {
            label.text = text;
            label.maxVisibleCharacters = 0;
            group.alpha = 1f;
            yield return new WaitForSecondsRealtime(delay);
            float shown = 0f;
            while (shown < text.Length)
            {
                shown += lettersPerSecond * Time.unscaledDeltaTime;
                label.maxVisibleCharacters = Mathf.Min(text.Length, Mathf.FloorToInt(shown));
                yield return null;
            }
            typing = null;
        }
    }
}
