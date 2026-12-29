// SHOWCASE WORLD — the scenes about AXIOM and his world: movement and camera, the five zones with their NavMesh and light boxes,
// levers, notes, fuse box, doors and capacitor, the Volta trap, takedown and dragging, the music layers and the volume sliders.
using System.Linq;
using System.Reflection;
using Axiom.Audio;
using Axiom.AI;
using Axiom.AI.Civilian;
using Axiom.AI.Guard;
using Axiom.Core;
using Axiom.Core.Events;
using Axiom.Gadgets;
using Axiom.Player;
using Axiom.UI;
using Axiom.World;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using static Axiom.EditorTools.ShowcaseStage;
using Object = UnityEngine.Object;

namespace Axiom.EditorTools
{
    public static class ShowcaseWorld
    {
        private static readonly Vector3 Away = new Vector3(8f, 0f, -5f); // the dormitory

        public static async Awaitable Player(ShowcaseStage s)
        {
            await s.Academy();
            foreach (CivilianBrain person in s.People) person.enabled = false;
            await s.Put(new Vector3(-22f, 0f, 23.5f), 90f);
            s.Film.Start("move.corridor");
            await Sec(0.4f);
            await s.Sec(2.4f, () => s.Walk(Vector3.right));
            await s.Sec(1.8f, () => s.Walk(Vector3.right, true));
            s.Pad.Tap(GamepadButton.South);
            await s.Sec(1.4f, () => s.Walk(Vector3.right, true));
            await s.Sec(0.6f, () => s.Walk(Vector3.right));
            s.Pad.Tap(GamepadButton.East);
            await s.Sec(2.6f, () => s.Walk(Vector3.right));
            s.Pad.Stop();
            await s.Press(GamepadButton.East, 0.8f);
            s.Film.Stop();

            await s.Put(new Vector3(8f, 0f, 57.6f), 90f);
            s.Film.Start("move.stairs");
            await s.GoTo(new Vector3(13.2f, 0f, 57.6f), false, 5f, 0.4f);
            await s.GoTo(new Vector3(13.6f, 4f, 69f), true, 9f);
            await s.GoTo(new Vector3(13.6f, 4f, 76f), false, 4f);
            s.Film.Stop();

            // With his back to the wall: the camera comes closer instead of going through it.
            await s.Put(new Vector3(2f, 0f, 21.7f), 0f);
            s.Senses.GameCamera = true;
            s.Film.Start("move.camera");
            s.Film.Second = t => new CameraPlace(new Vector3(6.2f, 3.6f, 25.6f), new Vector3(2f, 1.2f, 22.2f), 55f);
            await Sec(0.5f);
            await s.Sec(7f, () => s.Look(0.45f, 0f));
            s.Film.Stop();
        }

        public static async Awaitable Level(ShowcaseStage s)
        {
            await s.Academy();
            await s.Put(Away, 90f);
            foreach (GuardBrain guard in s.Check.Guards) guard.enabled = true;
            await Sec(1f);
            (string name, CameraPlace from, CameraPlace to)[] tour =
            {
                ("amphitheatre", new CameraPlace(new Vector3(8.5f, 1.9f, 18.2f), new Vector3(0f, -1.6f, 3f), 58f), new CameraPlace(new Vector3(5f, 1.6f, 17f), new Vector3(0f, -1.2f, 2f), 55f)),
                ("corridor", new CameraPlace(new Vector3(-27f, 1.7f, 22.4f), new Vector3(20f, 1.6f, 24f), 55f), new CameraPlace(new Vector3(-22f, 1.7f, 22.6f), new Vector3(20f, 1.6f, 24f), 52f)),
                ("courtyard", new CameraPlace(new Vector3(-16f, 12f, 30f), new Vector3(14f, 0f, 46f), 55f), new CameraPlace(new Vector3(-10f, 9.5f, 31f), new Vector3(14f, 1f, 47f), 52f)),
                ("library", new CameraPlace(new Vector3(-13.5f, 5.8f, 68f), new Vector3(4f, 1f, 76f), 60f), new CameraPlace(new Vector3(-13.3f, 5.8f, 72f), new Vector3(4f, 1f, 75f), 57f)),
                ("laboratory", new CameraPlace(new Vector3(10f, 1.9f, 98.7f), new Vector3(0f, 1.5f, 114f), 60f), new CameraPlace(new Vector3(8.6f, 2f, 101f), new Vector3(-1f, 1.5f, 114f), 57f)),
                ("capacitor", new CameraPlace(new Vector3(-2.5f, 1.5f, 121f), new Vector3(5f, 3f, 129f), 62f), new CameraPlace(new Vector3(-1.5f, 2.3f, 121.4f), new Vector3(5f, 3.4f, 129f), 58f)),
                ("tower", new CameraPlace(TowerBuilder.W(new Vector3(-2f, 14f, 135f)), TowerBuilder.W(new Vector3(10f, 12.5f, 148f)), 60f), new CameraPlace(TowerBuilder.W(new Vector3(-1f, 14.6f, 136f)), TowerBuilder.W(new Vector3(10f, 12.5f, 148f)), 56f)),
            };
            foreach ((string name, CameraPlace from, CameraPlace to) in tour) await Fly(s, "level." + name, from, to, 4f);
            s.Senses.Floors = true;
            await Fly(s, "level.navmesh", new CameraPlace(new Vector3(-18f, 15f, 27f), new Vector3(8f, 0f, 46f), 58f), new CameraPlace(new Vector3(-15f, 18f, 29f), new Vector3(6f, 0f, 46f), 56f), 6f);
            s.Senses.Floors = false;
            s.Senses.LightBoxes = true;
            await Fly(s, "level.light", new CameraPlace(new Vector3(0f, 7.5f, 58f), new Vector3(0f, 0f, 73f), 62f), new CameraPlace(new Vector3(0f, 7.5f, 61f), new Vector3(0f, 0f, 76f), 60f), 5f);
        }

        private static async Awaitable Fly(ShowcaseStage s, string clip, CameraPlace from, CameraPlace to, float seconds)
        {
            s.Film.Start(clip);
            s.Film.View = t => CameraPlace.Between(from, to, Mathf.SmoothStep(0f, 1f, t / seconds));
            await Sec(seconds);
            s.Film.Stop();
        }

        // Rigidbody, levers, note, fuse box, door, capacitor: one objective after the other.
        public static async Awaitable Physics(ShowcaseStage s)
        {
            await s.Academy();
            foreach (CivilianBrain person in s.People) person.enabled = false;
            await s.Put(new Vector3(-10f, 0f, 23.5f), 90f);
            s.Film.Start("phy.throw");
            s.Film.Second = t => new CameraPlace(new Vector3(6.5f, 3.3f, 25.6f), new Vector3(-5f, 0.6f, 23f), 58f);
            s.Pad.Aim = true;
            await s.Sec(1.4f, () => s.Look(0f, 0.12f));
            await Sec(0.5f);
            await s.Fire();
            await Sec(0.8f);
            s.Pad.Aim = false;
            await Sec(2f);
            s.Film.Stop();

            s.SkipTo("ReleaseGateWinch");
            await Use(s, "phy.winch", new Vector3(18.9f, 0f, 52.4f), 0f, 1.2f);
            s.Film.Start("phy.gate");
            s.Film.View = t => new CameraPlace(new Vector3(4f, 1.7f, 46f), new Vector3(0f, 2.4f, 56f), 52f);
            await Sec(3f);
            s.Film.Stop();
            s.SkipTo("FindLenzNotes");
            await Use(s, "phy.note", new Vector3(0f, 0f, 70.9f), 0f, 3.5f, walk: false);
            s.SkipTo("ReleaseLabBolt");
            await Use(s, "phy.bolt", new Vector3(13.6f, 0f, 93.6f), 20f, 1.5f);
            s.SkipTo("CutLabPower");
            await Use(s, "phy.fuse", new Vector3(-5f, 0f, 110f), -90f, 2f, new CameraPlace(new Vector3(12f, 2.6f, 116f), new Vector3(-7f, 1f, 106f), 62f));
            await Use(s, "phy.panel", new Vector3(4.6f, 0f, 116.6f), 0f, 3f);
            s.SkipTo("OverloadCapacitor");
            await Use(s, "phy.overload", new Vector3(4f, 0f, 122f), 0f, 6.5f);
        }

        private static async Awaitable Use(ShowcaseStage s, string clip, Vector3 from, float yaw, float after, CameraPlace? second = null, bool walk = true)
        {
            await s.Put(from, yaw);
            s.Film.Start(clip);
            if (second != null) s.Film.Second = t => second.Value;
            await s.DoObjective(walk ? 12f : 0f);
            await Sec(after);
            s.Film.Stop();
        }

        public static async Awaitable Volta(ShowcaseStage s)
        {
            await s.Academy();
            GuardBrain guard = s.Guard("Guard_Lab_East");
            s.Wake(guard.name);
            s.Check.Belt.SelectIndex(1);
            await s.Quick(() => guard.Agent.velocity.magnitude > 0.5f && PlayCheck.Flat(guard.Agent.destination - new Vector3(13f, 0f, 114f)).magnitude < 1f, 90f);
            await s.Put(new Vector3(6.5f, 0f, 104.2f), 0f, true);
            s.Film.Log.Guard = guard;
            s.Film.Start("phy.volta_set");
            s.Pad.Aim = true;
            await Sec(1.4f);
            await s.Fire();
            await Sec(0.9f);
            s.Pad.Aim = false;
            await Sec(0.4f);
            s.Film.Stop();
            VoltaTrap trap = Object.FindObjectsByType<VoltaTrap>(FindObjectsSortMode.None).FirstOrDefault();
            if (trap == null) { Debug.Log("[SHOWCASE] volta: no trap"); return; }
            Vector3 place = trap.transform.position;
            await s.Put(Away, 90f);
            await s.Quick(() => PlayCheck.Flat(guard.transform.position - place).magnitude < 3.2f, 90f);
            Vector3 side = new Vector3(place.x < 6f ? 3.4f : -3.4f, 1.3f, -1.2f);
            s.Film.Start("phy.volta_hit");
            s.Film.View = t => new CameraPlace(place + side, place + new Vector3(0f, 0.7f, 0.3f), 48f);
            await s.Until(() => guard.IsStunned, 6f);
            await Sec(3f);
            s.Film.Stop();
        }

        // Takedown at the dormitory door, then under the canvas sheet with him.
        public static async Awaitable Takedown(ShowcaseStage s)
        {
            await s.Academy();
            GuardBrain guard = s.Guard("Guard_EastCorridor");
            Transform body = guard.transform;
            s.Wake(guard.name);
            var takedown = s.Check.Health.GetComponent<PlayerTakedown>();
            var drag = s.Check.Health.GetComponent<PlayerBodyDrag>();
            HidingPlace sheet = HidingPlace.All.First(p => p.name == "Canvas_EastCorridor");
            await s.Put(new Vector3(9.5f, 0f, -4.5f), 90f, true);
            Vector3 stop = new Vector3(14.5f, 0f, -6f);
            await s.Quick(() => PlayCheck.Flat(body.position - stop).magnitude > 3f, 60f);
            await s.Quick(() => PlayCheck.Flat(body.position - stop).magnitude < 0.6f && guard.Agent.velocity.magnitude < 0.1f, 90f);
            s.Walker.ResetProgress(s.Player.position);
            s.Film.Log.Guard = guard;
            s.Film.Start("anim.takedown");
            s.Film.Second = t => new CameraPlace(new Vector3(15.3f, 1.6f, -2.6f), new Vector3(14.3f, 0.85f, -6f), 48f);
            await s.Until(() =>
            {
                if (guard.IsSeized || guard.IsUnconscious) { s.Pad.Stop(); return guard.IsUnconscious; }
                s.Walker.WalkTo(s.Player.position, body.position - body.forward * 0.9f, false, Eyes.transform);
                if (takedown.HasTarget) s.Pad.Hold(GamepadButton.North);
                return false;
            }, 12f);
            s.Pad.Stop();
            await Sec(1.8f);
            s.Film.Start("anim.drag");
            s.Film.Second = t => new CameraPlace(new Vector3(13.3f, 2.1f, -11.6f), new Vector3(15.2f, 0.3f, -8.8f), 68f);
            var grip = guard.GetComponent<GuardBody>();
            await s.Until(() => s.Walker.WalkTo(s.Player.position, grip.GripPoint, false, Eyes.transform) < 0.7f, 5f);
            s.Pad.Stop();
            await BodyHidingCheck.Grab(s.Check, drag);
            await s.Until(() =>
            {
                s.Walk(PlayCheck.Flat(sheet.transform.position + Vector3.left * 0.9f - s.Player.position));
                return !drag.IsDragging || drag.Prompt == "prompt.hide_body";
            }, 15f);
            s.Pad.Stop();
            await Sec(0.4f);
            await s.Until(() => { if (drag.IsDragging) s.Pad.Hold(GamepadButton.North); return !drag.IsDragging; }, 4f);
            await Sec(1.8f);
            s.Film.Stop();
        }

        // Calm, a noise, the general alarm: one music layer fades into the next. Then the Music slider.
        public static async Awaitable Music(ShowcaseStage s)
        {
            await s.Academy();
            foreach (CivilianBrain person in s.People) person.enabled = false;
            var alert = Object.FindFirstObjectByType<AlertLevelManager>();
            GuardBrain guard = s.Guard("Guard_Theatre");
            s.Wake(guard.name);
            var layers = (AudioSource[])typeof(MusicLayerController).GetField("layers", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Object.FindFirstObjectByType<MusicLayerController>());
            await s.Until(() => layers[0].volume > 0.75f, 60f); // the mask moment holds the Tense layer for a while
            await s.Put(new Vector3(-18.5f, 0f, 23.5f), 90f);
            s.Film.Start("aud.layers");
            await s.Sec(3.5f, () => s.Walk(Vector3.right));
            var listener = guard.GetComponentInChildren<INoiseListener>();
            listener.OnNoise(new NoiseEvent(guard.transform.position + guard.transform.forward * 3f, 10f, NoiseType.Resonator, null));
            await s.Sec(5f, () => s.Walk(Vector3.right));
            alert.RaiseGeneralAlarm(30f);
            await s.Sec(6f, () => s.Walk(Vector3.right, s.Player.position.x < 20f));
            s.Pad.Stop();
            s.Film.Start("aud.sliders");
            await Sec(0.6f);
            await s.Press(GamepadButton.Start, 0.5f);
            Object.FindFirstObjectByType<SettingsMenuView>().Open();
            await Sec(0.5f);
            await s.FocusOn("music", pause: 0.3f);
            for (int i = 0; i < 9; i++) await s.Press(GamepadButton.DpadLeft, 0.2f);
            await Sec(0.8f);
            for (int i = 0; i < 9; i++) await s.Press(GamepadButton.DpadRight, 0.2f);
            await Sec(1f);
            s.Film.Stop();
        }
    }
}
