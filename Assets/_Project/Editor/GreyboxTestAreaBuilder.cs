// Builds a small grey-box test yard for tuning the player and camera:
// floor, walkable 45° ramp, too-steep 55° ramp, stairs, jump boxes, a narrow corridor (camera collision)
// and a low tunnel (crouch + "cannot stand up" check). All pieces are static, on the Environment layer.
// It sits at x = -100, away from the level, switched off and tagged EditorOnly (never in a build).
// To use it: enable PlayerTestArea and move the Player onto it. Skipped if it already exists.
using UnityEngine;
using UnityEngine.SceneManagement;
using static Axiom.EditorTools.GreyboxKit;

namespace Axiom.EditorTools
{
    public static class GreyboxTestAreaBuilder
    {
        private const string RootName = "PlayerTestArea";
        private static readonly Vector3 RootPosition = new Vector3(-100f, 0f, 0f);

        public static void Build()
        {
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
                if (root.name == RootName) return;

            Init();
            GameObject areaGo = EditorAssetUtils.FindOrCreateRoot(RootName);
            areaGo.tag = "EditorOnly";
            Transform area = areaGo.transform;
            area.position = RootPosition;

            Floor(area, "Floor", new Vector3(0f, -0.5f, 10f), new Vector3(60f, 1f, 60f), Dark);

            RampWithLanding(area, "Ramp_45_Walkable", x: 8f, startZ: 4f, angle: 45f, length: 5f);
            RampWithLanding(area, "Ramp_55_TooSteep", x: 13f, startZ: 4f, angle: 55f, length: 5f);
            Stairs(area, x: -7f, startZ: 4f, steps: 10, rise: 0.25f, depth: 0.4f);

            Block(area, "JumpBox_0.8m", new Vector3(2f, 0.4f, 8f), new Vector3(1.5f, 0.8f, 1.5f), Stone);
            Block(area, "JumpBox_1.6m", new Vector3(4f, 0.8f, 8f), new Vector3(1.5f, 1.6f, 1.5f), Stone);

            // Narrow corridor, 1.4 m wide: turn the camera here to show it never goes through walls.
            Block(area, "Corridor_WallLeft", new Vector3(-14.95f, 1.5f, 10f), new Vector3(0.5f, 3f, 10f), Stone);
            Block(area, "Corridor_WallRight", new Vector3(-13.05f, 1.5f, 10f), new Vector3(0.5f, 3f, 10f), Stone);
            Block(area, "Corridor_Roof", new Vector3(-14f, 3.25f, 10f), new Vector3(2.4f, 0.5f, 10f), Stone);

            // Low tunnel, 1.3 m high: only passable while crouching (crouch height 1.1 m).
            Block(area, "Tunnel_WallLeft", new Vector3(19.25f, 0.65f, 10f), new Vector3(0.5f, 1.3f, 6f), Stone);
            Block(area, "Tunnel_WallRight", new Vector3(20.75f, 0.65f, 10f), new Vector3(0.5f, 1.3f, 6f), Stone);
            Block(area, "Tunnel_Roof", new Vector3(20f, 1.55f, 10f), new Vector3(2f, 0.5f, 6f), Stone);

            // A few pillars near the start for quick camera-collision checks.
            Block(area, "Pillar_A", new Vector3(-3f, 2f, -3f), new Vector3(1f, 4f, 1f), Stone);
            Block(area, "Pillar_B", new Vector3(3f, 2f, -3f), new Vector3(1f, 4f, 1f), Stone);

            areaGo.SetActive(false);
        }

        private static void RampWithLanding(Transform parent, string name, float x, float startZ, float angle, float length)
        {
            Ramp(parent, name, new Vector3(x, 0f, startZ), angle, length, 3f, Stone);
            float topHeight = length * Mathf.Sin(angle * Mathf.Deg2Rad);
            float topZ = startZ + length * Mathf.Cos(angle * Mathf.Deg2Rad);
            Floor(parent, name + "_Landing", new Vector3(x, topHeight * 0.5f, topZ + 1.5f), new Vector3(3f, topHeight, 3f), Dark);
        }

        private static void Stairs(Transform parent, float x, float startZ, int steps, float rise, float depth)
        {
            for (int i = 0; i < steps; i++)
            {
                float height = rise * (i + 1);
                Floor(parent, $"Stair_{i:00}", new Vector3(x, height * 0.5f, startZ + depth * (i + 0.5f)),
                    new Vector3(3f, height, depth), Stone);
            }
            float top = rise * steps;
            Floor(parent, "Stairs_Landing", new Vector3(x, top * 0.5f, startZ + depth * steps + 1.5f), new Vector3(3f, top, 3f), Dark);
        }
    }
}
