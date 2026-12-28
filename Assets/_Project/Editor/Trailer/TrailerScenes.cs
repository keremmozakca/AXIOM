// TRAILER SCENES — plays the moments of the trailer so that TrailerCameras can film them. Menu: AXIOM/Art/Record Trailer Scenes
// (Academy open; it starts and ends Play mode itself). Which scenes: the line "scenes ..." of Tools/trailer/cameras.txt.
// Everything is the real game: a virtual gamepad plays AXIOM (PlayCheck), the guards decide for themselves. Only the places
// where they start are chosen here. Nothing is saved. Editor-only.
using System;
using System.Linq;
using Axiom.AI.Civilian;
using Axiom.AI.Guard;
using Axiom.Core;
using Axiom.Core.Objectives;
using Axiom.Gadgets;
using Axiom.Player;
using Axiom.Story;
using Axiom.UI;
using Axiom.VFX;
using Axiom.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Playables;
using static Axiom.EditorTools.PlayCheck;
using Object = UnityEngine.Object;

namespace Axiom.EditorTools
{
    public static class TrailerScenes
    {
        private const string List = "Tools/trailer/cameras.txt";
        private static readonly Vector3 Away = new Vector3(8f, 0.05f, -5f); // the dormitory

        private const string Wanted = "Axiom.RecordTrailer";

        // One click: starts Play mode, records, and leaves Play mode again.
        [MenuItem("AXIOM/Art/Record Trailer Scenes")]
        private static void Record()
        {
            if (Application.isPlaying) return;
            SessionState.SetBool(Wanted, true);
            SessionState.SetInt(Wanted + ".Workers", AssetDatabase.DesiredWorkerCount);
            AssetDatabase.DesiredWorkerCount = 0; // the idle import workers hold more than 2 GB; nothing is imported while filming
            AssetDatabase.ForceToDesiredWorkerCount();
            EditorApplication.EnterPlaymode();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void OnPlay()
        {
            if (!SessionState.GetBool(Wanted, false)) return;
            SessionState.EraseBool(Wanted);
            Application.runInBackground = true;
            Run();
        }

        private static async void Run()
        {
            for (int i = 0; i < 5; i++) await Awaitable.NextFrameAsync(); // everybody has started
            using var check = new PlayCheck();
            using var film = new TrailerCameras(List);
            Transform player = check.Player;
            float started = Time.realtimeSinceStartup;
            foreach (SuspicionIndicator mark in Object.FindObjectsByType<SuspicionIndicator>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                mark.gameObject.SetActive(false); // the marks over their heads belong to the game, not to a film
            foreach (Renderer mark in Object.FindObjectsByType<CivilianAlertMark>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Select(m => m.transform).Concat(Object.FindObjectsByType<MesmerTargetRing>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Select(m => m.transform)).SelectMany(m => m.GetComponentsInChildren<Renderer>(true)))
                mark.forceRenderingOff = true;
            try
            {
                var prologue = Object.FindFirstObjectByType<PrologueDirector>();
                if (film.Scenes.Contains("opening") && prologue.IsFilm)
                {
                    PlayableDirector opening = GameObject.Find("Opening/Director").GetComponent<PlayableDirector>();
                    opening.time = 0;
                    await film.Film("opening", OpeningScript.Duration - 1f, player, clock: () => (float)opening.time);
                }
                if (film.Scenes.Contains("lecture"))
                {
                    if (prologue.IsFilm) { check.Pad.Tap(GamepadButton.South); await Until(() => !prologue.IsFilm, 5f); }
                    float from = Time.time;
                    Transform cast = GameObject.Find("Prologue").transform;
                    await film.Film("lecture", PrologueTimelineBuilder.Duration - 1f, cast.Find("Lenz"), cast.Find("Kessler"), clock: () => Time.time - from);
                }
                await Mask(check, film);
                foreach (GuardBrain guard in check.Guards) guard.enabled = false;
                foreach (string scene in film.Scenes)
                {
                    check.Pad.Stop();
                    check.Pad.Aim = false;
                    check.Heal();
                    switch (scene)
                    {
                        case "hero": await Hero(check, film); break;
                        case "sneak": await Sneak(check, film); break;
                        case "yard": await Yard(check, film); break;
                        case "library": await Library(check, film); break;
                        case "mesmer": await Mesmer(check, film); break;
                        case "resonator": await Resonator(check, film); break;
                        case "volta": await Volta(check, film); break;
                        case "takedown": await Takedown(check, film); break;
                        case "drag": await Drag(check, film); break;
                        case "blackout": await Blackout(check, film); break;
                        case "overload": await Overload(check, film); break;
                        case "chase": await Chase(check, film); break;
                        case "closing": await Closing(check, film); break;
                    }
                }
            }
            catch (Exception problem)
            {
                Debug.LogException(problem);
            }
            Debug.Log($"[TRAILER] done in {Time.realtimeSinceStartup - started:0} s");
            Application.runInBackground = false; // the project's setting
            AssetDatabase.DesiredWorkerCount = SessionState.GetInt(Wanted + ".Workers", 2);
            EditorApplication.ExitPlaymode();
        }

        // Past the book; then he puts the mask on in front of the wardrobe.
        private static async Awaitable Mask(PlayCheck check, TrailerCameras film)
        {
            var prologue = Object.FindFirstObjectByType<PrologueDirector>();
            for (int i = 0; i < 20 && prologue.IsPlaying; i++)
            {
                check.Pad.Tap(GamepadButton.South);
                await Seconds(0.5f);
            }
            var objectives = Object.FindFirstObjectByType<ObjectiveManager>();
            if (objectives.Current.name.StartsWith("00")) objectives.Complete(objectives.Current);
            DebugTeleportMenu.Teleport(new Vector3(8f, 0.05f, -3.5f), 90f);
            await Seconds(0.8f);
            if (objectives.Current.name.StartsWith("01")) objectives.Complete(objectives.Current);
            await Film(film, "mask", 4f, check.Player);
        }

        private static async Awaitable Film(TrailerCameras film, string scene, float seconds, Transform player, Transform other = null, float slow = 1f, Action<float> each = null)
        {
            if (film.Scenes.Contains(scene)) await film.Film(scene, seconds, player, other, slow, each);
        }

        // Waiting for a guard to come round goes three times as fast as filming.
        private static async Awaitable Wait(PlayCheck check, Func<bool> condition, float longest)
        {
            Time.captureDeltaTime = 0.1f;
            await Until(() => { check.Heal(); return condition(); }, longest);
            Time.captureDeltaTime = 1f / TrailerCameras.Rate;
        }

        private static void Walk(PlayCheck check, Vector3 way, bool run = false) => check.Pad.Steer(way, run, Camera.main.transform);

        private static async Awaitable StartAt(PlayCheck check, Vector3 place, float yaw, bool crouch)
        {
            DebugTeleportMenu.Teleport(place, yaw);
            await check.Crouch(crouch);
            await Seconds(0.6f);
        }

        // AXIOM walks down the great corridor, straight at us.
        private static async Awaitable Hero(PlayCheck check, TrailerCameras film)
        {
            check.Guards.First(g => g.name == "Guard_GrandCorridor").Agent.Warp(new Vector3(-38f, 0f, 23.5f)); // not in the picture
            await StartAt(check, new Vector3(-20f, 0.05f, 23.5f), 90f, false);
            Walk(check, Vector3.right);
            await Seconds(1f);
            await film.Film("hero", 5f, check.Player, each: _ => Walk(check, Vector3.right));
        }

        private static async Awaitable Sneak(PlayCheck check, TrailerCameras film)
        {
            GuardBrain guard = check.Only("Guard_Courtyard_A");
            await StartAt(check, new Vector3(-17.4f, 0.05f, 34f), 0f, true);
            await film.Film("sneak", 5f, check.Player, guard.transform, each: _ => Walk(check, Vector3.forward));
        }

        // The Courtyard from above, with its guards and the searchlight; AXIOM runs across it.
        private static async Awaitable Yard(PlayCheck check, TrailerCameras film)
        {
            foreach (GuardBrain guard in check.Guards) guard.enabled = guard.name.StartsWith("Guard_Courtyard") || guard.name == "Guard_ServiceWalk";
            await StartAt(check, new Vector3(11f, 0.05f, 45.5f), 270f, false);
            GuardBrain patrol = check.Guards.First(g => g.name == "Guard_Courtyard_B");
            // The beam swings round in 12 s. Start so that it catches him in the middle of the yard, 2.3 s from now.
            await Until(() => Mathf.Abs(Mathf.Repeat(Time.time + 2.3f, 12f) - 11.7f) < 0.05f, 13f);
            await film.Film("yard", 6f, check.Player, patrol.transform, each: _ => { check.Heal(); Walk(check, Vector3.left, true); });
        }

        private static async Awaitable Library(PlayCheck check, TrailerCameras film)
        {
            GuardBrain guard = check.Only("Guard_Library_Hall");
            await StartAt(check, new Vector3(-7f, 0.05f, 66f), 0f, true);
            await film.Film("library", 6f, check.Player, guard.transform, each: _ => Walk(check, Vector3.forward));
        }

        // A guard walks up to him; he looks him in the eyes.
        private static async Awaitable Mesmer(PlayCheck check, TrailerCameras film)
        {
            var lens = check.Health.GetComponent<MesmerLens>();
            GuardBrain guard = check.Only("Guard_GrandCorridor");
            await check.Crouch(false);
            Transform body = guard.transform;
            await Wait(check, () => guard.Agent.velocity.magnitude > 0.5f && guard.Agent.remainingDistance > 9f &&
                Vector3.Angle(body.forward, guard.Agent.destination - body.position) < 8f, 40f);
            DebugTeleportMenu.Teleport(body.position + body.forward * 6f + Vector3.up * 0.05f, body.eulerAngles.y + 180f);
            await Until(() => lens.IsReady, 2f);
            await film.Film("mesmer", 4.5f, check.Player, body, each: t =>
            {
                if (t > 0.9f && !guard.IsAsleep) check.Pad.Tap(GamepadButton.RightShoulder);
            });
            Debug.Log($"[TRAILER] mesmer: asleep {guard.IsAsleep}, lens {lens.Block}");
        }

        private static async Awaitable Resonator(PlayCheck check, TrailerCameras film)
        {
            GuardBrain guard = check.Only("Guard_Courtyard_Tower");
            check.Belt.SelectIndex(0);
            await StartAt(check, new Vector3(13f, 0.05f, 38f), 0f, false);
            check.Pad.Aim = true;
            await Seconds(0.6f);
            guard.Agent.Warp(new Vector3(11.4f, 0f, 46.8f)); // on his round, with his back to us
            guard.transform.rotation = Quaternion.Euler(0f, 20f, 0f);
            bool thrown = false;
            await film.Film("resonator", 5f, check.Player, guard.transform, each: t =>
            {
                if (t > 0.4f && !thrown) { check.Pad.Fire(); thrown = true; }
                if (t > 0.9f) check.Pad.Aim = false;
            });
            Debug.Log($"[TRAILER] resonator: guard {guard.CurrentStateName}");
        }

        private static async Awaitable Volta(PlayCheck check, TrailerCameras film)
        {
            GuardBrain guard = check.Only("Guard_Lab_East");
            check.Belt.SelectIndex(1);
            await Wait(check, () => guard.Agent.velocity.magnitude > 0.5f && Vector3.Distance(guard.Agent.destination, new Vector3(13f, 0f, 105.5f)) < 1f, 60f);
            await StartAt(check, new Vector3(6.5f, 0.05f, 107.2f), 0f, true);
            check.Pad.Aim = true;
            await Seconds(0.35f);
            check.Pad.Fire();
            await Seconds(0.8f);
            check.Pad.Aim = false;
            VoltaTrap trap = Object.FindObjectsByType<VoltaTrap>(FindObjectsSortMode.None).FirstOrDefault();
            if (trap == null) { Debug.Log("[TRAILER] volta: no trap"); return; }
            DebugTeleportMenu.Teleport(Away, 90f); // only the trap waits for him
            await Wait(check, () => Vector3.Distance(Flat(guard.transform.position), Flat(trap.transform.position)) < 2.2f, 60f);
            await film.Film("volta", 4.5f, check.Player, trap.transform, 1.6f);
            Debug.Log($"[TRAILER] volta: stunned {guard.IsStunned}");
        }

        // Behind the guard of the corridor, step by step, then the one punch.
        private static async Awaitable Takedown(PlayCheck check, TrailerCameras film)
        {
            GuardBrain guard = check.Guards.First(g => g.name == "Guard_EastCorridor");
            Transform body = guard.transform;
            check.Only(guard.name);
            var takedown = check.Health.GetComponent<PlayerTakedown>();
            await Wait(check, () => guard.Agent.velocity.magnitude > 0.8f && guard.Agent.remainingDistance > 9f &&
                Vector3.Angle(body.forward, guard.Agent.destination - body.position) < 5f, 40f);
            DebugTeleportMenu.Teleport(body.position - Flat(body.forward) * 1.9f + Vector3.up * 0.05f, body.eulerAngles.y);
            await check.Crouch(true);
            void Follow(float _)
            {
                if (guard.IsUnconscious || guard.IsSeized) { check.Pad.Stop(); return; }
                Walk(check, Flat(body.position - body.forward * 0.8f - check.Player.position));
                if (takedown.HasTarget) check.Pad.Hold(GamepadButton.North);
            }
            await film.Film("takedown", 7f, check.Player, body, 1.25f, Follow);
            Debug.Log($"[TRAILER] takedown: unconscious {guard.IsUnconscious}");
        }

        private static async Awaitable Drag(PlayCheck check, TrailerCameras film)
        {
            var drag = check.Health.GetComponent<PlayerBodyDrag>();
            HidingPlace sheet = HidingPlace.All.First(p => p.name == "Canvas_GrandCorridor");
            await BodyHidingCheck.LayDown(check, "Guard_Theatre", new Vector3(-9f, 0f, 23.5f), 90f);
            await BodyHidingCheck.Grab(check, drag);
            await film.Film("drag", 5f, check.Player, each: _ => Walk(check, Flat(sheet.transform.position + Vector3.forward * 0.9f - check.Player.position)));
            check.Pad.Stop();
            await Until(() => { if (drag.IsDragging) check.Pad.Hold(GamepadButton.North); return !drag.IsDragging; }, 4f);
        }

        private static async Awaitable Blackout(PlayCheck check, TrailerCameras film)
        {
            foreach (GuardBrain guard in check.Guards) guard.enabled = guard.name.StartsWith("Guard_Lab_W");
            await StartAt(check, new Vector3(-6.6f, 0.05f, 110f), -90f, false);
            var grid = Object.FindFirstObjectByType<LabPowerGrid>();
            await film.Film("blackout", 4.5f, check.Player, each: t => { if (t > 1.6f) grid.CutPower(); });
        }

        private static async Awaitable Overload(PlayCheck check, TrailerCameras film)
        {
            foreach (GuardBrain guard in check.Guards) guard.enabled = false;
            var objectives = Object.FindFirstObjectByType<ObjectiveManager>();
            while (!objectives.Current.name.Contains("Overload"))
            {
                objectives.Complete(objectives.Current);
                await Seconds(0.15f);
            }
            await StartAt(check, new Vector3(4f, 0.05f, 123.1f), 0f, false);
            var capacitor = Object.FindFirstObjectByType<CapacitorOverload>();
            await film.Film("overload", 6f, check.Player, capacitor.transform, each: t => { if (t > 0.4f && capacitor.CanInteract) capacitor.Interact(check.Player.gameObject); });
        }

        // The general alarm: they are behind him in the great corridor.
        private static async Awaitable Chase(PlayCheck check, TrailerCameras film)
        {
            string[] names = { "Guard_Courtyard_A", "Guard_Courtyard_B", "Guard_ServiceWalk" };
            await StartAt(check, new Vector3(-13f, 0.05f, 23.5f), 90f, false);
            for (int i = 0; i < names.Length; i++)
            {
                GuardBrain guard = check.Guards.First(g => g.name == names[i]);
                guard.Agent.Warp(new Vector3(-19f - i * 0.8f, 0f, 22.4f + i * 1.1f));
                guard.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
                guard.enabled = true;
                guard.Suspicion.SetFull();
            }
            await Seconds(0.3f);
            GuardBrain first = check.Guards.First(g => g.name == names[1]);
            await film.Film("chase", 6f, check.Player, first.transform, each: _ => { check.Heal(); Walk(check, Vector3.right, true); });
            foreach (GuardBrain guard in check.Guards) guard.enabled = false;
        }

        private static async Awaitable Closing(PlayCheck check, TrailerCameras film)
        {
            var objectives = Object.FindFirstObjectByType<ObjectiveManager>();
            while (objectives.Current != null)
            {
                objectives.Complete(objectives.Current);
                if (objectives.Current != null) await Seconds(0.15f);
            }
            PlayableDirector closing = GameObject.Find("Closing/Director").GetComponent<PlayableDirector>();
            await film.Film("closing", ClosingScript.Duration - 2f, check.Player, clock: () => (float)closing.time);
        }
    }
}
