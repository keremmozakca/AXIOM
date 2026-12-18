// Player health: 100 HP, takes damage from guards (IDamageable) and slowly regenerates after
// a few seconds without damage. The HUD and the game-state manager will listen to the two events;
// nothing polls this every frame.
using System;
using Axiom.Core;
using UnityEngine;

namespace Axiom.Player
{
    public class PlayerHealth : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;
        [Tooltip("Seconds without damage before health starts to come back.")]
        [SerializeField, Min(0f)] private float regenDelay = 6f;
        [SerializeField, Min(0f)] private float regenPerSecond = 8f;

        public event Action<float, float> HealthChanged; // current, max
        public event Action Died;

        public float Current { get; private set; }
        public float Max => maxHealth;
        public bool IsDead => Current <= 0f;

        private float lastDamageTime = float.NegativeInfinity;

        private void Awake() => Current = maxHealth;

        public void TakeDamage(float amount, Vector3 sourcePosition)
        {
            if (IsDead || amount <= 0f) return;
            Current = Mathf.Max(0f, Current - amount);
            lastDamageTime = Time.time;
            HealthChanged?.Invoke(Current, maxHealth);
            if (IsDead) Died?.Invoke();
        }

        private void Update()
        {
            if (IsDead || Current >= maxHealth || Time.time - lastDamageTime < regenDelay) return;
            Current = Mathf.Min(maxHealth, Current + regenPerSecond * Time.deltaTime);
            HealthChanged?.Invoke(Current, maxHealth);
        }
    }
}
