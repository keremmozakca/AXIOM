// Plays a hit sound when the player loses health. Listens to PlayerHealth.HealthChanged, which also fires while
// health regenerates, so it only reacts when the new value is lower than the last one.
using Axiom.Player;
using UnityEngine;

namespace Axiom.Audio
{
    public class PlayerHurtSound : MonoBehaviour
    {
        [SerializeField] private PlayerHealth health;
        [SerializeField] private AudioOneShotPool pool;
        [SerializeField] private SoundSet hurt;

        private float lastHealth;

        private void OnEnable()
        {
            lastHealth = float.PositiveInfinity; // health may not be set up yet; the first change is a hit
            health.HealthChanged += OnHealthChanged;
        }

        private void OnDisable() => health.HealthChanged -= OnHealthChanged;

        private void OnHealthChanged(float current, float max)
        {
            if (current < lastHealth) pool.Play(hurt, health.transform.position + Vector3.up);
            lastHealth = current;
        }
    }
}
