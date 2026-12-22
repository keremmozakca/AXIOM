// GADGET CHECK — Play mode test of the gadgets with real gamepad input. Press Play in Academy, wait for the first
// objective, then run AXIOM/Debug/Check Gadgets or Check Gadget Hints and Spares. (Mesmer: MesmerCheck.) Each gadget is measured at a
// place where the game wants it used, WITH and WITHOUT it, so the lines say what it is worth:
//   Resonator : how much of the way to the Clock Tower the post guard in the Courtyard watches, before and during the noise;
//   Volta     : a guard on his round steps in, lies for 7 s, and is reached from 6 m away and taken down;
//   Hints     : each gadget's text is on the screen when it is selected and stays away after two uses;
//   Spares    : every open case gives one charge.
// Pictures go to Screenshots/LevelShots (30_...).
using System.Linq;
using Axiom.AI.Guard;
using Axiom.Core;
using Axiom.Gadgets;
using Axiom.Player;
using Axiom.UI;
using Axiom.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using static Axiom.EditorTools.PlayCheck;

namespace Axiom.EditorTools
{
    public static class GadgetCheck
    {
        private static readonly Vector3 Away = new Vector3(8f, 0.05f, -5f); // the dormitory: nobody sees the player there

        [MenuItem("AXIOM/Debug/Check Gadgets")]
        private static async void RunThrown()
        {
            using var check = new PlayCheck();
            await check.Begin();
            await Resonator(check);
            await Volta(check);
        }

        [MenuItem("AXIOM/Debug/Check Gadget Hints and Spares")]
        private static async void RunSpares()
        {
            using var check = new PlayCheck();
            await check.Begin();
            await Hints(check);
            await Spares(check);
        }

        private static async Awaitable Resonator(PlayCheck check)
        {
            GuardBrain guard = check.Only("Guard_Courtyard_Tower");
            Vector3 post = guard.transform.position;
            check.Belt.SelectIndex(0);
            DebugTeleportMenu.Teleport(new Vector3(13f, 0.05f, 38f), 0f);
            await Seconds(0.6f);
            Debug.Log($"[CHECK]   guard at {post:F1}, looks {guard.transform.forward:F1}, state {guard.CurrentStateName}; player at {check.Player.position:F1}, camera looks {Camera.main.transform.forward:F1}");
            float before = await Watched(guard, 14f);

            check.Pad.Aim = true;
            await Seconds(0.5f);
            var marker = check.Player.Find("ThrowArc/LandingMarker");
            LineRenderer ring = check.Player.Find("HearingRing").GetComponent<LineRenderer>();
            Vector3 landing = marker.position;
            LevelShotsTool.Capture(("30_Resonator_Aim_Behind", check.Player.position + new Vector3(0.8f, 2.4f, -3.4f), landing + Vector3.up),
                ("30_Resonator_Ring_Above", landing + new Vector3(4f, 11f, -13f), landing), ("30_Resonator_Hand", check.Player.position + new Vector3(0.9f, 1.6f, 1.3f), check.Player.position + Vector3.up * 1.2f));
            Report("aiming shows the arc and the ring of the sound", marker.gameObject.activeSelf && ring.enabled,
                $"(lands {Vector3.Distance(landing, check.Player.position):0.0} m away, {Vector3.Distance(landing, post):0.0} m from the guard, ring {ring.bounds.extents.x:0.0} m)");

            int charges = check.Belt.GetCharges(check.Belt.Gadgets[0]);
            Debug.Log($"[CHECK]   lands at {landing:F1}, camera looks {Camera.main.transform.forward:F1}");
            await Settle();
            check.Pad.Fire();
            await Seconds(0.2f);
            Photo("Resonator_Throw", check.Player.position, check.Player.position + check.Player.forward, 2.2f);
            check.Pad.Aim = false;
            float reaction = await Until(() => !guard.IsCalm, 5f);
            DebugTeleportMenu.Teleport(Away, 0f);
            float left = Time.time;
            float during = await Watched(guard, 10f);
            float furthest = 0f;
            await Until(() => { furthest = Mathf.Max(furthest, Vector3.Distance(guard.transform.position, post)); return guard.IsCalm && Vector3.Distance(guard.transform.position, post) < 1f; }, 60f);
            Report("the sound draws the guard away from his post", charges - check.Belt.GetCharges(check.Belt.Gadgets[0]) == 1 && during < before * 0.5f,
                $"(reacted after {reaction:0.0} s; of the way to the Clock Tower he watched {before * 100:0} % before, {during * 100:0} % in the 10 s after; back at his post after {Time.time - left:0} s)");
        }

        // The share of the way to the Clock Tower inside this guard's cone and range, without a wall between, averaged over
        // some seconds (the light there is not counted).
        private static async Awaitable<float> Watched(GuardBrain guard, float seconds)
        {
            Vector3 from = new Vector3(18f, 1f, 38f), to = new Vector3(31f, 1f, 38f);
            float sum = 0f;
            int count = 0;
            for (float t = 0f; t < seconds; t += 0.25f)
            {
                for (int i = 0; i <= 10; i++, count++)
                {
                    Vector3 point = Vector3.Lerp(from, to, i / 10f);
                    if (guard.Vision.CanSeePoint(point, true)) sum++;
                }
                await Seconds(0.25f);
            }
            return sum / count;
        }

        private static async Awaitable Volta(PlayCheck check)
        {
            GuardBrain guard = check.Only("Guard_Lab_East");
            Transform body = guard.transform;
            check.Belt.SelectIndex(1);
            // On the west leg of his round (6.5, 105.5) - (6.5, 115.5), while he is at the far end of it.
            Vector3 spot = new Vector3(6.5f, 0.05f, 107.2f);
            await Until(() => guard.Agent.velocity.magnitude > 0.5f && Vector3.Distance(guard.Agent.destination, new Vector3(13f, 0f, 105.5f)) < 1f, 60f);
            DebugTeleportMenu.Teleport(spot, 0f);
            check.Pad.Aim = true;
            await Seconds(0.35f);
            GameObject ghost = check.Player.Find("VoltaPreview").gameObject;
            bool shown = ghost.activeSelf && check.Player.Find("VoltaRing").GetComponent<LineRenderer>().enabled;
            Vector3 promised = ghost.transform.position;
            Photo("Volta_Preview", check.Player.position, promised, 2.4f);
            await Settle();
            check.Pad.Fire();
            await Seconds(0.35f);
            Photo("Volta_Placing", check.Player.position, promised, 2.2f);
            check.Pad.Aim = false;
            VoltaTrap trap = Object.FindObjectsByType<VoltaTrap>(FindObjectsSortMode.None).FirstOrDefault();
            Report("the trap goes where the preview was", shown && trap != null && Vector3.Distance(trap.transform.position, promised) < 0.1f,
                trap == null ? "(no trap)" : $"({Vector3.Distance(trap.transform.position, promised) * 100:0} cm off)");
            if (trap == null) return;
            LevelShotsTool.Capture(("30_Volta_Model", trap.transform.position + new Vector3(0.7f, 0.65f, -0.7f), trap.transform.position + Vector3.up * 0.1f));

            Vector3 hiding = trap.transform.position + new Vector3(-6f, 0f, 0f);
            DebugTeleportMenu.Teleport(Away, 0f);
            float waited = await Until(() => guard.IsStunned, 60f);
            DebugTeleportMenu.Teleport(new Vector3(hiding.x, 0.05f, hiding.z), 90f); // he waited 6 m away
            float stunnedAt = Time.time;
            Photo("Volta_Strike", body.position - body.right, body.position);
            await check.Crouch(false);
            var takedown = check.Health.GetComponent<PlayerTakedown>();
            var target = guard.GetComponent<ITakedownable>();
            while (!guard.IsUnconscious && guard.IsStunned && Time.time - stunnedAt < 10f)
            {
                if (takedown.HasTarget) { check.Pad.Stop(); check.Pad.Hold(GamepadButton.North); }
                else check.Pad.Steer(Flat(target.Position - check.Player.position), false, Camera.main.transform);
                await Awaitable.NextFrameAsync();
            }
            check.Pad.Stop();
            Report("a stunned guard can be reached from 6 m and taken down", guard.IsUnconscious,
                $"(he stepped in after {waited:0} s, down {Time.time - stunnedAt:0.0} s later, walking all the way)");
            await Seconds(1f);
            Photo("Volta_Down", check.Player.position, target.Position, 3f);
        }

        private static async Awaitable Hints(PlayCheck check)
        {
            var hint = Object.FindFirstObjectByType<GadgetHintView>().GetComponent<CanvasGroup>();
            DebugTeleportMenu.Teleport(new Vector3(0f, 0.05f, 40f), 0f);
            int shown = 0;
            for (int i = 2; i >= 0; i--)
            {
                check.Belt.SelectIndex(i);
                await Seconds(0.8f);
                if (hint.alpha > 0.9f) shown++;
                Screen($"Hint_{check.Belt.Gadgets[i].shortName}");
                await Settle();
            }
            check.Pad.Aim = true;
            await Seconds(0.5f);
            Screen("Resonator_Aim");
            for (int i = 0; i < 2; i++)
            {
                await Settle();
                check.Pad.Fire();
                await Seconds(1f);
            }
            check.Pad.Aim = false;
            float after = hint.alpha;
            check.Belt.SelectIndex(1);
            await Seconds(0.3f);
            check.Belt.SelectIndex(0);
            await Seconds(0.8f);
            Report("the hints teach and then keep quiet", shown == 3 && after < 0.1f && hint.alpha < 0.1f, $"(shown for {shown} of 3 gadgets; after two throws {after:0.0}, selected again {hint.alpha:0.0})");
        }

        private static async Awaitable Spares(PlayCheck check)
        {
            foreach (Pickup pickup in Object.FindObjectsByType<Pickup>(FindObjectsSortMode.InstanceID))
            {
                Transform t = pickup.transform;
                LevelShotsTool.Capture(($"30_Spare_{t.name}", t.position + t.forward * 1.9f + t.right * 0.8f + Vector3.up * 1.4f, t.position + Vector3.up * 0.25f));
                GadgetData gadget = (GadgetData)new SerializedObject(pickup).FindProperty("gadget").objectReferenceValue;
                while (check.Belt.TryUse(gadget)) { }
                DebugTeleportMenu.Teleport(t.position + t.forward * 0.6f + Vector3.up * 0.05f, t.eulerAngles.y + 180f);
                await Until(() => check.Belt.GetCharges(gadget) > 0, 1.5f);
                bool empty = !t.Find("Content").gameObject.activeSelf;
                Report($"{t.name} gives a charge", check.Belt.GetCharges(gadget) == 1 && empty, $"({gadget.shortName} {check.Belt.GetCharges(gadget)} / {gadget.maxCharges})");
            }
        }

        [MenuItem("AXIOM/Debug/Check Gadgets", true)]
        [MenuItem("AXIOM/Debug/Check Gadget Hints and Spares", true)]
        private static bool OnlyInPlayMode() => Application.isPlaying;
    }
}
