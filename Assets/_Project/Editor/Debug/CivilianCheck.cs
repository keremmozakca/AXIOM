// CIVILIAN CHECK — Play mode checks of the civilians (I6, docs/INNOVATION_PLAN.md). Menu: AXIOM/Debug/Check Civilians in the ...
//   1. Meeting room : AXIOM walks in upright: the officer attacks, the professors take cover, the corridor guard comes.
//   2. Flee         : a student hides where AXIOM cannot see him, stays there, and does not start all over again.
//   3. Panic        : who sees him run is frightened too, but does not pass it on.
//   4. Report       : the janitor runs to the guard and points; the guard listens, answers and goes to look.
//   5. Chair        : Prof. Vale gets up, and sits on exactly the same chair again later.
//   6. Alarm        : in a general alarm everybody goes to a safe place, and back to work when it is over.
// Each result is one "[CHECK]" line in the Console; pictures go to Screenshots/LevelShots.
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Axiom.AI;
using Axiom.AI.Civilian;
using Axiom.AI.Guard;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using static Axiom.EditorTools.PlayCheck;
using Object = UnityEngine.Object;

namespace Axiom.EditorTools
{
    public static class CivilianCheck
    {
        private static readonly Vector3 Away = new Vector3(-5.5f, -0.95f, 11.2f); // Lucian's place in the Amphitheatre

        private static CivilianBrain[] people;
        private static readonly Dictionary<CivilianBrain, List<string>> history = new Dictionary<CivilianBrain, List<string>>();

        // Three menu items of about a minute each; every one needs a fresh Play mode run.
        [MenuItem("AXIOM/Debug/Check Civilians in the Main Block")]
        private static async void RunMainBlock()
        {
            using var check = new PlayCheck();
            await Begin(check);
            await Chair(check); // first: the shots in the meeting room frighten her too
            await MeetingRoom(check);
        }

        [MenuItem("AXIOM/Debug/Check Civilians in the Library")]
        private static async void RunLibrary()
        {
            using var check = new PlayCheck();
            await Begin(check);
            await Flee(check);
            await JanitorReport(check);
        }

        [MenuItem("AXIOM/Debug/Check Civilians in the Alarm")]
        private static async void RunAlarm()
        {
            using var check = new PlayCheck();
            await Begin(check);
            await Alarm();
        }

        [MenuItem("AXIOM/Debug/Check Civilians in the Main Block", true)]
        [MenuItem("AXIOM/Debug/Check Civilians in the Library", true)]
        [MenuItem("AXIOM/Debug/Check Civilians in the Alarm", true)]
        private static bool OnlyInPlayMode() => Application.isPlaying;

        private static async Awaitable Begin(PlayCheck check)
        {
            people = Object.FindObjectsByType<CivilianBrain>(FindObjectsSortMode.None);
            history.Clear();
            foreach (CivilianBrain person in people)
            {
                var states = new List<string>();
                history[person] = states;
                person.StateChanged += states.Add;
            }
            await check.Begin();
        }

        private static CivilianBrain Person(string name) => people.First(p => p.name == name);

        private static int Count(CivilianBrain person, string state) => history[person].Count(s => s == state);

        private static string Path(CivilianBrain person) => string.Join(" > ", history[person]);

        // ---------- 1 ----------

        private static async Awaitable MeetingRoom(PlayCheck check)
        {
            CivilianBrain hale = Person("Prof_Hale"), marsh = Person("Prof_Marsh");
            GuardBrain officer = check.Guards.First(g => g.name == GuardCast.MeetingOfficerName);
            GuardBrain corridor = check.Guards.First(g => g.name == "Guard_EastCorridor");
            officer.enabled = corridor.enabled = true;
            history[hale].Clear();
            history[marsh].Clear();
            Vector3 door = MainBlockBuilder.MeetingDoor;
            // He comes from the south, with the corridor guard at the other end of his round.
            await Until(() => corridor.transform.position.z > 8f, 40f);
            DebugTeleportMenu.Teleport(door + new Vector3(-0.3f, 0.05f, 0f), 90f);
            await Seconds(0.4f);
            DebugTeleportMenu.Teleport(door + new Vector3(0.45f, 0.05f, 0f), 90f);
            await Seconds(0.3f);
            DebugTeleportMenu.Teleport(door + new Vector3(1.3f, 0.05f, 0f), 90f);
            float attacked = -1f, came = -1f, covered = -1f;
            bool pictured = false;
            for (float t = 0.3f; t < 25f; t += Time.deltaTime)
            {
                check.Heal(); // he stands there and takes it
                if (attacked < 0f && officer.IsInCombat) attacked = t;
                if (came < 0f && (corridor.IsInCombat || Vector3.Distance(corridor.transform.position, door) < 3f)) came = t;
                if (covered < 0f && hale.IsCowering && marsh.IsCowering) covered = t;
                if (!pictured && covered > 0f && t > covered + 1f)
                {
                    pictured = true;
                    LevelShotsTool.Capture(("31_Meeting", new Vector3(19f, 3.4f, 1.5f), new Vector3(24f, 0.6f, -6f)));
                }
                await Awaitable.NextFrameAsync();
            }
            Report("meeting room: the officer attacks", attacked > 0f, $"(after {attacked:0.0} s)");
            Report("meeting room: the corridor guard comes", came > 0f, $"(after {came:0.0} s, {corridor.CurrentStateName})");
            Report("meeting room: the professors take cover", covered > 0f, $"(after {covered:0.0} s; Hale: {Path(hale)}; Marsh: {Path(marsh)})");
            Report("meeting room: no flee-notice loop", Count(hale, "Notice") <= 1 && Count(marsh, "Notice") <= 1, "(25 s in the room)");
            DebugTeleportMenu.Teleport(Away, 180f);
            officer.enabled = corridor.enabled = false;
        }

        // ---------- 2 and 3 ----------

        private static async Awaitable Flee(PlayCheck check)
        {
            CivilianBrain runner = Person("Student_Library_Desk"), friend = Person("Student_Library_Reading"), third = Person("Student_Library_Shelves");
            await Until(() => runner.CurrentStateName == "Routine", 30f);
            // Runner and friend 4 m apart, the third one 4 m further on: he sees only the friend within 5 m.
            var middle = new Vector3(0f, 0f, 63f);
            runner.GetComponent<NavMeshAgent>().Warp(middle);
            friend.GetComponent<NavMeshAgent>().Warp(middle + Vector3.right * 4f);
            third.GetComponent<NavMeshAgent>().Warp(middle + Vector3.right * 8f);
            friend.enabled = third.enabled = false; // they stand still and look at the first one until he is frightened
            friend.transform.rotation = third.transform.rotation = Quaternion.Euler(0f, 270f, 0f);
            runner.transform.rotation = Quaternion.Euler(0f, 270f, 0f);
            DebugTeleportMenu.Teleport(middle + new Vector3(-5.5f, 0.05f, 0f), 90f);
            foreach (CivilianBrain person in new[] { runner, friend, third }) history[person].Clear();
            runner.Notice(check.Player.position);
            friend.enabled = third.enabled = true;
            await Seconds(0.6f);
            Report("panic spreads to who sees it", friend.CurrentStateName == "Notice", $"(4 m away: {friend.CurrentStateName})");
            Report("panic is not passed on", third.CurrentStateName == "Routine", $"(8 m from him, 4 m from the second one: {third.CurrentStateName})");

            await Until(() => runner.CurrentStateName == "Calm", 25f);
            bool hidden = !runner.PlayerCouldSee(runner.transform.position);
            Vector3 place = runner.transform.position;
            LevelShotsTool.Capture(("31_Hiding", place + new Vector3(place.x < 0f ? 3.5f : -3.5f, 2f, 2.5f), place + Vector3.up * 0.6f));
            await Settle();
            float stayed = await Until(() => runner.CurrentStateName != "Calm", 60f);
            Report("a student hides out of sight", hidden, $"({Vector3.Distance(place, check.Player.position):0.0} m from AXIOM; {Path(runner)})");
            Report("he stays there", stayed > 18f && runner.CurrentStateName == "Routine", $"(for {stayed:0.0} s, then {runner.CurrentStateName})");
            Report("no flee-notice loop in the library", Count(runner, "Notice") == 1, $"({Count(runner, "Notice")} times)");
            DebugTeleportMenu.Teleport(Away, 180f);
        }

        // ---------- 4 ----------

        private static async Awaitable JanitorReport(PlayCheck check)
        {
            CivilianBrain janitor = Person("Janitor_Library");
            await Until(() => janitor.CurrentStateName == "Routine", 60f);
            foreach (string name in CivilianCast.ZoneGuards[LibraryBuilder.RootName]) check.Guards.First(g => g.name == name).enabled = true;
            var danger = new Vector3(10f, 0f, 58.5f);
            // A real run: the nearest guard is some way off.
            await Until(() => Vector3.Distance(janitor.transform.position, janitor.NearestGuard(100f, false).transform.position) > 6f, 30f);
            history[janitor].Clear();
            janitor.Notice(danger);
            GuardBrain guard = null;
            float arrived = await Until(() =>
            {
                guard = janitor.NearestGuard(100f, false);
                return janitor.CurrentStateName == "Report" && guard.CurrentStateName == "Listen";
            }, 20f);
            string answer = "-", listening = guard.CurrentStateName;
            guard.Barked += line => answer = line;
            await Seconds(0.65f);
            Vector3 toJanitor = Flat(janitor.transform.position - guard.transform.position);
            float off = Vector3.Angle(guard.transform.forward, toJanitor);
            Transform j = janitor.transform; // from in front of his pointing arm, on both sides, with a lamp for the picture
            var lamp = new GameObject("CheckLamp").AddComponent<Light>();
            lamp.transform.position = j.position + j.forward * 1.5f + Vector3.up * 2.4f;
            lamp.range = 8f;
            lamp.intensity = 6f;
            LevelShotsTool.Capture(("31_Report_L", j.position + j.forward * 2f - j.right * 1.8f + Vector3.up * 1.7f, j.position + Vector3.up * 1.1f),
                ("31_Report_R", j.position + j.forward * 2f + j.right * 1.8f + Vector3.up * 1.7f, j.position + Vector3.up * 1.1f));
            Object.Destroy(lamp.gameObject);
            await Until(() => guard.CurrentStateName == "Investigate", 3f);
            Vector3 goal = guard.PointOfInterest;
            Report("the janitor reports to the guard", guard.CurrentStateName == "Investigate" && Vector3.Distance(goal, danger) < 1f,
                $"({guard.name} after {arrived:0.0} s; {toJanitor.magnitude:0.0} m apart, {listening}, {off:0} degrees off him, then {guard.CurrentStateName} \"{answer}\", " +
                $"goes to {goal}; {Path(janitor)})");
            foreach (GuardBrain g in check.Guards) g.enabled = false;
        }

        // ---------- 5 ----------

        private static async Awaitable Chair(PlayCheck check)
        {
            CivilianBrain vale = Person("Prof_Vale");
            Animator animator = vale.GetComponentInChildren<Animator>();
            await Until(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Sit"), 20f);
            Vector3 chair = vale.Route.GetPosition(0);
            bool satBefore = animator.GetCurrentAnimatorStateInfo(0).IsName("Sit");
            history[vale].Clear();
            DebugTeleportMenu.Teleport(MainBlockBuilder.ValeOfficeDoor + new Vector3(1.6f, 0.05f, 0f), 90f);
            vale.Notice(check.Player.position);
            await Seconds(0.45f);
            LevelShotsTool.Capture(("31_Vale_GetUp", chair + new Vector3(-1.2f, 1.8f, -2.4f), chair + Vector3.up * 0.8f));
            await Settle();
            bool up = await Until(() => vale.IsCowering, 5f) < 5f;
            LevelShotsTool.Capture(("31_Vale_Cower", chair + new Vector3(-1.2f, 1.8f, -2.4f), chair + Vector3.up * 0.6f));
            DebugTeleportMenu.Teleport(Away, 180f);
            await Until(() => vale.CurrentStateName == "Routine", 60f);
            await Until(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Sit"), 30f);
            await Seconds(0.5f);
            bool sits = animator.GetCurrentAnimatorStateInfo(0).IsName("Sit");
            float off = Vector3.Distance(Flat(vale.transform.position), Flat(chair));
            LevelShotsTool.Capture(("31_Vale_Back", chair + new Vector3(-1.2f, 1.8f, -2.4f), chair + Vector3.up * 0.8f));
            await Settle();
            Report("Prof. Vale gets up and sits down again", satBefore && up && sits && off < 0.1f, $"({off * 100f:0} cm from her place; sat {satBefore}, up {up}, sits again {sits}; {Path(vale)})");
        }

        // ---------- 6 ----------

        private static async Awaitable Alarm()
        {
            DebugTeleportMenu.Teleport(new Vector3(0f, 0.05f, 40f), 0f); // the courtyard: nobody there he could frighten
            await Until(() => people.All(p => p.IsRelaxed), 40f);
            var alarm = Object.FindFirstObjectByType<GeneralAlarm>();
            typeof(GeneralAlarm).GetField("seconds", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(alarm, 25f);
            alarm.Raise();
            await Seconds(20f);
            string late = string.Join(", ", people.Where(p => p.CurrentStateName != "Retreat" || !p.HidingPlace.HasValue ||
                Vector3.Distance(p.transform.position, p.HidingPlace.Value) > 2f).Select(p => $"{p.name} {p.CurrentStateName}"));
            Report("general alarm: everybody withdraws", late == "", $"({people.Length} people after 20 s{(late == "" ? "" : "; not there: " + late)})");
            await Seconds(6.5f);
            string away = string.Join(", ", people.Where(p => p.CurrentStateName != "Routine").Select(p => $"{p.name} {p.CurrentStateName}"));
            Report("back to work after the alarm", away == "", $"({(away == "" ? "all in Routine" : away)})");
        }
    }
}
