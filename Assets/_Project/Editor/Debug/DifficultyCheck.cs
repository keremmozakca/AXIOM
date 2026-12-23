// DIFFICULTY CHECK — measures what each level really changes and logs "[CHECK]" lines. Menu: AXIOM/Debug/Check Difficulty.
// Press Play in Academy, wait for the first objective, then run it. For Easy, Normal and Hard, with one library guard:
//   seconds until he recognises the player from 6 m; seconds he aims before the first shot; damage of a bullet and of the
//   baton; the hit chance he logs; how long he lies after a real Volta trap; whether the hints are on the screen;
//   the charges on the belt after a restart from the dormitory checkpoint.
// Expected = the value of Normal's profile times the level's multiplier. The player's saved choice is put back at the end.
// Editor-only. Stop Play afterwards.
using System.Linq;
using System.Text.RegularExpressions;
using Axiom.AI.Guard;
using Axiom.Core;
using Axiom.Core.Objectives;
using Axiom.Gadgets;
using Axiom.UI;
using Axiom.World;
using UnityEditor;
using UnityEngine;
using static Axiom.EditorTools.PlayCheck;

namespace Axiom.EditorTools
{
    public static class DifficultyCheck
    {
        private const string GuardName = "Guard_Library_Hall";
        private static readonly Vector3 GuardSpot = new Vector3(0f, 0.05f, 74f);
        private static readonly Vector3 Dormitory = new Vector3(8f, 0.05f, -5f);

        private static float lost;
        private static float loggedChance;
        private static int shots;

        [MenuItem("AXIOM/Debug/Check Difficulty")]
        private static async void Run()
        {
            Application.runInBackground = true;
            DifficultySettings settings = DifficultyDebugMenu.Settings;
            int chosen = settings.SelectedIndex;
            var check = new PlayCheck();
            try
            {
                await check.Begin();
                GuardBrain guard = check.Only(GuardName);
                check.Health.HealthChanged += OnHealth;
                Application.logMessageReceived += OnLog;
                for (int level = 0; level < settings.Count; level++)
                {
                    settings.Select(level);
                    settings.Apply();
                    await Recognition(check, guard, settings.Active);
                    await Fight(check, guard, settings.Active);
                    await Volta(guard, settings.Active);
                    await Hints(check, settings.Active);
                }
                check.Health.HealthChanged -= OnHealth;
                Application.logMessageReceived -= OnLog;
                Checkpoint dormitory = Object.FindObjectsByType<Checkpoint>(FindObjectsSortMode.None).First(c => c.Id == "dorm");
                DebugTeleportMenu.Teleport(dormitory.SpawnPoint.position, 90f);
                await Seconds(0.5f);
                for (int level = 0; level < settings.Count; level++) await Restart(settings, level);
            }
            finally
            {
                Application.logMessageReceived -= OnLog;
                settings.Select(chosen);
                check.Dispose();
                Application.runInBackground = false; // the project's setting
            }
        }

        private static void OnHealth(float current, float max) => lost = Mathf.Max(lost, max - current);

        // "pistol hit at 5.0 m (chance 49%)" (or "%49", as Turkish Windows writes it), written by GuardAttackState with "Log Transitions" on.
        private static void OnLog(string message, string stack, LogType type)
        {
            Match match = Regex.Match(message, @"pistol \w+ at [\d.,]+ m \(chance %?(\d+)");
            if (!match.Success) return;
            shots++;
            loggedChance = int.Parse(match.Groups[1].Value) / 100f;
        }

        private static async Awaitable Recognition(PlayCheck check, GuardBrain guard, DifficultyProfile level)
        {
            Put(guard);
            guard.enabled = false;
            DebugTeleportMenu.Teleport(guard.transform.position + guard.transform.forward * 6f, 180f);
            await Seconds(0.5f);
            guard.Suspicion.Clear();
            float visibility = 0f, seconds = 0f;
            int frames = 0;
            while (guard.Suspicion.Value < 1f && seconds < 15f)
            {
                await Awaitable.NextFrameAsync();
                guard.Vision.Sense();
                guard.Suspicion.Tick(guard.Vision.Visibility, Time.deltaTime);
                seconds += Time.deltaTime;
                visibility += guard.Vision.Visibility;
                frames++;
            }
            float expected = 1f / (guard.Profile.suspicionFillRate * level.suspicionFill * (visibility / frames));
            Report($"{level.displayName}: recognised from 6 m", Mathf.Abs(seconds - expected) < 0.15f, $"({seconds:0.00} s, expected {expected:0.00} s)");
        }

        private static async Awaitable Fight(PlayCheck check, GuardBrain guard, DifficultyProfile level)
        {
            GuardProfile profile = guard.Profile;
            var log = new SerializedObject(guard);
            log.FindProperty("logTransitions").boolValue = true;
            log.ApplyModifiedPropertiesWithoutUndo();
            guard.enabled = true;
            guard.Suspicion.SetFull();
            await Until(() => guard.CurrentStateName == "Attack", 5f);
            shots = 0;
            float aimed = await Until(() => shots > 0, 5f);
            Report($"{level.displayName}: aims before the first shot", Mathf.Abs(aimed - profile.aimTime * level.aimTime) < 0.15f,
                $"({aimed:0.00} s, expected {profile.aimTime * level.aimTime:0.00} s)");

            // Until a bullet hits; only the first hit after healing counts.
            float bullet = await FirstHit(check, 20f);
            Report($"{level.displayName}: a bullet", Mathf.Abs(bullet - profile.pistolDamage * level.guardDamage) < 0.1f,
                $"({bullet:0.0} damage, hit chance {loggedChance:P0} from {Vector3.Distance(guard.transform.position, check.Player.position):0.0} m)");

            DebugTeleportMenu.Teleport(guard.transform.position + guard.transform.forward * 1.4f, 180f);
            await Until(() => guard.Weapon.InHand == GuardWeapon.Held.Baton, 4f);
            float blow = await FirstHit(check, 5f);
            Report($"{level.displayName}: the baton", Mathf.Abs(blow - profile.batonDamage * level.guardDamage) < 0.1f, $"({blow:0.0} damage)");
            check.Heal();
        }

        private static async Awaitable<float> FirstHit(PlayCheck check, float longest)
        {
            check.Heal();
            lost = 0f;
            await Until(() => lost > 0f, longest);
            return lost;
        }

        private static async Awaitable Volta(GuardBrain guard, DifficultyProfile level)
        {
            DebugTeleportMenu.Teleport(Dormitory, 0f);
            VoltaTrap trap = Object.FindObjectsByType<VoltaTrap>(FindObjectsInactive.Include, FindObjectsSortMode.None).First(t => t.IsAvailable);
            trap.Place(guard.transform.position, Quaternion.identity);
            await Until(() => guard.IsStunned, 5f);
            float lies = await Until(() => !guard.IsStunned, 15f);
            float expected = 7f * level.voltaDuration;
            Report($"{level.displayName}: lies after a Volta trap", Mathf.Abs(lies - expected) < 0.3f, $"({lies:0.0} s, expected {expected:0.0} s)");
        }

        // The selected gadget is new to the player on Easy and Normal (nothing has been used in this check). On Hard the
        // objective text must be gone 10 s after the level was applied; recognition, fight and trap took longer than that.
        private static async Awaitable Hints(PlayCheck check, DifficultyProfile level)
        {
            var hint = Object.FindFirstObjectByType<GadgetHintView>().GetComponent<CanvasGroup>();
            var objective = Object.FindFirstObjectByType<ObjectiveTextView>().GetComponent<CanvasGroup>();
            check.Belt.SelectNext();
            await Seconds(0.5f);
            check.Belt.SelectPrevious();
            await Seconds(0.5f);
            bool early = hint.alpha > 0.9f;
            Time.timeScale = 3f;
            await Seconds(13.5f); // Normal: 12 s and gone
            Time.timeScale = 1f;
            bool late = hint.alpha > 0.9f;
            bool ok = level.hints switch { HintMode.Always => early && late, HintMode.UntilLearned => early && !late, _ => !early && !late };
            Report($"{level.displayName}: hints ({level.hints})", ok, $"(gadget hint at once {early}, after 14 s {late})");
            Report($"{level.displayName}: objective text", objective.alpha > 0.9f == (level.hints != HintMode.Off), $"(visible: {objective.alpha > 0.9f})");
        }

        // The dormitory checkpoint with the mask on: the restart gives back the start charges and the lens.
        private static async Awaitable Restart(DifficultySettings settings, int level)
        {
            settings.Select(level);
            Object.FindFirstObjectByType<CheckpointManager>().ReloadAtLastCheckpoint();
            await Awaitable.NextFrameAsync();
            await Until(() => Object.FindFirstObjectByType<ObjectiveManager>() != null, 10f);
            await Seconds(0.5f);
            var belt = Object.FindFirstObjectByType<GadgetBelt>();
            var checkpoints = Object.FindFirstObjectByType<CheckpointManager>();
            int[] charges = belt.Gadgets.Select(belt.GetCharges).ToArray();
            int[] expected = { 3, 2, 3 };
            for (int i = 0; i < 3; i++) expected[i] = Mathf.CeilToInt(expected[i] * settings.Level(level).checkpointCharges);
            Report($"{settings.Level(level).displayName}: charges after a restart", settings.Active == settings.Level(level) && charges.SequenceEqual(expected),
                $"({string.Join(" / ", charges)} at {(checkpoints.Current != null ? checkpoints.Current.Id : "the start")}, expected {string.Join(" / ", expected)})");
        }

        private static void Put(GuardBrain guard)
        {
            guard.Agent.Warp(GuardSpot);
            guard.transform.rotation = Quaternion.identity;
        }

        [MenuItem("AXIOM/Debug/Check Difficulty", true)]
        private static bool OnlyInPlayMode() => Application.isPlaying;
    }
}
