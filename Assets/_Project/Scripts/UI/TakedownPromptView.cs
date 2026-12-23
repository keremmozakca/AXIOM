// HUD takedown prompt (lower middle): "HOLD [E]  TAKEDOWN", shown only while a takedown is possible.
// Listens to PlayerTakedown.TargetChanged; it never polls.
using Axiom.Core;
using Axiom.Player;
using UnityEngine;

namespace Axiom.UI
{
    public class TakedownPromptView : MonoBehaviour
    {
        [SerializeField] private PlayerTakedown takedown;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private LocalizedText label;

        private void OnEnable()
        {
            label.Show("prompt.hold", new TextKey("prompt.takedown"));
            takedown.TargetChanged += OnTargetChanged;
            OnTargetChanged(takedown.HasTarget);
        }

        private void OnDisable() => takedown.TargetChanged -= OnTargetChanged;

        private void OnTargetChanged(bool available) => group.alpha = available ? 1f : 0f;
    }
}
