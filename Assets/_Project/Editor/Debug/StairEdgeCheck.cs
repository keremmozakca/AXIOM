// STAIR EDGE CHECK — can the player walk onto a flight of stairs from its side, where it is lower than one step?
// Menu: AXIOM/Debug/Check Stair Edges (Play mode). He walks at every flight in the scene from both sides, without jumping.
// Then two things that must stay as they are: he slides down a slope that is too steep, and he falls off a high edge.
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class StairEdgeCheck
    {
        private const float StartOutside = 0.6f, EndInside = 0.4f; // metres from the side of the flight
        private const float Longest = 2.5f, Allowed = 1f;          // seconds; walking the metre takes about 0.5 s

        [MenuItem("AXIOM/Debug/Check Stair Edges")]
        private static async void Run()
        {
            using var check = new PlayCheck();
            await check.Begin();
            Collider[] ramps = Object.FindObjectsByType<Collider>(FindObjectsSortMode.None)
                .Where(c => c.name.StartsWith("COL_Stairs_Ramp")).OrderBy(c => c.transform.parent.name).ToArray();
            foreach (Collider ramp in ramps)
                foreach (float side in new[] { -1f, 1f })
                    await WalkOn(check, ramp, side);
            await SteepSlope(check);
            await HighEdge(check);
        }

        private static async Awaitable WalkOn(PlayCheck check, Collider ramp, float side)
        {
            Bounds b = ramp.bounds;
            float uphill = HeightAt(ramp, b.center.x, b.max.z - 0.3f) > HeightAt(ramp, b.center.x, b.min.z + 0.3f) ? 1f : -1f;
            float footZ = uphill > 0f ? b.min.z : b.max.z;
            var times = new List<string>();
            bool ok = true;
            foreach (float height in new[] { 0.1f, 0.2f, 0.3f })
                foreach (float drift in new[] { 0f, 0.35f }) // straight at the side, and a little uphill
                {
                    float z = footZ + uphill * height * 2f; // the ramp rises 1 m in 2 m
                    float edge = side < 0f ? b.min.x : b.max.x;
                    var start = new Vector3(edge + side * StartOutside, b.min.y + 0.05f, z);
                    if (!IsFree(start)) continue;
                    Place(check, start);
                    await PlayCheck.Settle();
                    var direction = new Vector3(-side, 0f, uphill * drift);
                    float seconds = await Walk(check, direction, () => (check.Player.position.x - edge) * -side > EndInside, Longest);
                    ok &= seconds <= Allowed;
                    times.Add($"{height:0.0} m{(drift > 0f ? " slanting" : "")} {(seconds < Longest ? $"{seconds:0.00} s" : "STUCK")}");
                }
            if (times.Count > 0) PlayCheck.Report($"{ramp.transform.parent.name} from {(side < 0f ? "-X" : "+X")}", ok, string.Join(", ", times));
        }

        private static async Awaitable<float> Walk(PlayCheck check, Vector3 direction, System.Func<bool> arrived, float longest)
        {
            Transform camera = Camera.main.transform;
            float seconds = await PlayCheck.Until(() =>
            {
                check.Pad.Steer(direction, false, camera);
                return arrived();
            }, longest);
            check.Pad.Stop();
            await PlayCheck.Seconds(0.2f);
            return seconds;
        }

        // 55 degrees, above the 45 of the settings: standing on it he must slide down.
        private static async Awaitable SteepSlope(PlayCheck check)
        {
            GameObject slope = Block(new Vector3(0f, 100f, 0f), new Vector3(6f, 1f, 12f), Quaternion.Euler(55f, 0f, 0f));
            Place(check, new Vector3(0f, 101.9f, 0f));
            await PlayCheck.Seconds(0.8f);
            float down = 101.9f - check.Player.position.y;
            PlayCheck.Report("slides down a slope of 55 degrees", down > 2f, $"{down:0.0} m in 0.8 s");
            Object.Destroy(slope);
        }

        // His middle is just past the edge of a 3 m high block: he must not stay hanging on it.
        private static async Awaitable HighEdge(PlayCheck check)
        {
            GameObject floor = Block(new Vector3(0f, 96.5f, 0f), new Vector3(12f, 1f, 12f), Quaternion.identity);
            GameObject block = Block(new Vector3(0f, 98.5f, 0f), new Vector3(2f, 3f, 2f), Quaternion.identity);
            Place(check, new Vector3(1.23f, 100.05f, 0f));
            await PlayCheck.Seconds(1.2f);
            PlayCheck.Report("falls off the edge of a high block", check.Player.position.y < 98f, $"height {check.Player.position.y - 97f:0.0} m");
            Place(check, new Vector3(0f, 0.1f, 0f));
            Object.Destroy(floor);
            Object.Destroy(block);
        }

        private static GameObject Block(Vector3 centre, Vector3 size, Quaternion rotation)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.transform.SetPositionAndRotation(centre, rotation);
            block.transform.localScale = size;
            return block;
        }

        private static void Place(PlayCheck check, Vector3 position)
        {
            var controller = check.Player.GetComponent<CharacterController>();
            controller.enabled = false;
            check.Player.position = position;
            Physics.SyncTransforms();
            controller.enabled = true;
        }

        private static bool IsFree(Vector3 feet)
        {
            int mask = ~LayerMask.GetMask("Player", "Ignore Raycast");
            return !Physics.CheckCapsule(feet + Vector3.up * 0.45f, feet + Vector3.up * 1.4f, 0.32f, mask, QueryTriggerInteraction.Ignore)
                && Physics.Raycast(feet + Vector3.up * 0.3f, Vector3.down, 0.6f, mask, QueryTriggerInteraction.Ignore);
        }

        private static float HeightAt(Collider ramp, float x, float z) =>
            ramp.Raycast(new Ray(new Vector3(x, ramp.bounds.max.y + 1f, z), Vector3.down), out RaycastHit hit, 5f) ? hit.point.y : ramp.bounds.min.y;

        [MenuItem("AXIOM/Debug/Check Stair Edges", true)]
        private static bool OnlyInPlayMode() => Application.isPlaying;
    }
}
