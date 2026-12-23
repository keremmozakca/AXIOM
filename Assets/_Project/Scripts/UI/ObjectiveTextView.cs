// HUD objective (top left): "OBJECTIVE" and the current objective's text, typed out letter by letter like a
// telegraph. Listens to ObjectiveManager.ObjectiveChanged; it never polls. Uses unscaled time, so the text
// still finishes while the game is paused. The panel hides when there is no objective.
// Hard (hints off): the text fades after hardSeconds and comes back in the pause menu, with progress and with a new objective.
// A "collect several" objective shows its count after the text, "(1/3)"; progress only updates the number.
using System.Collections;
using Axiom.Core;
using Axiom.Core.Objectives;
using TMPro;
using UnityEngine;

namespace Axiom.UI
{
    public class ObjectiveTextView : MonoBehaviour
    {
        [SerializeField] private ObjectiveManager objectives;
        [SerializeField] private DifficultySettings difficulty;
        [SerializeField] private GameStateManager gameState;
        [SerializeField] private TextMeshProUGUI label;
        [SerializeField] private CanvasGroup group;
        [Tooltip("Letters typed per second.")]
        [SerializeField, Min(1f)] private float lettersPerSecond = 45f;
        [Tooltip("Pause (s) before a new objective starts typing, after the old one is cleared.")]
        [SerializeField, Min(0f)] private float delay = 0.4f;
        [Tooltip("Difficulty with hints off: seconds the text stays before it fades.")]
        [SerializeField, Min(1f)] private float hardSeconds = 10f;
        [SerializeField, Min(0.01f)] private float fadeSeconds = 0.6f;

        private Coroutine typing;
        private Coroutine fading;

        private void OnEnable()
        {
            objectives.ObjectiveChanged += OnObjectiveChanged;
            objectives.ObjectiveProgressed += OnObjectiveProgressed;
            gameState.StateChanged += OnStateChanged;
            difficulty.Changed += ShowPanel;
            group.alpha = 0f;
        }

        private void OnDisable()
        {
            objectives.ObjectiveChanged -= OnObjectiveChanged;
            objectives.ObjectiveProgressed -= OnObjectiveProgressed;
            gameState.StateChanged -= OnStateChanged;
            difficulty.Changed -= ShowPanel;
        }

        private void OnObjectiveChanged(ObjectiveData objective)
        {
            if (typing != null) StopCoroutine(typing);
            typing = objective != null ? StartCoroutine(Type(Format(objective, 0))) : null;
            ShowPanel();
        }

        // Same length as before (the digits change), so a text still being typed keeps typing.
        private void OnObjectiveProgressed(ObjectiveData objective, int progress)
        {
            label.text = Format(objective, progress);
            ShowPanel();
        }

        // Pausing brings a faded text back; playing on starts its time again.
        private void OnStateChanged(GameState state) => ShowPanel();

        // The panel is visible while there is an objective. With hints off its time starts now, but not while paused.
        private void ShowPanel()
        {
            if (fading != null) StopCoroutine(fading);
            fading = null;
            group.alpha = objectives.Current != null ? 1f : 0f;
            if (objectives.Current != null && difficulty.Active.hints == HintMode.Off && gameState.State == GameState.Playing)
                fading = StartCoroutine(FadeLater());
        }

        private IEnumerator FadeLater()
        {
            yield return new WaitForSeconds(hardSeconds);
            for (float t = 0f; t < fadeSeconds; t += Time.deltaTime)
            {
                group.alpha = 1f - t / fadeSeconds;
                yield return null;
            }
            group.alpha = 0f;
            fading = null;
        }

        private static string Format(ObjectiveData objective, int progress) =>
            objective.Count > 1 ? $"{objective.Text}  ({progress}/{objective.Count})" : objective.Text;

        // TextMeshPro's maxVisibleCharacters reveals the text without rebuilding the string each letter.
        private IEnumerator Type(string text)
        {
            label.text = text;
            label.maxVisibleCharacters = 0;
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
