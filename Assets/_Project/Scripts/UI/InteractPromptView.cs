// HUD interact prompt (lower middle, where the takedown prompt sits): "HOLD [E]   RELEASE WINCH".
// Listens to PlayerInteractor.FocusChanged and shows the focused object's verb; hidden when nothing is focused.
// While the player drags a body nothing is focused, and PlayerBodyDrag says what the key does then (lay down / hide).
using Axiom.Core;
using Axiom.Player;
using UnityEngine;

namespace Axiom.UI
{
    public class InteractPromptView : MonoBehaviour
    {
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private PlayerBodyDrag drag;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private LocalizedText label;

        private void OnEnable()
        {
            interactor.FocusChanged += OnFocusChanged;
            drag.PromptChanged += Show;
            OnFocusChanged(interactor.Focused);
        }

        private void OnDisable()
        {
            interactor.FocusChanged -= OnFocusChanged;
            drag.PromptChanged -= Show;
        }

        private void OnFocusChanged(IInteractable focused) => Show(focused?.PromptKey ?? drag.Prompt);

        private void Show(string verbKey)
        {
            group.alpha = verbKey != null ? 1f : 0f;
            if (verbKey != null) label.Show("prompt.hold", new TextKey(verbKey));
        }
    }
}
