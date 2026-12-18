// A red full-screen flash when the player loses health, so a hit is felt even without looking at the bar.
// Starts on the HealthChanged event (only when health went down) and fades out over FadeTime.
using Axiom.Player;
using UnityEngine;

namespace Axiom.UI
{
    public class DamageFlashView : MonoBehaviour
    {
        [SerializeField] private PlayerHealth health;
        [SerializeField] private CanvasGroup flash;
        [SerializeField, Range(0f, 1f)] private float peakAlpha = 0.35f;
        [SerializeField, Min(0.05f)] private float fadeTime = 0.4f;

        private float lastHealth;

        private void OnEnable() => health.HealthChanged += OnHealthChanged;

        private void OnDisable() => health.HealthChanged -= OnHealthChanged;

        private void Start()
        {
            lastHealth = health.Current;
            flash.alpha = 0f;
        }

        private void OnHealthChanged(float current, float max)
        {
            if (current < lastHealth) flash.alpha = peakAlpha;
            lastHealth = current;
        }

        // Only runs work while a flash is visible.
        private void Update()
        {
            if (flash.alpha <= 0f) return;
            flash.alpha = Mathf.MoveTowards(flash.alpha, 0f, peakAlpha / fadeTime * Time.unscaledDeltaTime);
        }
    }
}
