// PLAY CHECK — what the Play mode checks of the takedown and the gadgets share (Editor only): the "[CHECK]" lines, waiting for
// a condition, a virtual gamepad for the real input chain (AutoplayPad), one guard at a time and pictures.
using System;
using System.Linq;
using System.Reflection;
using Axiom.AI.Guard;
using Axiom.Core.Objectives;
using Axiom.EditorTools.Autoplay;
using Axiom.Gadgets;
using Axiom.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using Object = UnityEngine.Object;

namespace Axiom.EditorTools
{
    public sealed class PlayCheck : IDisposable
    {
        public readonly AutoplayPad Pad = new AutoplayPad();
        // The inactive ones too: some guards are switched off while the opening film plays.
        public readonly GuardBrain[] Guards = Object.FindObjectsByType<GuardBrain>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        public readonly PlayerHealth Health = Object.FindFirstObjectByType<PlayerHealth>();
        public readonly GadgetBelt Belt;
        public readonly PlayerStance Stance;

        public Transform Player => Health.transform;

        public PlayCheck()
        {
            Belt = Health.GetComponent<GadgetBelt>();
            Stance = Health.GetComponent<PlayerStance>();
            EditorApplication.update += Pad.Send;
        }

        public void Dispose()
        {
            EditorApplication.update -= Pad.Send;
            Pad.Dispose();
            Time.timeScale = 1f;
            Debug.Log("[CHECK] end of report");
        }

        // Past the book and the mask: AXIOM on the loose, with the Mesmer Lens.
        public async Awaitable Begin()
        {
            // The prologue's cameras must be gone: the player aims where the camera looks.
            var prologue = Object.FindFirstObjectByType<Axiom.Story.PrologueDirector>();
            for (int i = 0; i < 20 && prologue != null && prologue.IsPlaying; i++)
            {
                Pad.Tap(GamepadButton.South);
                await Seconds(0.5f);
            }
            var objectives = Object.FindFirstObjectByType<ObjectiveManager>();
            objectives.Complete(objectives.Current);
            await Seconds(0.5f);
            objectives.Complete(objectives.Current);
            await Seconds(4f);
            foreach (GuardBrain guard in Guards) guard.enabled = false;
        }

        // Only these guards are awake; the others stand still and see nothing.
        public GuardBrain Only(string name)
        {
            foreach (GuardBrain guard in Guards) guard.enabled = guard.name == name;
            return Guards.First(g => g.name == name);
        }

        public async Awaitable Crouch(bool wanted)
        {
            for (int i = 0; i < 4 && Stance.IsCrouching != wanted; i++)
            {
                Pad.Tap(GamepadButton.East);
                await Seconds(0.5f);
            }
        }

        public void Heal() => typeof(PlayerHealth).GetProperty("Current", BindingFlags.Instance | BindingFlags.Public).SetValue(Health, Health.Max);

        public static Awaitable Seconds(float seconds) => Awaitable.WaitForSecondsAsync(seconds);

        public static async Awaitable<float> Until(Func<bool> condition, float longest)
        {
            float t = 0f;
            for (; t < longest && !condition(); t += Time.deltaTime) await Awaitable.NextFrameAsync();
            return t;
        }

        // Taking a picture holds the game up for a moment and the next frame counts as a long one. Call this before measuring
        // or waiting for a short time.
        public static async Awaitable Settle()
        {
            for (int i = 0; i < 4; i++) await Awaitable.NextFrameAsync();
        }

        public static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

        public static void Report(string what, bool ok, string details) => Debug.Log($"[CHECK] {what}: {(ok ? "ok" : "FAILED")} {details}");

        // What the player sees, with the HUD (the Game view, at the end of this frame).
        public static void Screen(string name) => ScreenCapture.CaptureScreenshot($"Screenshots/LevelShots/30_Screen_{name}.png");

        // From the side and from behind the shoulder of `from`, both looking at the point between the two.
        public static void Photo(string name, Vector3 from, Vector3 to, float distance = 2.6f)
        {
            Vector3 middle = (from + to) * 0.5f + Vector3.up * 0.9f;
            Vector3 along = Flat(to - from).normalized, side = Vector3.Cross(Vector3.up, along);
            LevelShotsTool.Capture(($"30_{name}_Side", middle + side * distance + Vector3.up * 0.4f, middle),
                ($"30_{name}_Back", middle - along * distance + side * 0.9f + Vector3.up * 0.7f, middle));
        }
    }
}
