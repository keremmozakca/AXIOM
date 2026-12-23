// HUD gadget hint (above the gadget wheel): one or two lines on how the selected gadget is used. It teaches and then keeps
// quiet: each gadget's text is gone for good once the gadget was used `usesToLearn` times.
// It appears for `showSeconds` when another gadget is selected, when a charge is picked up and when a new objective starts.
// The difficulty decides how much it helps: Easy = always there, Normal = as above, Hard = never.
// Everything arrives as an event (GadgetBelt, ObjectiveManager, DifficultySettings). The number of uses is kept in a static table, so a restart
// from a checkpoint does not teach the same thing again.
using System.Collections;
using System.Collections.Generic;
using Axiom.Core;
using Axiom.Core.Objectives;
using Axiom.Gadgets;
using TMPro;
using UnityEngine;

namespace Axiom.UI
{
    public class GadgetHintView : MonoBehaviour
    {
        [SerializeField] private GadgetBelt belt;
        [SerializeField] private ObjectiveManager objectives;
        [SerializeField] private DifficultySettings difficulty;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private TextMeshProUGUI label;
        [SerializeField, Min(1)] private int usesToLearn = 2;
        [SerializeField, Min(1f)] private float showSeconds = 12f;
        [SerializeField, Min(0.01f)] private float fadeSeconds = 0.4f;

        private static readonly Dictionary<GadgetData, int> uses = new Dictionary<GadgetData, int>();

        private readonly Dictionary<GadgetData, int> lastCharges = new Dictionary<GadgetData, int>();

        // Statics are not cleared when Domain Reload is off in the Editor; clear them at every Play.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => uses.Clear();

        private void OnEnable()
        {
            belt.SelectionChanged += Show;
            belt.ChargesChanged += OnChargesChanged;
            objectives.ObjectiveChanged += OnObjectiveChanged;
            difficulty.Changed += OnDifficultyChanged;
            group.alpha = 0f;
        }

        private void OnDisable()
        {
            belt.SelectionChanged -= Show;
            belt.ChargesChanged -= OnChargesChanged;
            objectives.ObjectiveChanged -= OnObjectiveChanged;
            difficulty.Changed -= OnDifficultyChanged;
        }

        private void OnObjectiveChanged(ObjectiveData objective) => Show(belt.Selected);

        private void OnDifficultyChanged() => Show(belt.Selected);

        private void OnChargesChanged(GadgetData gadget, int current, int max)
        {
            bool known = lastCharges.TryGetValue(gadget, out int last);
            lastCharges[gadget] = current;
            if (!known) return;
            if (current < last)
            {
                uses[gadget] = UsesOf(gadget) + 1;
                if (gadget == belt.Selected && !Wanted(gadget)) Hide();
            }
            else if (gadget == belt.Selected) Show(gadget);
        }

        private static int UsesOf(GadgetData gadget) => uses.TryGetValue(gadget, out int count) ? count : 0;

        private bool Wanted(GadgetData gadget) => belt.GetCharges(gadget) > 0 && difficulty.Active.hints switch
        {
            HintMode.Always => true,
            HintMode.UntilLearned => UsesOf(gadget) < usesToLearn,
            _ => false,
        };

        private void Show(GadgetData gadget)
        {
            if (gadget == null || gadget.usageHint.Length == 0 || !Wanted(gadget))
            {
                Hide();
                return;
            }
            label.text = gadget.usageHint;
            StopAllCoroutines();
            StartCoroutine(ShowForAWhile());
        }

        private void Hide()
        {
            StopAllCoroutines();
            group.alpha = 0f;
        }

        private IEnumerator ShowForAWhile()
        {
            group.alpha = 1f;
            if (difficulty.Active.hints == HintMode.Always) yield break;
            yield return new WaitForSeconds(showSeconds);
            for (float t = 0f; t < fadeSeconds; t += Time.deltaTime)
            {
                group.alpha = 1f - t / fadeSeconds;
                yield return null;
            }
            group.alpha = 0f;
        }
    }
}
