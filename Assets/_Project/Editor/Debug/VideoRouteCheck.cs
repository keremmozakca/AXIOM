// VIDEO ROUTE CHECK — Play mode test of the four moments that the gameplay video is planned round, with real gamepad input and with EVERY
// guard and civilian awake (the other checks switch the rest off). Run AXIOM/Debug/Check Video Route (it starts Play itself).
//   Dormitory : the corridor guard is taken down from behind at the dormitory door, dragged to the canvas sheet and hidden;
//   Corridor  : the lantern guard comes nearer and the Mesmer Lens puts him to sleep before he is sure;
//   Laboratory: a Volta trap on the round of the east guard fells him, and he is taken down on the floor;
//   Courtyard : AXIOM stands in the open until he is shot: how long that takes, and who came.
// Each part logs one "[CHECK]" line with the seconds it took and everybody else who did not stay calm.
using System.Collections.Generic;
using System.Linq;
using Axiom.AI.Civilian;
using Axiom.AI.Guard;
using Axiom.Autoplay;
using Axiom.Gadgets;
using Axiom.Player;
using Axiom.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using static Axiom.EditorTools.PlayCheck;

namespace Axiom.EditorTools
{
    public static class VideoRouteCheck
    {
        private static readonly HashSet<string> noticed = new HashSet<string>();
        private static float started;
        private const string Wanted = "Axiom.VideoRouteCheck";

        // From edit mode it opens Academy and presses Play itself; the check begins when the scene is loaded.
        [MenuItem("AXIOM/Debug/Check Video Route")]
        private static void Start()
        {
            if (Application.isPlaying) { Run(); return; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/Academy.unity");
            SessionState.SetBool(Wanted, true);
            EditorApplication.EnterPlaymode();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void OnPlay()
        {
            if (!SessionState.GetBool(Wanted, false)) return;
            SessionState.EraseBool(Wanted);
            Application.runInBackground = true; // the Editor need not be in front
            Run();
        }

        private static async void Run()
        {
            await Seconds(1f);
            var check = new PlayCheck();
            await check.Begin();
            foreach (GuardBrain guard in check.Guards)
            {
                guard.enabled = true;
                guard.StateChanged += state => Note(guard.name, state);
            }
            foreach (CivilianBrain civilian in Object.FindObjectsByType<CivilianBrain>(FindObjectsSortMode.None))
                civilian.StateChanged += state => Note(civilian.name, state);
            var walker = new AutoplayWalker(check.Pad);
            await Dormitory(check, walker);
            await Corridor(check, walker);
            await Laboratory(check, walker);
            await Courtyard(check);
            check.Dispose();
            Application.runInBackground = false; // the project's setting
        }

        private static void Note(string name, string state)
        {
            if (state is not ("Patrol" or "Post" or "Routine")) noticed.Add($"{name}:{state}");
        }

        private static void Begin(PlayCheck check)
        {
            check.Heal();
            noticed.Clear();
            started = Time.time;
        }

        private static void End(string what, bool ok, string details) =>
            Report(what, ok, $"({details}; {Time.time - started:0} s; {(noticed.Count == 0 ? "nobody else noticed" : string.Join(", ", noticed.OrderBy(n => n)))})");

        // Sneaks up on his back and holds Interact.
        private static async Awaitable<bool> TakeDown(PlayCheck check, AutoplayWalker walker, GuardBrain guard, float longest)
        {
            var takedown = check.Health.GetComponent<PlayerTakedown>();
            Transform body = guard.transform;
            await Until(() =>
            {
                if (guard.IsSeized || guard.IsUnconscious) { check.Pad.Stop(); return guard.IsUnconscious; }
                walker.WalkTo(check.Player.position, body.position - body.forward * 0.9f, false, Camera.main.transform);
                if (takedown.HasTarget) check.Pad.Hold(GamepadButton.North);
                return false;
            }, longest);
            check.Pad.Stop();
            return guard.IsUnconscious;
        }

        private static async Awaitable Dormitory(PlayCheck check, AutoplayWalker walker)
        {
            GuardBrain guard = check.Guards.First(g => g.name == "Guard_EastCorridor");
            var drag = check.Health.GetComponent<PlayerBodyDrag>();
            HidingPlace sheet = HidingPlace.All.First(p => p.name == "Canvas_EastCorridor");
            DebugTeleportMenu.Teleport(new Vector3(9.5f, 0.05f, -4.5f), 90f);
            await check.Crouch(true);
            // He has just come to the meeting room door and listens there for 7 s.
            await Until(() => guard.Agent.velocity.magnitude > 0.5f, 20f);
            await Until(() => Flat(guard.transform.position - new Vector3(14.5f, 0f, -6f)).magnitude < 0.6f && guard.Agent.velocity.magnitude < 0.1f, 60f);
            Begin(check);
            walker.ResetProgress(check.Player.position);
            bool down = await TakeDown(check, walker, guard, 12f);
            Screen("Video_Dorm_Down");
            await Seconds(1.6f);
            var body = guard.GetComponent<GuardBody>();
            await Until(() => walker.WalkTo(check.Player.position, body.GripPoint, false, Camera.main.transform) < 0.7f, 5f);
            check.Pad.Stop();
            await BodyHidingCheck.Grab(check, drag);
            bool taken = drag.IsDragging;
            await Until(() =>
            {
                check.Pad.Steer(Flat(sheet.transform.position + Vector3.left * 0.9f - check.Player.position), false, Camera.main.transform);
                return !drag.IsDragging || drag.Prompt == "prompt.hide_body";
            }, 15f);
            check.Pad.Stop();
            await Until(() => { if (drag.IsDragging) check.Pad.Hold(GamepadButton.North); return !drag.IsDragging; }, 4f);
            await Seconds(1f);
            Screen("Video_Dorm_Hidden");
            End("dormitory: takedown, drag, hide", down && taken && !sheet.IsFree, $"down {down}, dragged {taken}, hidden {!sheet.IsFree}");
        }

        private static async Awaitable Corridor(PlayCheck check, AutoplayWalker walker)
        {
            var lens = check.Health.GetComponent<MesmerLens>();
            GuardBrain guard = check.Guards.First(g => g.name == "Guard_GrandCorridor");
            Transform body = guard.transform;
            await check.Crouch(false);
            DebugTeleportMenu.Teleport(new Vector3(14.3f, 0.05f, 12f), 0f);
            await Until(() => guard.Agent.velocity.magnitude > 0.5f && guard.Agent.destination.x > body.position.x && body.position.x < -5f, 60f);
            DebugTeleportMenu.Teleport(new Vector3(13.5f, 0.05f, 23.2f), 270f); // at the corner of the two corridors, upright in the light
            await Seconds(0.3f);
            Begin(check);
            await Until(() => { if (lens.IsReady) check.Pad.Tap(GamepadButton.RightShoulder); return guard.IsAsleep || guard.IsInCombat; }, 25f);
            float distance = Vector3.Distance(body.position, check.Player.position);
            await Seconds(1f);
            Screen("Video_Corridor_Asleep");
            End("corridor: Mesmer from the corner", guard.IsAsleep, $"asleep {guard.IsAsleep} from {distance:0.0} m");
            walker.ResetProgress(check.Player.position);
        }

        private static async Awaitable Laboratory(PlayCheck check, AutoplayWalker walker)
        {
            GuardBrain guard = check.Guards.First(g => g.name == "Guard_Lab_East");
            DebugTeleportMenu.Teleport(new Vector3(8f, 0.05f, -5f), 90f);
            check.Belt.SelectIndex(1);
            // He walks away from the lane x = 6.5 to his far stop: time to set the trap.
            await Until(() => guard.Agent.velocity.magnitude > 0.5f && Flat(guard.Agent.destination - new Vector3(13f, 0f, 114f)).magnitude < 1f, 60f);
            DebugTeleportMenu.Teleport(new Vector3(6.5f, 0.05f, 104.2f), 0f);
            await check.Crouch(true);
            Begin(check);
            check.Pad.Aim = true;
            await Seconds(0.4f);
            check.Pad.Fire();
            await Seconds(0.8f);
            check.Pad.Aim = false;
            bool set = Object.FindObjectsByType<VoltaTrap>(FindObjectsSortMode.None).Length > 0;
            walker.ResetProgress(check.Player.position);
            await Until(() => walker.WalkTo(check.Player.position, new Vector3(9.6f, 0f, 99.5f), false, Camera.main.transform) < 0.6f, 5f);
            check.Pad.Stop();
            await Until(() => guard.IsStunned || guard.IsInCombat, 40f);
            bool stunned = guard.IsStunned;
            walker.ResetProgress(check.Player.position);
            bool down = stunned && await TakeDown(check, walker, guard, 7f);
            Screen("Video_Lab");
            End("laboratory: Volta, then takedown on the floor", set && stunned && down, $"trap {set}, stunned {stunned}, down {down}");
        }

        private static async Awaitable Courtyard(PlayCheck check)
        {
            await check.Crouch(false);
            DebugTeleportMenu.Teleport(new Vector3(-3f, 0.05f, 44f), 90f);
            Begin(check);
            float first = 0f;
            await Until(() => { if (first == 0f && check.Health.Current < check.Health.Max) first = Time.time - started; return check.Health.IsDead; }, 60f);
            End("courtyard: shot in the open", check.Health.IsDead, $"first hit after {first:0} s, dead {check.Health.IsDead}");
            await Awaitable.WaitForSecondsAsync(1f);
            Screen("Video_GameOver");
        }
    }
}
