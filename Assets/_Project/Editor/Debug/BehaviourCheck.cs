// BEHAVIOUR CHECK — tests four rules of the game in Play mode, in about a minute, and logs "[CHECK]" lines.
// Menu: AXIOM/Debug/Check NPC Behaviour. Press Play in Academy, wait for the first objective, then run it.
//   1. Pause   : pausing and resuming during the prologue or the mask moment must not give the controls back early.
//   2. Search  : a guard who only heard a noise searches around that noise.
//   3. Cowering: a professor who cowers from AXIOM keeps cowering until he is far away, then runs.
//   4. Senses  : a lantern lights the way until its bearer falls; a guard feels the player beside him, not behind him.
// Stop Play afterwards: the objectives were skipped. Editor-only.
using System.Reflection;
using Axiom.AI.Civilian;
using Axiom.AI.Guard;
using Axiom.Core;
using Axiom.Core.Events;
using Axiom.Core.Objectives;
using Axiom.Player;
using Axiom.Story;
using Axiom.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Playables;

namespace Axiom.EditorTools
{
    public static class BehaviourCheck
    {
        private const string NoiseChannelPath = "Assets/_Project/Data/Events/NoiseChannel.asset";
        private const float NoiseDistance = 7f, SearchSeconds = 30f;

        [MenuItem("AXIOM/Debug/Check NPC Behaviour")]
        private static async void Run()
        {
            Application.runInBackground = true; // the game goes on while another window has the focus
            var prologue = Object.FindFirstObjectByType<PrologueDirector>();
            if (prologue != null && prologue.IsPlaying)
            {
                if (prologue.IsFilm)
                {
                    await CheckPause("the opening film", () => prologue.IsFilm);
                    GameObject.Find("Opening/Director").GetComponent<PlayableDirector>().Stop(); // goes on with the lecture
                }
                await CheckPause("the prologue", () => prologue.IsPlaying);
                var director = prologue.GetComponentInChildren<PlayableDirector>();
                director.time = director.duration;
                director.Evaluate();
                director.Stop();
                Report("controls back after the prologue", Input().enabled, "");
            }
            else Debug.LogWarning("[CHECK] prologue not playing: its pause was not tested");

            var objectives = Object.FindFirstObjectByType<ObjectiveManager>();
            objectives.Complete(objectives.Current); // the book
            await Awaitable.WaitForSecondsAsync(0.5f);
            objectives.Complete(objectives.Current); // the mask
            await Awaitable.WaitForSecondsAsync(0.3f);
            await CheckPause("the mask moment", () => true);
            await Awaitable.WaitForSecondsAsync(3f);
            Report("controls back after the mask moment", Input().enabled, "");

            await CheckCowering();
            await CheckSearch("Guard_Courtyard_B", "Guard_Library_Hall", "Guard_Lab_West");
            await CheckSenses();
            Application.runInBackground = false; // the project's setting
            Debug.Log("[CHECK] end of report");
        }

        private static PlayerInputReader Input() => Object.FindFirstObjectByType<PlayerInputReader>();

        private static void Report(string what, bool ok, string details) =>
            Debug.Log($"[CHECK] {what}: {(ok ? "ok" : "FAILED")} {details}");

        // ---------- 1. Pause ----------

        private static async Awaitable CheckPause(string scene, System.Func<bool> stillPlaying)
        {
            var state = Object.FindFirstObjectByType<GameStateManager>();
            bool lockedBefore = !Input().enabled;
            typeof(GameStateManager).GetMethod("SetState", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(state, new object[] { GameState.Paused });
            float until = Time.realtimeSinceStartup + 0.5f;
            while (Time.realtimeSinceStartup < until) await Awaitable.NextFrameAsync();
            state.Resume();
            await Awaitable.NextFrameAsync();
            Report($"pause during {scene}", lockedBefore && stillPlaying() && !Input().enabled, $"(locked before {lockedBefore}, after {!Input().enabled})");
        }

        // ---------- 2. Search ----------

        private static async Awaitable CheckSearch(params string[] names)
        {
            DebugTeleportMenu.Teleport(new Vector3(-5.5f, -0.95f, 11.2f), 180f); // out of everybody's way
            var noiseChannel = AssetDatabase.LoadAssetAtPath<NoiseEventChannel>(NoiseChannelPath);
            var guards = new GuardBrain[names.Length];
            var noises = new Vector3[names.Length];
            var farthest = new float[names.Length];
            var searched = new float[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                guards[i] = System.Array.Find(Object.FindObjectsByType<GuardBrain>(FindObjectsSortMode.None), g => g.name == names[i]);
                noises[i] = ReachablePointNear(guards[i].transform.position);
                noiseChannel.Raise(new NoiseEvent(noises[i], 12f, NoiseType.Resonator, null));
            }
            for (float t = 0f; t < SearchSeconds; t += Time.deltaTime)
            {
                for (int i = 0; i < guards.Length; i++)
                {
                    if (guards[i].CurrentStateName != "Search") continue;
                    searched[i] += Time.deltaTime;
                    farthest[i] = Mathf.Max(farthest[i], Vector3.Distance(guards[i].Agent.destination, noises[i]));
                }
                await Awaitable.NextFrameAsync();
            }
            for (int i = 0; i < guards.Length; i++)
                Report($"search of {names[i]}", searched[i] > 1f && farthest[i] < guards[i].Profile.searchRadius + 2f,
                    $"({searched[i]:0.0} s, farthest point {farthest[i]:0.0} m from the noise, now {guards[i].CurrentStateName})");
        }

        private static Vector3 ReachablePointNear(Vector3 from)
        {
            var path = new NavMeshPath();
            for (int angle = 0; angle < 360; angle += 20)
            {
                Vector3 wish = from + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * NoiseDistance;
                if (NavMesh.SamplePosition(wish, out NavMeshHit hit, 1f, NavMesh.AllAreas) &&
                    AI.NavPaths.TryWalkingDistance(from, hit.position, path, out float walk) && walk < 12f) return hit.position;
            }
            return from;
        }

        // ---------- 3. Cowering ----------

        private static async Awaitable CheckCowering()
        {
            CivilianBrain vale = System.Array.Find(Object.FindObjectsByType<CivilianBrain>(FindObjectsSortMode.None), c => c.name == "Prof_Vale");
            int changes = 0;
            bool fled = false;
            vale.StateChanged += state => { changes++; fled |= state == "Flee"; };
            DebugTeleportMenu.Teleport(MainBlockBuilder.ValeOfficeDoor + new Vector3(3f, 0.05f, 0f), 90f);
            for (float t = 0f; t < 12f && vale.CurrentStateName != "Cower"; t += Time.deltaTime) await Awaitable.NextFrameAsync();
            Report("professor cowers", vale.CurrentStateName == "Cower", $"(state {vale.CurrentStateName})");

            changes = 0; // 10 m away: between the old release distance (6 m) and the new one (18 m)
            DebugTeleportMenu.Teleport(new Vector3(vale.transform.position.x - 9.5f, 0.05f, 8f), 270f);
            await Awaitable.WaitForSecondsAsync(5f);
            Report("still cowering at 10 m", vale.CurrentStateName == "Cower" && changes == 0,
                $"(player {vale.DistanceToPlayer:0.0} m away, {changes} state changes in 5 s)");

            DebugTeleportMenu.Teleport(new Vector3(-5.5f, -0.95f, 11.2f), 180f);
            await Awaitable.WaitForSecondsAsync(1f);
            Report("runs once he is far away", fled, $"(player {vale.DistanceToPlayer:0.0} m away, state {vale.CurrentStateName})");
        }

        // ---------- 4. Senses ----------

        private static async Awaitable CheckSenses()
        {
            GuardBrain bearer = Object.FindFirstObjectByType<HangingLantern>().GetComponentInParent<GuardBrain>();
            Vector3 ahead = bearer.transform.position + bearer.transform.forward * 2f + Vector3.up;
            float before = LightZone.LevelAt(ahead);
            bearer.Stun(3f);
            await Awaitable.WaitForSecondsAsync(0.3f);
            float after = LightZone.LevelAt(ahead);
            Report($"lantern of {bearer.name}", before > 0.9f && after < before, $"(light 2 m ahead {before:0.0}, after he fell {after:0.0})");

            // The vision alone, with the brain off: 1.4 m beside him and 1.2 m behind him.
            GuardBrain guard = System.Array.Find(Object.FindObjectsByType<GuardBrain>(FindObjectsSortMode.None), g => g.name == "Guard_Courtyard_A");
            guard.enabled = false;
            guard.Agent.isStopped = true;
            await Awaitable.WaitForSecondsAsync(1f); // until he stands still
            Transform t = guard.transform;
            Report("guard feels the player beside him", await VisibilityAt(guard, t.right * 1.4f) > 0f, $"(visibility {guard.Vision.Visibility:0.00})");
            Report("guard is blind behind him", await VisibilityAt(guard, -t.forward * 1.2f) <= 0f, $"(visibility {guard.Vision.Visibility:0.00})");
        }

        private static async Awaitable<float> VisibilityAt(GuardBrain guard, Vector3 offset)
        {
            DebugTeleportMenu.Teleport(guard.transform.position + offset + Vector3.up * 0.05f, 0f);
            await Awaitable.WaitForSecondsAsync(0.2f);
            guard.Vision.Sense();
            return guard.Vision.Visibility;
        }

        [MenuItem("AXIOM/Debug/Check NPC Behaviour", true)]
        private static bool OnlyInPlayMode() => Application.isPlaying;
    }
}
