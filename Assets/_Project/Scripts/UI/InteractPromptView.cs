// HUD interact prompt (lower middle, where the takedown prompt sits): "HOLD [E]   RELEASE WINCH".
// Listens to PlayerInteractor.FocusChanged and shows the focused object's verb; hidden when nothing is focused.
using Axiom.Core;
using Axiom.Player;
using UnityEngine;

namespace Axiom.UI
{
    public class InteractPromptView : MonoBehaviour
    {
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private LocalizedText label;

        private void OnEnable()
        {
            interactor.FocusChanged += OnFocusChanged;
            OnFocusChanged(interactor.Focused);
        }

        private void OnDisable() => interactor.FocusChanged -= OnFocusChanged;

        private void OnFocusChanged(IInteractable focused)
        {
            group.alpha = focused != null ? 1f : 0f;
            if (focused != null) label.Show("prompt.hold", new TextKey(focused.PromptKey));
        }
    }
}
