// VISION TABLE CHECK — measures how fast a guard notices the player, in Play. Menu: AXIOM/Debug/Measure Vision Table.
// For every row of the table in docs/INNOVATION_PLAN.md (I2) it puts the player on a lit or a dark spot of the Courtyard,
// moves him with the virtual gamepad (walking, sprinting and crouching in small circles, so his real speed and stance
// count) and holds one guard at a fixed distance and angle. The guard's own VisionSensor and SuspicionMeter then run as
// in the game; the brains are switched off so that nobody reacts. It logs the seconds to suspicion 0.3 and 1.0.
// Editor-only; stop Play afterwards.
using System.Collections.Generic;
using Axiom.AI.Guard;
using Axiom.EditorTools.Autoplay;
using Axiom.Player;
using Axiom.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.LowLevel;

namespace Axiom.EditorTools
{
    public static class VisionTableCheck
    {
        private enum Motion { CrouchStill, Crouch, Walk, Sprint }

        private readonly struct Row
        {
            public readonly string Name;
            public readonly bool Lit;
            public readonly Motion Motion;
            public readonly float Angle, Distance, Suspicious, Chase;

            public Row(string name, bool lit, Motion motion, float angle, float distance, float suspicious, float chase)
            {
                Name = name; Lit = lit; Motion = motion; Angle = angle; Distance = distance; Suspicious = suspicious; Chase = chase;
            }
        }

        // Expected seconds: 0.3 / v and 1 / v with v = k · G · A · I · H · D (k 0.9, range 16 m).
        private static readonly Row[] Rows =
        {
            new Row("lit, walking, 3 m", true, Motion.Walk, 0f, 3f, 0.3f, 1.2f),
            new Row("lit, walking, 10 m", true, Motion.Walk, 0f, 10f, 0.5f, 1.8f),
            new Row("dark, walking, 5 m", false, Motion.Walk, 0f, 5f, 1.1f, 3.5f),
            new Row("dark, walking, 8 m", false, Motion.Walk, 0f, 8f, 1.3f, 4.2f),
            new Row("dark, sprinting, 10 m", false, Motion.Sprint, 0f, 10f, 1.1f, 3.7f),
            new Row("dark, crouching, 8 m", false, Motion.Crouch, 0f, 8f, 2.5f, 8.5f),
            new Row("dark, crouched still, 8 m", false, Motion.CrouchStill, 0f, 8f, 4.2f, 14.1f),
            new Row("lit, walking past at 70 deg, 4 m", true, Motion.Walk, 70f, 4f, 1.2f, 4.0f),
        };

        private const float WarmUp = 1.2f, GiveUp = 20f;

        private static AutoplayPad pad;
        private static GuardBrain guard;
        private static StealthTarget target;
        private static CharacterController body;
        private static PlayerStance stance;
        private static int row, frame;
        private static float started, suspiciousAt;
        private static Vector3 spot, guardSide;
        private static float nextStanceTap, lightSum, visibilitySum;
        private static int samples;

        [MenuItem("AXIOM/Debug/Measure Vision Table")]
        private static void Run()
        {
            foreach (GuardBrain brain in Object.FindObjectsByType<GuardBrain>(FindObjectsSortMode.None)) brain.enabled = false;
            foreach (SearchlightDetector beam in Object.FindObjectsByType<SearchlightDetector>(FindObjectsSortMode.None)) beam.enabled = false; // it would sweep over the dark spots
            guard = GameObject.Find("Guard_Courtyard_A").GetComponent<GuardBrain>();
            guard.GetComponent<NavMeshAgent>().enabled = false;
            target = Object.FindFirstObjectByType<StealthTarget>();
            body = target.GetComponent<CharacterController>();
            stance = target.GetComponent<PlayerStance>();
            Object.FindFirstObjectByType<PlayerInputReader>().SetCutscene(false);
            pad = new AutoplayPad();
            row = -1;
            EditorApplication.update += Tick;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            Next();
        }

        private static void Next()
        {
            if (++row >= Rows.Length)
            {
                Debug.Log("[VISION] end of table");
                Stop();
                return;
            }
            if (!FindSpot(Rows[row], out spot, out guardSide))
            {
                Debug.LogWarning($"[VISION] {Rows[row].Name}: no free spot found");
                Next();
                return;
            }
            // Start on the rim of the circle, so that the whole circle lies round the checked spot.
            float radius = Speed(Rows[row].Motion) / (2f * Mathf.PI * Turns(Rows[row].Motion));
            body.enabled = false;
            target.transform.position = spot - Vector3.right * radius;
            body.enabled = true;
            started = Time.time;
            suspiciousAt = -1f;
            lightSum = visibilitySum = 0f;
            samples = 0;
        }

        private static float Speed(Motion motion) => motion switch { Motion.Sprint => 5.5f, Motion.Walk => 2.6f, Motion.Crouch => 2f, _ => 0f };

        private static float Turns(Motion motion) => motion == Motion.Sprint ? 0.5f : 0.35f; // circles per second

        // A NavMesh point with the wanted light, and a direction in which a guard at the row's distance sees all of the player.
        private static bool FindSpot(Row r, out Vector3 found, out Vector3 side)
        {
            for (float z = 28f; z <= 54f; z += 1f)
            for (float x = -20f; x <= 20f; x += 1f)
            {
                if (!NavMesh.SamplePosition(new Vector3(x, 0f, z), out NavMeshHit hit, 0.4f, NavMesh.AllAreas) || !Even(hit.position, r.Lit)) continue;
                for (int d = 0; d < 360; d += 30)
                {
                    side = Quaternion.Euler(0f, d, 0f) * Vector3.forward;
                    if (!Clear(hit.position, side * r.Distance)) continue;
                    found = hit.position;
                    return true;
                }
            }
            found = side = Vector3.zero;
            return false;
        }

        // Room for the small circles he walks, all of it with the same light.
        private static bool Even(Vector3 center, bool lit)
        {
            for (int d = 0; d < 360; d += 45)
            {
                Vector3 p = center + Quaternion.Euler(0f, d, 0f) * Vector3.forward * 2.2f;
                if (!NavMesh.SamplePosition(p, out NavMeshHit _, 0.3f, NavMesh.AllAreas) || NavMesh.Raycast(center, p, out _, NavMesh.AllAreas)) return false;
                if (!Mathf.Approximately(LightZone.LevelAt(p + Vector3.up), lit ? 1f : 0f)) return false;
            }
            return true;
        }

        private static bool Clear(Vector3 center, Vector3 offset)
        {
            int walls = LayerMask.GetMask("Environment", "VisionBlocker");
            for (int d = 0; d < 360; d += 45)
            {
                Vector3 p = center + Quaternion.Euler(0f, d, 0f) * Vector3.forward * 2f;
                foreach (float height in new[] { 0.2f, 1f, 1.7f })
                    if (Physics.Linecast(p + offset + Vector3.up * 1.7f, p + Vector3.up * height, walls)) return false;
            }
            return true;
        }

        private static void Tick()
        {
            Row r = Rows[row];
            float time = Time.time - started;
            bool crouch = r.Motion is Motion.Crouch or Motion.CrouchStill;
            if (stance.IsCrouching != crouch && Time.time > nextStanceTap)
            {
                nextStanceTap = Time.time + 0.6f;
                pad.Tap(GamepadButton.East);
            }
            if (r.Motion == Motion.CrouchStill) pad.Stop();
            else pad.Steer(Quaternion.Euler(0f, time * Turns(r.Motion) * 360f, 0f) * Vector3.forward, r.Motion == Motion.Sprint, Camera.main.transform);
            pad.Send();

            // The guard keeps the row's distance (from his eyes) and angle, wherever the player walks.
            Vector3 position = target.Position + guardSide * r.Distance;
            position.y = target.Position.y;
            guard.transform.SetPositionAndRotation(position, Quaternion.LookRotation(-guardSide) * Quaternion.Euler(0f, r.Angle, 0f));

            if (Time.frameCount == frame) return; // the editor can update more often than the game
            frame = Time.frameCount;
            if (time < WarmUp)
            {
                guard.Suspicion.Clear();
                return;
            }
            guard.Vision.Sense();
            guard.Suspicion.Tick(guard.Vision.Visibility, Time.deltaTime);
            lightSum += target.LightLevel;
            visibilitySum += guard.Vision.Visibility;
            samples++;
            float measured = time - WarmUp;
            if (suspiciousAt < 0f && guard.Suspicion.Value >= 0.3f) suspiciousAt = measured;
            if (guard.Suspicion.Value < 1f && measured < GiveUp) return;
            Debug.Log($"[VISION] {r.Name}: suspicious {suspiciousAt:0.0} s (expected {r.Suspicious:0.0}), chase {measured:0.0} s (expected {r.Chase:0.0}); " +
                      $"speed {target.Speed:0.0}, mean light {lightSum / samples:0.00}, mean visibility {visibilitySum / samples:0.00}");
            Next();
        }

        private static void Stop()
        {
            EditorApplication.update -= Tick;
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            pad?.Dispose();
            pad = null;
        }

        private static void OnPlayModeChanged(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.ExitingPlayMode && pad != null) Stop();
        }

        [MenuItem("AXIOM/Debug/Measure Vision Table", true)]
        private static bool OnlyInPlayMode() => Application.isPlaying && pad == null;
    }
}
