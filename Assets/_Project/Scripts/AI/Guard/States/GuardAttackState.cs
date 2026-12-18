// ATTACK — the player is visible and in range: entered within EngageRange (8 m), kept up to PistolRange (12 m).
// The guard stops, faces the player and attacks on a cooldown:
//   within 2 m: baton, always hits, 20 damage;
//   2–12 m:     pistol, 10 damage. Hit chance falls with distance (70 % close → 30 % at 12 m) and is
//               lower again if the player is running. Every shot is a loud noise (25 m) other guards hear.
// Fairness: the guard first aims for AimTime, so the player has a moment to react. The next-attack time
// is kept when the guard leaves and re-enters this state, so flickering line of sight
// (Attack → Chase → Attack) cannot make it fire faster than its cooldown.
// Leaves when: the player is out of sight or beyond pistol range → Chase.
using Axiom.Core.Events;
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class GuardAttackState : GuardState
    {
        private float nextAttackTime;

        public GuardAttackState(GuardBrain brain) : base(brain) { }

        public override string Name => "Attack";

        public override void Enter()
        {
            brain.Stop();
            // Aim first, but never shorten a cooldown that is still running from an earlier attack.
            nextAttackTime = Mathf.Max(nextAttackTime, Time.time + Profile.aimTime);
        }

        public override void Tick(float deltaTime)
        {
            Vector3 targetPosition = brain.Target.Position;
            brain.FaceTowards(targetPosition, deltaTime);
            if (Time.time < nextAttackTime) return;

            float distance = Vector3.Distance(Transform.position, targetPosition);
            if (distance <= Profile.batonRange) SwingBaton();
            else FirePistol(distance);
        }

        private void SwingBaton()
        {
            nextAttackTime = Time.time + Profile.batonCooldown;
            brain.Target.Damageable.TakeDamage(Profile.batonDamage, Transform.position);
            brain.Bark("Take that!");
            brain.Log($"baton hit ({Profile.batonDamage} damage)");
        }

        private void FirePistol(float distance)
        {
            nextAttackTime = Time.time + Profile.pistolCooldown;
            brain.EmitNoise(NoiseType.Gunshot, Profile.gunshotNoiseRadius);

            float accuracy = PistolAccuracy(distance);
            bool hit = Random.value <= accuracy;
            if (hit) brain.Target.Damageable.TakeDamage(Profile.pistolDamage, Transform.position);
            brain.Log($"pistol {(hit ? "hit" : "miss")} at {distance:0.0} m (chance {accuracy:P0})");
        }

        // 0 at baton range, 1 at pistol range → blend between the close and far accuracy.
        private float PistolAccuracy(float distance)
        {
            float t = Mathf.InverseLerp(Profile.batonRange, Profile.pistolRange, distance);
            float accuracy = Mathf.Lerp(Profile.pistolAccuracy, Profile.pistolAccuracyAtMaxRange, t);
            if (brain.Target.Speed > Profile.fastTargetSpeed) accuracy *= Profile.movingTargetAccuracy;
            return accuracy;
        }
    }
}
