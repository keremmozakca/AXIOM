// HUD takedown prompt (lower middle): "HOLD [E]  TAKEDOWN", shown only while a takedown is possible.
// Listens to PlayerTakedown.TargetChanged; it never polls.
using Axiom.Player;
using UnityEngine;

namespace Axiom.UI
{
    public class TakedownPromptView : MonoBehaviour
    {
        [SerializeField] private PlayerTakedown takedown;
        [SerializeField] private CanvasGroup group;

        private void OnEnable()
        {
            takedown.TargetChanged += OnTargetChanged;
            OnTargetChanged(takedown.HasTarget);
        }

        private void OnDisable() => takedown.TargetChanged -= OnTargetChanged;

        private void OnTargetChanged(bool available) => group.alpha = available ? 1f : 0f;
    }
}
