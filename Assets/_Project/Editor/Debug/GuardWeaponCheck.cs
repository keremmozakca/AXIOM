// GUARD WEAPON CHECK — makes one guard of every look attack the player and logs "[CHECK]" lines.
// Press Play in Academy, wait for the first objective, then run AXIOM/Debug/Check Guard Weapons. For each guard:
//   calm: weapons on the belt; 5 m away: he draws, aims (angle between barrel and player) and fires; 1.4 m away: the baton's
//   blow comes BatonHitDelay after the swing, not at once; stepping back during the swing avoids it; calm again: put away.
// Pictures of every moment go to Screenshots/LevelShots (29_...). The other guards are switched off meanwhile.
// Editor-only. Stop Play afterwards: the check skips objectives.
using System.Linq;
using System.Reflection;
using Axiom.AI.Guard;
using Axiom.Core.Events;
using Axiom.Core.Objectives;
using Axiom.Player;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class GuardWeaponCheck
    {
        private static readonly string[] OneOfEach = { "Guard_Library_Hall", "Guard_Courtyard_A", "Guard_GrandCorridor", GuardCast.MeetingOfficerName };

        private static PlayerHealth health;
        private static float lostHealth;
        private static ShotEvent lastShot;
        private static int shots;

        [MenuItem("AXIOM/Debug/Check Guard Weapons")]
        private static async void Run()
        {
            Application.runInBackground = true;
            var objectives = Object.FindFirstObjectByType<ObjectiveManager>();
            objectives.Complete(objectives.Current); // the book
            await Awaitable.WaitForSecondsAsync(0.5f);
            objectives.Complete(objectives.Current); // the mask
            await Awaitable.WaitForSecondsAsync(4f);

            health = Object.FindFirstObjectByType<PlayerHealth>();
            var channel = AssetDatabase.LoadAssetAtPath<ShotEventChannel>(GuardArmory.ShotChannelPath);
            health.HealthChanged += OnHealth;
            channel.Raised += OnShot;
            GuardBrain[] all = Object.FindObjectsByType<GuardBrain>(FindObjectsSortMode.None);
            foreach (GuardBrain g in all) g.enabled = false;
            foreach (string name in OneOfEach)
            {
                GuardBrain guard = all.First(g => g.name == name);
                guard.enabled = true;
                await Check(guard);
                guard.enabled = false;
            }
            health.HealthChanged -= OnHealth;
            channel.Raised -= OnShot;
            Application.runInBackground = false; // the project's setting
            Debug.Log("[CHECK] end of report");
        }

        private static void OnHealth(float current, float max) => lostHealth = Mathf.Max(lostHealth, max - current);

        private static void OnShot(ShotEvent shot)
        {
            lastShot = shot;
            shots++;
        }

        private static async Awaitable Check(GuardBrain guard)
        {
            GuardWeapon weapon = guard.Weapon;
            Transform body = guard.transform;
            string who = guard.name;
            Photo(who, "Calm", body);
            Report($"{who} is calm with empty hands", weapon.InHand == GuardWeapon.Held.Nothing, $"({guard.CurrentStateName})");

            // 5 m in front of him, in the open.
            Vector3 way = FreeWay(guard);
            body.rotation = Quaternion.LookRotation(Flat(way)); // he looks where the player will stand
            DebugTeleportMenu.Teleport(body.position + way * 5f + Vector3.up * 0.05f, 0f);
            guard.Suspicion.SetFull();
            Refill();
            shots = 0;
            float waited = await Until(() => shots > 0, 8f);
            Vector3 toChest = guard.Target.Chest - weapon.Muzzle.position;
            Report($"{who} aims and fires", shots > 0 && Vector3.Angle(weapon.Muzzle.forward, toChest) < 12f,
                $"(after {waited:0.0} s, {guard.CurrentStateName}, barrel {Vector3.Angle(weapon.Muzzle.forward, toChest):0} degrees off, " +
                $"yaw {Vector3.SignedAngle(Flat(toChest), Flat(weapon.Muzzle.forward), Vector3.up):0}, shot ended {Vector3.Distance(lastShot.End, guard.Target.Chest):0.0} m from the chest, surface {lastShot.HitSurface})");
            Time.timeScale = 0.1f; // the flash lasts a few hundredths of a second
            await Awaitable.WaitForSecondsAsync(0.025f);
            Photo(who, "Shot", body);
            Time.timeScale = 1f;
            await Awaitable.WaitForSecondsAsync(0.9f);
            Photo(who, "Aim", body);

            // Close: the baton. The blow must come after the swing has started.
            DebugTeleportMenu.Teleport(body.position + Flat(way) * 1.4f + Vector3.up * 0.05f, 0f);
            await Until(() => weapon.InHand == GuardWeapon.Held.Baton, 4f);
            Refill();
            await Until(() => Swinging(guard), 3f);
            float delay = await Until(() => lostHealth > 0f, 2f);
            Photo(who, "Blow", body);
            Report($"{who} strikes with the baton", lostHealth >= 19f && delay > 0.25f && delay < 0.6f, $"({lostHealth:0} damage {delay:0.00} s after the swing began)");

            // The next swing: one step back in time.
            Refill();
            await Until(() => Swinging(guard), 3f);
            DebugTeleportMenu.Teleport(body.position + Flat(way) * 3f + Vector3.up * 0.05f, 0f);
            await Awaitable.WaitForSecondsAsync(0.55f);
            Report($"{who} misses when the player steps back", lostHealth <= 0f, $"({lostHealth:0} damage)");

            // Out of sight: he searches, then goes back to work with empty hands.
            DebugTeleportMenu.Teleport(new Vector3(8f, 0.05f, -5f), 0f); // the dormitory
            Time.timeScale = 4f;
            await Until(() => guard.IsSearching, 12f);
            await Awaitable.WaitForSecondsAsync(1.5f);
            Photo(who, "Search", body);
            await Until(() => guard.IsCalm, 40f);
            await Awaitable.WaitForSecondsAsync(1f);
            Time.timeScale = 1f;
            Report($"{who} puts the weapon away", guard.IsCalm && weapon.InHand == GuardWeapon.Held.Nothing, $"({guard.CurrentStateName}, {weapon.InHand})");
        }

        private static readonly FieldInfo AttackField = typeof(GuardBrain).GetField("attack", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo SwingField = typeof(GuardAttackState).GetField("isSwinging", BindingFlags.Instance | BindingFlags.NonPublic);

        private static bool Swinging(GuardBrain guard) => (bool)SwingField.GetValue(AttackField.GetValue(guard));

        private static void Refill()
        {
            typeof(PlayerHealth).GetProperty("Current").SetValue(health, 100f);
            lostHealth = 0f;
        }

        // The direction with the longest free view, tried every 30 degrees.
        private static Vector3 FreeWay(GuardBrain guard)
        {
            float best = Enumerable.Range(0, 12).Select(i => i * 30f).OrderByDescending(yaw => guard.Vision.FreeDistance(yaw)).First();
            return Quaternion.Euler(0f, best, 0f) * Vector3.forward;
        }

        private static async Awaitable<float> Until(System.Func<bool> condition, float longest)
        {
            float t = 0f;
            for (; t < longest && !condition(); t += Time.deltaTime) await Awaitable.NextFrameAsync();
            return t;
        }

        private static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z).normalized;

        // From his right front and from his left.
        private static void Photo(string who, string moment, Transform body)
        {
            Vector3 chest = body.position + Vector3.up * 1.15f;
            LevelShotsTool.Capture(
                ($"29_{who}_{moment}_Front", chest + (body.forward * 1.3f + body.right * 1.7f).normalized * 2.3f + Vector3.up * 0.3f, chest + body.forward * 0.2f),
                ($"29_{who}_{moment}_Hip_Back", chest + (body.right - body.forward * 0.8f).normalized * 1.7f, chest + Vector3.down * 0.15f),
                ($"29_{who}_{moment}_Side_Front", chest - body.right * 2.3f + body.forward * 0.4f + Vector3.up * 0.2f, chest + body.forward * 0.2f));
        }

        private static void Report(string what, bool ok, string details) => Debug.Log($"[CHECK] {what}: {(ok ? "ok" : "FAILED")} {details}");

        [MenuItem("AXIOM/Debug/Check Guard Weapons", true)]
        private static bool OnlyInPlayMode() => Application.isPlaying;
    }
}
