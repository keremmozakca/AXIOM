// ATTACK — the player is visible and in range. The guard stops, faces the player and attacks on a cooldown:
//   within 2 m: baton, always hits, 20 damage;
//   2–12 m:     pistol, 10 damage. Hit chance = accuracy, lower if the player is running (harder to hit).
//               Every shot is a loud noise (25 m) that other guards can hear.
// Leaves when: the player is out of sight or beyond pistol range → Chase.
using Axiom.Core.Events;
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class GuardAttackState : GuardState
    {
        private float cooldown;

        public GuardAttackState(GuardBrain brain) : base(brain) { }

        public override string Name => "Attack";

        public override void Enter()
        {
            brain.Stop();
            cooldown = 0.4f; // short wind-up so the first shot is not instant
        }

        public override void Tick(float deltaTime)
        {
            Vector3 targetPosition = brain.Target.Position;
            brain.FaceTowards(targetPosition, deltaTime);

            cooldown -= deltaTime;
            if (cooldown > 0f) return;

            float distance = Vector3.Distance(Transform.position, targetPosition);
            if (distance <= Profile.batonRange) SwingBaton();
            else FirePistol();
        }

        private void SwingBaton()
        {
            cooldown = Profile.batonCooldown;
            brain.Target.Damageable.TakeDamage(Profile.batonDamage, Transform.position);
            brain.Bark("Take that!");
        }

        private void FirePistol()
        {
            cooldown = Profile.pistolCooldown;
            brain.EmitNoise(NoiseType.Gunshot, Profile.gunshotNoiseRadius);

            float accuracy = Profile.pistolAccuracy;
            if (brain.Target.Speed > Profile.fastTargetSpeed) accuracy *= Profile.movingTargetAccuracy;
            if (Random.value <= accuracy) brain.Target.Damageable.TakeDamage(Profile.pistolDamage, Transform.position);
        }
    }
}
