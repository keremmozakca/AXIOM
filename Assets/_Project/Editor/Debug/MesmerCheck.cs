// MESMER CHECK — Play mode test of the Mesmer Lens with real gamepad input. Press Play in Academy, wait for the first
// objective, then run AXIOM/Debug/Check Mesmer. What it measures:
//   a guard in the Grand Corridor comes towards AXIOM, 8 m away: chase without the lens, asleep with it, AXIOM walks past;
//   the prompt gives the reason when the lens does not work (used before, already alarmed);
//   a colleague who sees the sleeper wakes him.
// Check Mesmer on Students: three frightened students in the Library forget AXIOM.
// Pictures go to Screenshots/LevelShots (30_Mesmer_...).
using System.Linq;
using Axiom.AI;
using Axiom.AI.Civilian;
using Axiom.AI.Guard;
using Axiom.Core;
using Axiom.Gadgets;
using Axiom.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using static Axiom.EditorTools.PlayCheck;

namespace Axiom.EditorTools
{
    public static class MesmerCheck
    {
        private static readonly Vector3 Away = new Vector3(8f, 0.05f, -5f); // the dormitory: nobody sees the player there

        [MenuItem("AXIOM/Debug/Check Mesmer")]
        private static async void RunMesmer()
        {
            using var check = new PlayCheck();
            await check.Begin();
            await MesmerWorth(check);
            await MesmerWaking(check);
        }

        private static async Awaitable MesmerWorth(PlayCheck check)
        {
            var lens = check.Health.GetComponent<MesmerLens>();
            GuardBrain guard = check.Only("Guard_GrandCorridor");
            await check.Crouch(false);

            // With the lens: he comes towards AXIOM, who stands in the open 8 m away.
            await StandInTheWay(check, guard.Agent, 8f);
            await Until(() => lens.IsReady, 4f);
            string ready = Prompt();
            Screen("Mesmer_Prompt");
            await Settle();
            check.Pad.Tap(GamepadButton.RightShoulder);
            float ordered = await Until(() => guard.IsAsleep, 3f), slowest = 1f;
            for (float t = 0f; t < 0.5f; t += Time.unscaledDeltaTime)
            {
                slowest = Mathf.Min(slowest, Time.timeScale);
                await Awaitable.NextFrameAsync();
            }
            await Until(() => Mathf.Approximately(Time.timeScale, 1f), 3f);
            Report("the order slows time for a moment", slowest < 0.5f && Mathf.Approximately(Time.timeScale, 1f), $"(down to {slowest:0.00}, back to {Time.timeScale:0.00})");
            await Seconds(1.5f);
            Photo("Mesmer_Asleep", check.Player.position, guard.transform.position, 4f);
            float walked = Time.time;
            while (Time.time - walked < 8f) // past him and on, upright
            {
                check.Pad.Steer(-guard.transform.forward, false, Camera.main.transform);
                await Awaitable.NextFrameAsync();
            }
            check.Pad.Stop();
            bool blocks = guard.GetComponent<Collider>().enabled;
            bool passed = guard.IsAsleep && Vector3.Dot(check.Player.position - guard.transform.position, guard.transform.forward) < 0f;
            DebugTeleportMenu.Teleport(Away, 0f);
            float asleep = 10f + await Until(() => !guard.IsAsleep, 30f);
            await Until(() => guard.IsCalm, 20f);
            bool solidAgain = guard.GetComponent<Collider>().enabled;

            // Without it: the same place, the same guard.
            await StandInTheWay(check, guard.Agent, 8f);
            check.Belt.SelectIndex(2);
            await Seconds(0.4f);
            string used = Prompt();
            float chased = await Until(() => guard.IsInCombat, 15f);
            Report("the lens turns a sure chase into a free way past", chased < 14f && ordered < 3f && asleep > 15f,
                $"(without: chase after {chased:0.0} s; with \"{ready}\": asleep for {asleep:0} s, walked past him: {passed})");
            Report("a sleeper does not block the way, an awake guard does", !blocks && solidAgain, $"(collider asleep {blocks}, awake {solidAgain})");
            Report("the prompt says that he was commanded before", used.Contains("ALREADY USED"), $"(\"{used}\")");
            DebugTeleportMenu.Teleport(Away, 0f);

            guard = check.Only("Guard_Courtyard_A");
            await StandInTheWay(check, guard.Agent, 7f);
            await Until(() => guard.IsInCombat, 15f);
            await Seconds(0.3f);
            string alarmed = Prompt();
            Report("the prompt says why the lens does not work on a guard who fights", alarmed.Contains("ALARMED"), $"(\"{alarmed}\", {guard.CurrentStateName}, lens {lens.Block})");
            DebugTeleportMenu.Teleport(Away, 0f);
            check.Heal();
        }

        private static async Awaitable MesmerWaking(PlayCheck check)
        {
            GuardBrain sleeper = check.Guards.First(g => g.name == "Guard_Courtyard_B"), friend = check.Guards.First(g => g.name == "Guard_Library_Hall");
            check.Only(friend.name);
            // On the friend's round, 6 m ahead and 1.5 m beside his way.
            await Until(() => WalksStraight(friend.Agent, 7f), 60f);
            Transform walker = friend.transform;
            sleeper.Agent.Warp(walker.position + walker.forward * 6f + walker.right * 1.5f);
            sleeper.enabled = true;
            sleeper.Command(MesmerOrder.ForgetAndSleep, sleeper.transform.position, 60f, null);
            await Awaitable.NextFrameAsync();
            bool slept = sleeper.IsAsleep;
            float woken = await Until(() => !sleeper.IsAsleep, 25f);
            Report("a colleague who sees the sleeper wakes him", slept && woken < 24f, $"(after {woken:0.0} s, {friend.CurrentStateName}, {Vector3.Distance(walker.position, sleeper.transform.position):0.0} m apart)");
            await Seconds(1.2f);
            Photo("Mesmer_Woken", walker.position, sleeper.transform.position, 3f);
        }

        private static async Awaitable MesmerForget(PlayCheck check)
        {
            foreach (GuardBrain guard in check.Guards) guard.enabled = false;
            var lens = check.Health.GetComponent<MesmerLens>();
            GadgetData data = check.Belt.Gadgets[2];
            foreach (string name in new[] { "Student_Library_Shelves", "Student_Library_Desk", "Student_Library_Reading" })
            {
                CivilianBrain student = Object.FindObjectsByType<CivilianBrain>(FindObjectsSortMode.None).First(c => c.name == name);
                DebugTeleportMenu.Teleport(Away, 0f);
                await Until(() => !student.IsScared, 30f);
                check.Belt.AddCharges(data, 1);
                await StandInTheWay(check, student.GetComponent<UnityEngine.AI.NavMeshAgent>(), 3.5f);
                student.Notice(check.Player.position); // what the door of a room does when AXIOM walks in
                float noticed = await Until(() => student.IsScared && lens.IsReady, 6f);
                string before = student.CurrentStateName, prompt = Prompt();
                await Settle();
                int charges = check.Belt.GetCharges(data);
                string atPress = $"{lens.Block}, sees him {student.GetComponent<VisionSensor>().Visibility:0.00}, {student.CurrentStateName}, {Sight(student.transform)}";
                check.Pad.Tap(GamepadButton.RightShoulder);
                await Until(() => !student.IsScared, 2f);
                bool calm = !student.IsScared, used = check.Belt.GetCharges(data) < charges;
                float quiet = await Until(() => student.IsScared, 12f);
                Report($"{name} forgets AXIOM", calm && quiet >= 11.9f, $"({before} after {noticed:0.0} s, \"{prompt}\"; at the press: {atPress}; order given {used}, " +
                    $"then {student.CurrentStateName}: quiet for {quiet:0} s in front of him)");
            }
        }

        // The view from the camera to his eyes, as the lens tests it.
        private static string Sight(Transform body)
        {
            Transform camera = Camera.main.transform;
            Vector3 eyes = body.position + Vector3.up * 1.5f, to = eyes - camera.position;
            string blocked = Physics.Raycast(camera.position, to.normalized, out RaycastHit hit, to.magnitude - 0.3f, ~0, QueryTriggerInteraction.Ignore) ? $"{hit.collider.name} in between" : "free view";
            return $"{Vector3.Angle(camera.forward, to):0} degrees off, {to.magnitude:0.0} m from the camera, {blocked}";
        }

        [MenuItem("AXIOM/Debug/Check Mesmer on Students")]
        private static async void RunStudents()
        {
            using var check = new PlayCheck();
            await check.Begin();
            await MesmerForget(check);
        }

        // AXIOM appears this far ahead of an NPC, on the way he is walking just now, and faces him.
        private static async Awaitable StandInTheWay(PlayCheck check, UnityEngine.AI.NavMeshAgent npc, float distance)
        {
            check.Heal();
            await Until(() => WalksStraight(npc, Mathf.Min(distance, npc.GetComponent<CivilianBrain>() != null ? 1.5f : distance)), 30f);
            Transform body = npc.transform;
            DebugTeleportMenu.Teleport(body.position + body.forward * distance + Vector3.up * 0.05f, body.eulerAngles.y + 180f);
            // The follow camera needs a moment to arrive; the lens looks through it.
            await Until(() => Vector3.Distance(Camera.main.transform.position, check.Player.position) < 4.5f, 2f);
        }

        private static bool WalksStraight(UnityEngine.AI.NavMeshAgent npc, float distance) => npc.velocity.magnitude > 0.5f &&
            npc.remainingDistance > distance && Vector3.Angle(npc.transform.forward, npc.destination - npc.transform.position) < 8f;

        // What the lens tells the player just now.
        private static string Prompt()
        {
            var label = Object.FindFirstObjectByType<MesmerPromptView>().GetComponentInChildren<TMPro.TextMeshProUGUI>();
            return label.GetComponentInParent<CanvasGroup>().alpha > 0f ? label.text : "(nothing)";
        }

        [MenuItem("AXIOM/Debug/Check Mesmer", true)]
        [MenuItem("AXIOM/Debug/Check Mesmer on Students", true)]
        private static bool OnlyInPlayMode() => Application.isPlaying;
    }
}
