// ATTACK — the player is visible and in range: entered within EngageRange (8 m), kept up to PistolRange (12 m).
// The guard stops, faces the player and attacks on a cooldown. Shortly before each attack he picks the weapon by distance
// (changing it costs WeaponSwapTime):
//   within 2 m: baton, 20 damage. The blow lands BatonHitDelay after the swing starts and only if the player is still
//               within BatonReach, so stepping back in time avoids it;
//   2–12 m:     pistol, 10 damage. Hit chance falls with distance (70 % close → 30 % at 12 m) and is
//               lower again if the player is running. Every shot is a loud noise (25 m) other guards hear.
// Fairness: the guard first aims for AimTime, so the player has a moment to react. The next-attack time
// is kept when the guard leaves and re-enters this state, so flickering line of sight
// (Attack → Chase → Attack) cannot make it fire faster than its cooldown.
// The numbers above are those of Normal: the difficulty in force multiplies damage, hit chance and AimTime.
// GuardWeapon shows all of this (weapon in the hand, animation, shot); the rules are only here.
// Leaves when: the player is out of sight or beyond pistol range → Chase. A blow that has not landed yet is lost.
using Axiom.Core.Events;
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class GuardAttackState : GuardState
    {
        private float nextAttackTime;
        private bool isSwinging;
        private float blowLandsAt;

        public GuardAttackState(GuardBrain brain) : base(brain) { }

        public override string Name => "Attack";

        public override void Enter()
        {
            Move.Stop();
            isSwinging = false;
            // Aim first, but never shorten a cooldown that is still running from an earlier attack.
            nextAttackTime = Mathf.Max(nextAttackTime, Time.time + Profile.aimTime * Profile.Difficulty.aimTime);
        }

        public override void Exit() => isSwinging = false;

        public override void Tick(float deltaTime)
        {
            Vector3 targetPosition = brain.Target.Position;
            Move.FaceTowards(targetPosition, deltaTime);
            float distance = Vector3.Distance(Transform.position, targetPosition);

            if (isSwinging)
            {
                if (Time.time >= blowLandsAt) LandBlow(distance);
                return;
            }
            if (Time.time < nextAttackTime - Profile.weaponSwapTime) return; // still recovering from the last attack

            bool close = distance <= Profile.batonRange;
            if (brain.Weapon.Hold(close ? GuardWeapon.Held.Baton : GuardWeapon.Held.Pistol))
                nextAttackTime = Mathf.Max(nextAttackTime, Time.time + Profile.weaponSwapTime);
            if (Time.time < nextAttackTime) return;

            if (close) StartSwing();
            else FirePistol(distance);
        }

        private void StartSwing()
        {
            nextAttackTime = Time.time + Profile.batonCooldown;
            isSwinging = true;
            blowLandsAt = Time.time + Profile.batonHitDelay;
            brain.Weapon.Swing();
            brain.Bark("guard.attack");
        }

        private void LandBlow(float distance)
        {
            isSwinging = false;
            bool hit = distance <= Profile.batonReach;
            if (hit) brain.Target.Damageable.TakeDamage(Profile.batonDamage * Profile.Difficulty.guardDamage, Transform.position);
            brain.Log($"baton {(hit ? "hit" : "miss")} at {distance:0.0} m");
        }

        private void FirePistol(float distance)
        {
            nextAttackTime = Time.time + Profile.pistolCooldown;
            brain.EmitNoise(NoiseType.Gunshot, Profile.gunshotNoiseRadius);

            float accuracy = PistolAccuracy(distance);
            bool hit = Random.value <= accuracy;
            brain.Weapon.Fire(hit);
            if (hit) brain.Target.Damageable.TakeDamage(Profile.pistolDamage * Profile.Difficulty.guardDamage, Transform.position);
            brain.Log($"pistol {(hit ? "hit" : "miss")} at {distance:0.0} m (chance {accuracy:P0})");
        }

        // 0 at baton range, 1 at pistol range → blend between the close and far accuracy.
        private float PistolAccuracy(float distance)
        {
            float t = Mathf.InverseLerp(Profile.batonRange, Profile.pistolRange, distance);
            float accuracy = Mathf.Lerp(Profile.pistolAccuracy, Profile.pistolAccuracyAtMaxRange, t);
            if (brain.Target.Speed > Profile.fastTargetSpeed) accuracy *= Profile.movingTargetAccuracy;
            return Mathf.Clamp01(accuracy * Profile.Difficulty.pistolAccuracy);
        }
    }
}
