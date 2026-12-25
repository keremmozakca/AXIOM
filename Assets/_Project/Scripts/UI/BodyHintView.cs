// HUD hint while the player drags a body: where to take it and how to let go. It comes from PlayerBodyDrag.Started and goes
// after showSeconds or when he lets go. The difficulty decides like for the gadget hints: Easy = every time, Normal = the first
// `timesToLearn` bodies, Hard = never.
using System.Collections;
using Axiom.Core;
using Axiom.Player;
using UnityEngine;

namespace Axiom.UI
{
    public class BodyHintView : MonoBehaviour
    {
        [SerializeField] private PlayerBodyDrag drag;
        [SerializeField] private DifficultySettings difficulty;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private LocalizedText label;
        [SerializeField] private string textKey = "hint.body";
        [SerializeField, Min(1)] private int timesToLearn = 2;
        [SerializeField, Min(1f)] private float showSeconds = 9f;

        private static int timesShown;

        // Statics are not cleared when Domain Reload is off in the Editor; clear them at every Play.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => timesShown = 0;

        private void OnEnable()
        {
            label.Show(textKey);
            group.alpha = 0f;
            drag.Started += OnStarted;
            drag.PromptChanged += OnPromptChanged;
        }

        private void OnDisable()
        {
            drag.Started -= OnStarted;
            drag.PromptChanged -= OnPromptChanged;
        }

        private void OnStarted()
        {
            HintMode mode = difficulty.Active.hints;
            if (mode != HintMode.Always && (mode != HintMode.UntilLearned || timesShown >= timesToLearn)) return;
            timesShown++;
            StopAllCoroutines();
            StartCoroutine(ShowForAWhile());
        }

        private void OnPromptChanged(string key)
        {
            if (key == null) Hide(); // he has let go
        }

        private IEnumerator ShowForAWhile()
        {
            group.alpha = 1f;
            yield return new WaitForSeconds(showSeconds);
            Hide();
        }

        private void Hide()
        {
            StopAllCoroutines();
            group.alpha = 0f;
        }
    }
}
