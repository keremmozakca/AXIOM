// BODY HIDING CHECK — Play mode test of P3 with real gamepad input. Press Play in Academy, wait for the first objective, then run
// AXIOM/Debug/Check Body Hiding. It logs "[CHECK]" lines and takes pictures (Screenshots/LevelShots, 30_Drag_...):
//   a knocked-out guard is taken by the shoulders and pulled along the Grand Corridor to the canvas sheet; the hands stay on him,
//   the player goes backwards and slowly, the gadgets are blocked, the scraping can be heard; under the canvas nobody finds him;
//   a body in the light is found from afar, one in the dark only from close by; running lets go; stairs and a wall do no harm.
using System.Linq;
using Axiom.AI.Guard;
using Axiom.Core.Events;
using Axiom.Player;
using Axiom.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.LowLevel;
using static Axiom.EditorTools.PlayCheck;

namespace Axiom.EditorTools
{
    public static class BodyHidingCheck
    {
        [MenuItem("AXIOM/Debug/Check Body Hiding")]
        private static async void Run()
        {
            using var check = new PlayCheck();
            await check.Begin();
            var drag = check.Health.GetComponent<PlayerBodyDrag>();
            await UnderTheCanvas(check, drag);
            await DownTheStairs(check, drag);
            await LightAndDark(check);
        }

        [MenuItem("AXIOM/Debug/Check Body Hiding", true)]
        private static bool OnlyInPlayMode() => Application.isPlaying;

        // Edit mode: one picture of every canvas sheet, from a man's height, to judge where it lies.
        [MenuItem("AXIOM/Art/Capture Level Shots (Hiding Places)")]
        private static void Pictures()
        {
            int walls = LayerMask.GetMask("Environment");
            foreach (HidingPlace place in Object.FindObjectsByType<HidingPlace>(FindObjectsSortMode.None))
            {
                Vector3 sheet = place.transform.position + Vector3.up * 0.3f, best = sheet;
                for (int a = 0; a < 360; a += 30) // the side with the most room
                {
                    Vector3 way = Quaternion.Euler(-24f, a, 0f) * Vector3.forward;
                    float free = Physics.Raycast(sheet, way, out RaycastHit hit, 4.2f, walls) ? hit.distance - 0.3f : 4.2f;
                    if (free > Vector3.Distance(sheet, best)) best = sheet + way * free;
                }
                LevelShotsTool.Capture(($"43_{place.name}", best, sheet));
            }
        }

        // Lays a guard down at a point, as after a takedown, and puts the player beside his shoulders.
        internal static async Awaitable<GuardBody> LayDown(PlayCheck check, string name, Vector3 at, float yaw, bool playerToo = true)
        {
            GuardBrain guard = check.Only(name);
            guard.Agent.Warp(at);
            guard.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            await Seconds(0.2f);
            guard.GetComponent<GuardTakedownTarget>().TakeDown();
            await Seconds(2.4f);
            var body = guard.GetComponent<GuardBody>();
            if (!playerToo) return body;
            Vector3 side = guard.transform.right;
            DebugTeleportMenu.Teleport(body.GripPoint + side * 1.1f + Vector3.up * 0.05f, Quaternion.LookRotation(-side).eulerAngles.y);
            await Seconds(0.4f);
            return body;
        }

        internal static async Awaitable Grab(PlayCheck check, PlayerBodyDrag drag)
        {
            await Until(() => { if (!drag.IsDragging) check.Pad.Hold(GamepadButton.North); return drag.IsDragging; }, 3f);
            await Until(() => drag.Hold >= 1f, 3f);
            await Seconds(0.3f);
        }

        private static float HandGap(PlayerBodyDrag drag, Animator player)
        {
            float Gap(HumanBodyBones hand)
            {
                Vector3 p = player.GetBoneTransform(hand).position;
                return Mathf.Min(Vector3.Distance(p, drag.Body.LeftArm.position), Vector3.Distance(p, drag.Body.RightArm.position));
            }
            return Mathf.Max(Gap(HumanBodyBones.LeftHand), Gap(HumanBodyBones.RightHand));
        }

        private static async Awaitable UnderTheCanvas(PlayCheck check, PlayerBodyDrag drag)
        {
            var interactor = drag.GetComponent<PlayerInteractor>();
            var input = drag.GetComponent<PlayerInputReader>();
            var animator = drag.GetComponentInChildren<Animator>();
            HidingPlace sheet = HidingPlace.All.First(p => p.name == "Canvas_GrandCorridor");
            Photo("Drag_Sheet", sheet.transform.position + Vector3.forward * 1.6f, sheet.transform.position, 2f);

            GuardBody body = await LayDown(check, "Guard_GrandCorridor", new Vector3(-9f, 0f, 23.5f), 90f);
            Report("a knocked-out guard can be taken", ReferenceEquals(interactor.Focused, body), $"(focused: {interactor.Focused?.PromptKey ?? "nothing"})");
            Screen("Drag_Prompt");
            await Seconds(0.3f);
            await Grab(check, drag);
            Report("he takes hold of him", drag.IsDragging && check.Stance.IsCrouching && drag.Prompt == "prompt.drop_body",
                $"(prompt {drag.Prompt}, hands {HandGap(drag, animator):0.00} m from his arms)");
            Photo("Drag_Hold", check.Player.position, body.FeetPoint);
            await Settle();

            int scrapes = 0;
            var noises = AssetDatabase.LoadAssetAtPath<NoiseEventChannel>("Assets/_Project/Data/Events/NoiseChannel.asset");
            void OnNoise(NoiseEvent noise) { if (noise.Type == NoiseType.Drag) scrapes++; }
            noises.Raised += OnNoise;
            check.Pad.Aim = true;
            Vector3 start = check.Player.position;
            float from = Time.time, worstHand = 0f, worstLength = 0f, backwards = 0f, speed = 0f;
            float length = Vector3.Distance(Flat(body.FeetPoint), Flat(body.GripPoint));
            bool aimed = false, pictured = false;
            var motor = drag.GetComponent<PlayerMotor>();
            while (drag.IsDragging && drag.Prompt != "prompt.hide_body" && Time.time - from < 20f)
            {
                check.Pad.Steer(Flat(sheet.transform.position + Vector3.forward * 0.9f - check.Player.position), false, Camera.main.transform);
                await Awaitable.NextFrameAsync();
                if (!drag.IsDragging) break;
                aimed |= input.AimHeld;
                if (Time.time - from < 2f) continue;
                speed = Mathf.Max(speed, motor.CurrentSpeed);
                worstHand = Mathf.Max(worstHand, HandGap(drag, animator));
                worstLength = Mathf.Max(worstLength, Mathf.Abs(Vector3.Distance(Flat(body.FeetPoint), Flat(body.GripPoint)) - length));
                backwards = Mathf.Max(backwards, Vector3.Angle(check.Player.forward, -motor.HorizontalVelocity));
                if (pictured || Time.time - from < 3f) continue;
                pictured = true;
                Photo("Drag_Walk", check.Player.position, body.FeetPoint);
                Screen("Drag_Walk");
                await Settle();
            }
            check.Pad.Stop();
            check.Pad.Aim = false;
            noises.Raised -= OnNoise;
            Report("he pulls him to the canvas sheet", drag.Prompt == "prompt.hide_body",
                $"({Vector3.Distance(start, check.Player.position):0.0} m in {Time.time - from:0.0} s, top speed {speed:0.00} m/s, {scrapes} scraping noises)");
            Report("backwards, with his hands on him", worstHand < 0.2f && backwards < 25f && speed < 1.6f,
                $"(hands at most {worstHand:0.00} m off, faces at most {backwards:0} degrees past the body, its length changes by {worstLength:0.00} m)");
            Report("no gadget while he drags", !aimed && scrapes > 3, $"(aiming {aimed})");
            Screen("Drag_HidePrompt");
            await Seconds(0.3f);

            await Until(() => { if (drag.IsDragging) check.Pad.Hold(GamepadButton.North); return !drag.IsDragging; }, 4f);
            await Seconds(1.2f);
            bool shown = body.GetComponentsInChildren<Renderer>().Any(r => r.enabled);
            Report("under the canvas he is gone", body.IsHidden && !sheet.IsFree && !shown && !GuardTakedownTarget.UnreportedBodies.Contains(body.GetComponent<GuardTakedownTarget>()),
                $"(hidden {body.IsHidden}, still drawn {shown}, crouched {check.Stance.IsCrouching})");
            Photo("Drag_Hidden", sheet.transform.position + Vector3.forward * 1.6f, sheet.transform.position, 2f);

            GuardBrain witness = check.Only("Guard_EastCorridor");
            DebugTeleportMenu.Teleport(new Vector3(8f, 0.05f, -4f), 0f); // away, into the dormitory
            witness.Agent.Warp(sheet.transform.position + new Vector3(3f, 0f, 1.5f));
            witness.transform.rotation = Quaternion.LookRotation(Flat(sheet.transform.position - witness.transform.position));
            await Seconds(1.5f);
            Report("a guard right beside the sheet notices nothing", witness.IsCalm, $"({witness.CurrentStateName})");
        }

        // From the Library's north gallery down the west stairs: the body lies along the steps; running lets go.
        private static async Awaitable DownTheStairs(PlayCheck check, PlayerBodyDrag drag)
        {
            var stairsTop = new Vector3(-12f, LibraryBuilder.GalleryHeight, 82.5f);
            GuardBody body = await LayDown(check, "Guard_Library_Archivist", stairsTop, 90f);
            await Grab(check, drag);
            var path = new NavMeshPath();
            NavMesh.CalculatePath(check.Player.position, new Vector3(-10.5f, 0f, 57.5f), NavMesh.AllAreas, path);
            float from = Time.time, lowest = 99f;
            bool pictured = false;
            for (int corner = 1; corner < path.corners.Length && drag.IsDragging && Time.time - from < 40f;)
            {
                Vector3 to = Flat(path.corners[corner] - check.Player.position);
                if (to.magnitude < 0.5f) { corner++; continue; }
                check.Pad.Steer(to, false, Camera.main.transform);
                await Awaitable.NextFrameAsync();
                lowest = Mathf.Min(lowest, check.Player.position.y);
                if (pictured || check.Player.position.y > LibraryBuilder.GalleryHeight * 0.5f) continue;
                pictured = true;
                Photo("Drag_Stairs", check.Player.position, body.FeetPoint, 3.2f);
                await Settle();
            }
            check.Pad.Stop();
            Report("he gets him down the stairs", drag.IsDragging && lowest < 0.3f,
                $"({path.corners.Length} corners, player at height {check.Player.position.y:0.0} m, feet at {body.FeetPoint.y:0.0} m, {Time.time - from:0.0} s, at {check.Player.position}, let go because: {drag.LetGoBecause ?? "-"})");
            if (!drag.IsDragging) return;
            Vector3 lies = body.GripPoint;
            await Until(() => { check.Pad.Steer(Vector3.back, true, Camera.main.transform); return !drag.IsDragging; }, 2f);
            await Seconds(0.8f);
            check.Pad.Stop();
            Report("running lets go", !drag.IsDragging && Vector3.Distance(lies, body.GripPoint) < 0.8f && Vector3.Distance(check.Player.position, body.GripPoint) > 2f,
                $"(the body moved {Vector3.Distance(lies, body.GripPoint):0.0} m, the player is {Vector3.Distance(check.Player.position, body.GripPoint):0.0} m away)");
            Photo("Drag_Dropped", body.GripPoint, body.FeetPoint);
        }

        // The same guard, the same distance: a body in lamp light is found, one in the dark is not, until he comes close.
        private static async Awaitable LightAndDark(PlayCheck check)
        {
            DebugTeleportMenu.Teleport(new Vector3(8f, 0.05f, -4f), 0f);
            GuardBrain witness = check.Guards.First(g => g.name == "Guard_Courtyard_B");
            GuardProfile profile = witness.Profile;
            float far = profile.visionRange * (1f + profile.darkRangeMultiplier) * 0.5f, near = profile.visionRange * profile.darkRangeMultiplier * 0.7f;
            foreach ((string name, bool lit) in new[] { ("Guard_Courtyard_A", true), ("Guard_Courtyard_Tower", false) })
            {
                if (!FindSpot(lit, far, out Vector3 spot, out Vector3 eye))
                {
                    Report($"a place in the {(lit ? "light" : "dark")}", false, "(none found in the Courtyard)");
                    continue;
                }
                GuardBody body = await LayDown(check, name, spot, 0f, playerToo: false);
                var target = body.GetComponent<GuardTakedownTarget>();
                bool isLit = LightZone.IsLit(target.Position + Vector3.up * 0.3f);
                bool fromFar = await Finds(check, witness, target, eye);
                bool fromNear = fromFar || await Finds(check, witness, target, target.Position + Flat(eye - target.Position).normalized * near);
                Report(lit ? "a body in the light is found from afar" : "a body in the dark is only found from close by",
                    isLit == lit && fromFar == lit && fromNear, $"(lit {isLit}; at {far:0.0} m found {fromFar}, at {near:0.0} m found {fromNear}; laid at {spot}, lies at {target.Position}, zones there {LightZone.All.Count(z => z.Contains(spot + Vector3.up * 0.3f))}/{LightZone.All.Count})");
            }
        }

        private static async Awaitable<bool> Finds(PlayCheck check, GuardBrain witness, GuardTakedownTarget body, Vector3 from)
        {
            check.Only(witness.name);
            witness.enabled = false; // he stands and looks; only his body detector works
            witness.Agent.ResetPath();
            witness.Agent.Warp(from);
            witness.transform.rotation = Quaternion.LookRotation(Flat(body.Position - from));
            return await Until(() => !GuardTakedownTarget.UnreportedBodies.Contains(body), 1.2f) < 1.2f;
        }

        // A spot of the wanted light with a free line to a standing place `distance` away.
        private static bool FindSpot(bool lit, float distance, out Vector3 spot, out Vector3 eye)
        {
            int walls = LayerMask.GetMask("Environment", "VisionBlocker");
            for (float x = -18f; x <= 20f; x += 1f)
            for (float z = 28f; z <= 54f; z += 1f)
            {
                spot = new Vector3(x, 0f, z);
                bool Same(Vector3 p) => lit ? SteadyLight(p + Vector3.up * 0.3f) : !LightZone.IsLit(p + Vector3.up * 0.3f);
                if (!Same(spot) || !Same(spot + Vector3.back * 1.5f) || !Same(spot + Vector3.forward) || !Free(spot)) continue;
                for (int a = 0; a < 360; a += 30)
                {
                    eye = spot + Quaternion.Euler(0f, a, 0f) * Vector3.forward * distance;
                    if (eye.x > -18f && eye.x < 20f && eye.z > 28f && eye.z < 54f && Free(eye) &&
                        !Physics.Linecast(eye + Vector3.up * 1.65f, spot + Vector3.up * 0.2f, walls) &&
                        !Physics.Linecast(eye + Vector3.up * 1.65f, spot + Vector3.back * 1.5f + Vector3.up * 0.2f, walls)) return true;
                }
            }
            spot = eye = Vector3.zero;
            return false;
        }

        // A lamp, not the searchlight or a guard's lantern: those move on.
        private static bool SteadyLight(Vector3 point) => LightZone.LevelAt(point) >= 1f && LightZone.All.Any(z => z.Contains(point) &&
            z.GetComponentInParent<GuardBrain>() == null && z.GetComponentInParent<SearchlightSweep>() == null);

        private static bool Free(Vector3 point) => NavMesh.SamplePosition(point, out NavMeshHit hit, 0.3f, NavMesh.AllAreas) &&
            NavMesh.FindClosestEdge(hit.position, out NavMeshHit edge, NavMesh.AllAreas) && edge.distance > 1f;
    }
}
