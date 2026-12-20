// Camera shake when the player is hit (GDD: "camera shake when taking damage"). Listens to PlayerHealth.HealthChanged
// (which also fires while health regenerates, so only a drop counts) and sends a Cinemachine impulse. The force
// grows with the damage: forcePerDamage x lost HP, clamped to maxForce. The CinemachineImpulseListener on the
// follow camera turns the impulse into shake.
using Axiom.Player;
using Unity.Cinemachine;
using UnityEngine;

namespace Axiom.VFX
{
    public class PlayerHurtShake : MonoBehaviour
    {
        [SerializeField] private PlayerHealth health;
        [SerializeField] private CinemachineImpulseSource impulse;
        [SerializeField, Min(0f)] private float forcePerDamage = 0.04f;
        [SerializeField, Min(0f)] private float maxForce = 1f;

        private float lastHealth;

        private void OnEnable()
        {
            lastHealth = health.Max; // the player starts at full health; PlayerHealth sends no event for that
            health.HealthChanged += OnHealthChanged;
        }

        private void OnDisable() => health.HealthChanged -= OnHealthChanged;

        private void OnHealthChanged(float current, float max)
        {
            if (current < lastHealth)
                impulse.GenerateImpulseWithForce(Mathf.Min((lastHealth - current) * forcePerDamage, maxForce));
            lastHealth = current;
        }
    }
}
