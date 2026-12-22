// TAKEDOWN CHECK — Play mode test of the takedown with real gamepad input. Press Play in Academy, wait for the first objective,
// then run AXIOM/Debug/Check Takedown. It logs "[CHECK]" lines and takes pictures (Screenshots/LevelShots, 30_...):
//   a guard on his round is followed crouching from 5 m behind and caught while he walks; the punch lands before he falls and
//   the two bodies are lined up; a stunned and a sleeping guard can be taken down from the front, a waking one cannot;
//   a wall between the two makes it impossible.
using System.Linq;
using Axiom.AI.Guard;
using Axiom.Core;
using Axiom.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using static Axiom.EditorTools.PlayCheck;

namespace Axiom.EditorTools
{
    public static class TakedownCheck
    {
        [MenuItem("AXIOM/Debug/Check Takedown")]
        private static async void Run()
        {
            using var check = new PlayCheck();
            await check.Begin();
            var takedown = check.Health.GetComponent<PlayerTakedown>();
            await CatchWalking(check, takedown);
            await FromTheFront(check, takedown, "Guard_Lab_West", "stunned");
            await FromTheFront(check, takedown, "Guard_Lab_East", "sleeping");
            await ThroughWall(check, takedown);
        }

        private static async Awaitable CatchWalking(PlayCheck check, PlayerTakedown takedown)
        {
            GuardBrain guard = check.Only("Guard_GrandCorridor");
            Transform body = guard.transform;
            // A long leg of his round has just begun.
            await Until(() => guard.Agent.velocity.magnitude > 0.8f && guard.Agent.remainingDistance > 11f &&
                Vector3.Angle(body.forward, guard.Agent.destination - body.position) < 5f, 40f);
            DebugTeleportMenu.Teleport(body.position - Flat(body.forward) * 5f + Vector3.up * 0.05f, body.eulerAngles.y);
            await check.Crouch(true);
            Vector3 start = body.position;
            float startedAt = Time.time, performedAt = 0f;
            float fellAt = 0f;
            void OnPerformed() => performedAt = Time.time;
            void OnState(string state) => fellAt = Time.time;
            takedown.Performed += OnPerformed;
            guard.StateChanged += OnState;

            while (performedAt <= 0f && Time.time - startedAt < 25f)
            {
                Vector3 toBack = Flat(body.position - body.forward * 0.8f - check.Player.position);
                check.Pad.Steer(toBack, false, Camera.main.transform);
                if (takedown.HasTarget) check.Pad.Hold(GamepadButton.North);
                await Awaitable.NextFrameAsync();
            }
            check.Pad.Stop();
            float followed = performedAt - startedAt;
            Report("a guard on his round can be caught from behind", performedAt > 0f,
                $"(after {followed:0.0} s, he walked {Vector3.Distance(start, body.position):0.0} m, state {guard.CurrentStateName}, suspicion {guard.Suspicion.Value:0.00})");

            await Until(() => guard.IsUnconscious, 2f); // no picture before this: it would stretch the time
            float delay = fellAt - performedAt;
            guard.StateChanged -= OnState;
            Vector3 toGuard = Flat(body.position - check.Player.position);
            Photo("Takedown_Hit", check.Player.position, body.position);
            Report("the guard falls when the punch lands", delay > 0.28f && delay < 0.45f, $"({delay:0.00} s after the start)");
            Report("the player stands behind him, face to back", toGuard.magnitude > 0.8f && toGuard.magnitude < 1.4f &&
                Vector3.Angle(toGuard, check.Player.forward) < 12f && Vector3.Angle(body.forward, check.Player.forward) < 12f,
                $"({toGuard.magnitude:0.00} m, looks {Vector3.Angle(toGuard, check.Player.forward):0} degrees past him, {Vector3.Angle(body.forward, check.Player.forward):0} degrees between the two)");
            await Seconds(0.25f);
            Photo("Takedown_Falling", check.Player.position, body.position);
            await Seconds(1.2f);
            Photo("Takedown_Down", check.Player.position, body.position, 3.4f);
            takedown.Performed -= OnPerformed;
        }

        private static async Awaitable FromTheFront(PlayCheck check, PlayerTakedown takedown, string name, string how)
        {
            GuardBrain guard = check.Only(name);
            Transform body = guard.transform;
            await Until(() => guard.IsCalm, 5f);
            await check.Crouch(false);
            Vector3 front = body.position + Flat(body.forward) * 1.3f + Vector3.up * 0.05f;
            guard.enabled = false; // he does not react to the teleport
            DebugTeleportMenu.Teleport(front, body.eulerAngles.y + 180f);
            await Seconds(0.2f);
            bool standing = takedown.HasTarget;
            guard.enabled = true;
            if (how == "stunned") guard.GetComponent<IStunnable>().TryStun(7f);
            else guard.Command(MesmerOrder.ForgetAndSleep, body.position, 20f, null);
            if (how != "stunned") guard.GetComponentInChildren<Animator>().SetTrigger("KnockedOut");
            await Seconds(1.6f);
            Vector3 lies = guard.GetComponent<ITakedownable>().Position;
            Photo($"Lying_{how}", check.Player.position, lies, 3f);
            bool lying = takedown.HasTarget;
            await Until(() => { if (takedown.HasTarget) check.Pad.Hold(GamepadButton.North); return guard.IsSeized; }, 4f);
            await Seconds(0.15f);
            Photo($"Lying_{how}_Reach", check.Player.position, lies);
            await Until(() => guard.IsUnconscious, 2f);
            Photo($"Lying_{how}_Hit", check.Player.position, lies);
            await Seconds(1.5f);
            Photo($"Lying_{how}_After", check.Player.position, lies, 3f);
            Report($"a {how} guard can be taken down from the front, a standing one cannot", !standing && lying && guard.IsUnconscious,
                $"(standing {standing}, lying {lying}, his hips are {Vector3.Distance(lies, body.position):0.0} m from where he stood)");
        }

        // The archivist's back is to the shelves; the player on the other side of a wall must get no prompt.
        private static async Awaitable ThroughWall(PlayCheck check, PlayerTakedown takedown)
        {
            GuardBrain guard = check.Only("Guard_Library_Hall");
            Transform body = guard.transform;
            guard.enabled = false;
            guard.Agent.Warp(new Vector3(4f, 0f, 84.1f)); // south face of the archive wall (z 84.75), looking away from it
            body.rotation = Quaternion.LookRotation(Vector3.back);
            DebugTeleportMenu.Teleport(new Vector3(4f, 0.05f, 85.45f), 180f);
            await Seconds(0.3f);
            Report("no takedown through a wall", !takedown.HasTarget, $"({Vector3.Distance(body.position, check.Player.position):0.0} m apart)");
        }

        [MenuItem("AXIOM/Debug/Check Takedown", true)]
        private static bool OnlyInPlayMode() => Application.isPlaying;
    }
}
