// GUARD DUTY CHECK — watches the fifteen guards at their daily work and tests how they act together; logs "[CHECK]" lines.
// Press Play in Academy, wait for the first objective, then run one of:
//   AXIOM/Debug/Watch Guards for 3 Minutes : nobody is about. For every guard: how long he looked at a wall closer than 1.5 m
//        in one go, how long he walked without getting anywhere, how far he moved. Runs at triple speed (one minute).
//   AXIOM/Debug/Check Guard Teamwork       : a noise in the Courtyard is answered by two guards, the third only listens;
//        two searching guards take different points; coming upright into the meeting room turns the officer round,
//        coming in crouched does not; a guard at a post does not leave it for a radio call from far away.
// Editor-only. Stop Play afterwards: the teamwork check skips objectives.
using System.Linq;
using System.Reflection;
using Axiom.AI.Civilian;
using Axiom.AI.Guard;
using Axiom.Core;
using Axiom.Core.Events;
using Axiom.Core.Objectives;
using Axiom.Player;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class GuardDutyCheck
    {
        private const float WatchSeconds = 180f, Speed = 3f;
        private const float WallDistance = 1.5f, WallSeconds = 2f; // the rule: no wall closer than this for longer than this
        private const float StuckSeconds = 5f;
        private static readonly Vector3 OutOfTheWay = new Vector3(-5.5f, -0.95f, 11.2f); // a seat in the Amphitheatre

        private class Record
        {
            public GuardBrain Guard;
            public Vector3 Start, LastProgress;
            public float Wall, WorstWall, Still, WorstStill, Farthest, Standing;
            public Vector3 WorstPlace;
            public float WorstYaw;
        }

        [MenuItem("AXIOM/Debug/Watch Guards for 3 Minutes")]
        private static async void Watch()
        {
            Application.runInBackground = true; // the game goes on while another window has the focus
            DebugTeleportMenu.Teleport(OutOfTheWay, 180f);
            await Awaitable.WaitForSecondsAsync(2f);
            Record[] records = Guards().Select(g => new Record { Guard = g, Start = g.transform.position, LastProgress = g.transform.position }).ToArray();
            Time.timeScale = Speed;
            for (float t = 0f; t < WatchSeconds; t += Time.deltaTime)
            {
                foreach (Record r in records) Observe(r, Time.deltaTime);
                await Awaitable.NextFrameAsync();
            }
            Time.timeScale = 1f;
            foreach (Record r in records.OrderBy(r => r.Guard.name))
                Report(r.Guard.name, r.WorstWall <= WallSeconds && r.WorstStill <= StuckSeconds,
                    $"(wall {r.WorstWall:0.0} s at {r.WorstPlace} yaw {r.WorstYaw:0}, stuck {r.WorstStill:0.0} s, moved up to {r.Farthest:0.0} m, " +
                    $"stood {r.Standing / WatchSeconds:P0}, now {r.Guard.CurrentStateName})");
            Application.runInBackground = false; // the project's setting
            Debug.Log("[CHECK] end of report");
        }

        private static void Observe(Record r, float dt)
        {
            Vector3 position = r.Guard.transform.position;
            bool walking = r.Guard.Agent.velocity.sqrMagnitude > 0.04f;
            r.Farthest = Mathf.Max(r.Farthest, Vector3.Distance(position, r.Start));
            if (!walking) r.Standing += dt;

            // Looking at a wall: standing, with less than WallDistance of free view in front of his eyes.
            r.Wall = !walking && r.Guard.Vision.FreeDistance(r.Guard.transform.eulerAngles.y) < WallDistance ? r.Wall + dt : 0f;
            if (r.Wall > r.WorstWall)
            {
                r.WorstWall = r.Wall;
                r.WorstPlace = position;
                r.WorstYaw = r.Guard.transform.eulerAngles.y;
            }

            // Stuck: he wants to be somewhere else but has not moved half a metre.
            bool wantsToWalk = !r.Guard.Agent.isStopped && r.Guard.Agent.remainingDistance > 0.6f;
            if (!wantsToWalk || Vector3.Distance(position, r.LastProgress) > 0.5f)
            {
                r.LastProgress = position;
                r.Still = 0f;
            }
            else r.Still += dt;
            r.WorstStill = Mathf.Max(r.WorstStill, r.Still);
        }

        [MenuItem("AXIOM/Debug/Check Guard Teamwork")]
        private static async void Teamwork()
        {
            Application.runInBackground = true;
            DebugTeleportMenu.Teleport(OutOfTheWay, 180f);
            var objectives = Object.FindFirstObjectByType<ObjectiveManager>();
            objectives.Complete(objectives.Current); // the book
            await Awaitable.WaitForSecondsAsync(0.5f);
            objectives.Complete(objectives.Current); // the mask
            await Awaitable.WaitForSecondsAsync(4f);

            await CheckNoise();
            await CheckRoomEntry(true);  // first the quiet way in: afterwards the officer is alarmed
            await CheckRoomEntry(false);
            await CheckRadio();
            Application.runInBackground = false; // the project's setting
            Debug.Log("[CHECK] end of report");
        }

        private static async Awaitable CheckNoise()
        {
            GuardBrain[] yard = { Guard("Guard_Courtyard_A"), Guard("Guard_Courtyard_B"), Guard("Guard_Courtyard_Tower") };
            var channel = AssetDatabase.LoadAssetAtPath<NoiseEventChannel>("Assets/_Project/Data/Events/NoiseChannel.asset");
            var noise = new NoiseEvent(new Vector3(2f, 0f, 42f), 30f, NoiseType.Resonator, null);
            int heard = yard.Count(g => g.Hears(noise));
            channel.Raise(noise);
            await Awaitable.WaitForSecondsAsync(0.3f);
            int went = yard.Count(g => g.CurrentStateName == "Investigate"), listened = yard.Count(g => g.CurrentStateName == "Listen");
            Report("a noise is answered by two", heard == 3 && went == 2 && listened == 1, $"(heard {heard}, went {went}, listened {listened})");

            // Both arrive, then search: their points must stay apart.
            float closest = float.MaxValue, together = 0f;
            GuardBrain[] pair = yard.Where(g => g.CurrentStateName == "Investigate").ToArray();
            for (float t = 0f; t < 40f && pair.Length == 2; t += Time.deltaTime)
            {
                if (pair.All(g => g.IsSearching))
                {
                    together += Time.deltaTime;
                    closest = Mathf.Min(closest, Vector3.Distance(pair[0].Agent.destination, pair[1].Agent.destination));
                }
                await Awaitable.NextFrameAsync();
            }
            Report("two searchers take different points", together > 1f && closest >= 2f, $"(together {together:0.0} s, closest points {closest:0.0} m)");
        }

        // Courtyard_B calls from the Library gate: A comes, the guard at the winch (24 m away) stays at his post.
        private static async Awaitable CheckRadio()
        {
            GuardBrain patrol = Guard("Guard_Courtyard_A"), post = Guard("Guard_Courtyard_Tower"), caller = Guard("Guard_Courtyard_B");
            for (float t = 0f; t < 20f && !(patrol.IsCalm && post.IsCalm); t += Time.deltaTime) await Awaitable.NextFrameAsync();
            // The radio reaches 25 m and both walk their rounds: wait until A is near enough to hear it.
            float Apart() => Vector3.Distance(patrol.transform.position, caller.transform.position);
            float atFirst = Apart();
            for (float t = 0f; t < 45f && Apart() > 22f; t += Time.deltaTime) await Awaitable.NextFrameAsync();
            float apart = Apart();
            Vector3 before = post.transform.position;
            caller.BroadcastAlert(new Vector3(0f, 0f, 52f));
            await Awaitable.WaitForSecondsAsync(0.3f);
            string details = $"({apart:0.0} m from the caller, at first {atFirst:0.0} m; patrol {patrol.CurrentStateName}, post {post.CurrentStateName}";
            bool ok = patrol.CurrentStateName == "Investigate" && post.CurrentStateName == "Listen";
            await Awaitable.WaitForSecondsAsync(6f);
            Report("a post is held on a far radio call", ok && post.CurrentStateName == "Post", $"{details}, then {post.CurrentStateName}, " +
                $"moved {Vector3.Distance(before, post.transform.position):0.0} m)");
        }

        private static async Awaitable CheckRoomEntry(bool crouched)
        {
            GuardBrain officer = Guard(GuardCast.MeetingOfficerName);
            CivilianBrain hale = Object.FindObjectsByType<CivilianBrain>(FindObjectsSortMode.None).First(c => c.name == "Prof_Hale");
            var stance = Object.FindFirstObjectByType<PlayerStance>();
            FieldInfo crouch = typeof(PlayerStance).GetField("wantsToCrouch", BindingFlags.Instance | BindingFlags.NonPublic);
            crouch.SetValue(stance, crouched);
            Vector3 door = MainBlockBuilder.MeetingDoor;
            DebugTeleportMenu.Teleport(door + new Vector3(-0.3f, 0.05f, 0f), 90f);
            await Awaitable.WaitForSecondsAsync(0.4f);
            string before = officer.CurrentStateName, professorBefore = hale.CurrentStateName;
            DebugTeleportMenu.Teleport(door + new Vector3(0.45f, 0.05f, 0f), 90f); // his front is in the box now
            await Awaitable.WaitForSecondsAsync(0.15f);
            string after = officer.CurrentStateName, professorAfter = hale.CurrentStateName;
            float suspicion = officer.Suspicion.Value;
            if (!crouched) DebugTeleportMenu.Teleport(door + new Vector3(1.3f, 0.05f, 0f), 90f); // one step on, into the light
            float chasedAfter = -1f;
            for (float t = 0.15f; t < 4f && chasedAfter < 0f && !crouched; t += Time.deltaTime)
            {
                if (officer.IsInCombat) chasedAfter = t;
                await Awaitable.NextFrameAsync();
            }
            Vector3 toDoor = door - officer.transform.position;
            float off = Vector3.Angle(officer.transform.forward, new Vector3(toDoor.x, 0f, toDoor.z));
            string details = $"(officer {before} -> {after}, suspicion {suspicion:0.00}, Hale {professorBefore} -> {professorAfter}, " +
                             $"chase after {chasedAfter:0.0} s, {off:0} degrees off the door)";
            if (crouched) Report("crouched entry is quiet", after == before && suspicion < 0.3f, details);
            else Report("upright entry is noticed", after == "Suspicious" && professorAfter != professorBefore && chasedAfter > 0.5f, details);
            DebugTeleportMenu.Teleport(OutOfTheWay, 180f);
            crouch.SetValue(stance, false);
        }

        private static GuardBrain[] Guards() => Object.FindObjectsByType<GuardBrain>(FindObjectsSortMode.None);

        private static GuardBrain Guard(string name) => Guards().First(g => g.name == name);

        private static void Report(string what, bool ok, string details) => Debug.Log($"[CHECK] {what}: {(ok ? "ok" : "FAILED")} {details}");

        [MenuItem("AXIOM/Debug/Watch Guards for 3 Minutes", true)]
        [MenuItem("AXIOM/Debug/Check Guard Teamwork", true)]
        private static bool OnlyInPlayMode() => Application.isPlaying;
    }
}
