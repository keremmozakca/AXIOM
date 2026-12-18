// HUD health bar (bottom left). Listens to PlayerHealth.HealthChanged and only then resizes the fill:
// the fill's right edge (anchorMax.x) is current / max, so 50 HP of 100 fills half the frame.
using Axiom.Player;
using UnityEngine;

namespace Axiom.UI
{
    public class HealthBarView : MonoBehaviour
    {
        [SerializeField] private PlayerHealth health;
        [SerializeField] private RectTransform fill;

        private void OnEnable() => health.HealthChanged += OnHealthChanged;

        private void OnDisable() => health.HealthChanged -= OnHealthChanged;

        private void Start() => OnHealthChanged(health.Current, health.Max);

        private void OnHealthChanged(float current, float max)
        {
            Vector2 anchorMax = fill.anchorMax;
            anchorMax.x = max > 0f ? Mathf.Clamp01(current / max) : 0f;
            fill.anchorMax = anchorMax;
        }
    }
}
