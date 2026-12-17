// Builds a small grey-box test yard in the open scene for tuning the player and camera:
// floor, walkable 45° ramp, too-steep 55° ramp, stairs, jump boxes, a narrow corridor (camera collision)
// and a low tunnel (crouch + "cannot stand up" check). All pieces are static, on the Environment layer.
// Temporary: the real Amphitheatre and Courtyard grey-box replace it later. Skipped if it already exists.
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Axiom.EditorTools
{
    public static class GreyboxTestAreaBuilder
    {
        private const string RootName = "PlayerTestArea";
        private const string StoneMaterialPath = "Assets/_Project/Art/Materials/M_Greybox_Stone.mat";
        private const string DarkMaterialPath = "Assets/_Project/Art/Materials/M_Greybox_Dark.mat";

        private static Material stone;
        private static Material dark;
        private static int environmentLayer;

        public static void Build()
        {
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
                if (root.name == RootName) return;

            stone = EditorAssetUtils.LoadOrCreateLitMaterial(StoneMaterialPath, new Color32(0x8C, 0x82, 0x73, 0xFF));
            dark = EditorAssetUtils.LoadOrCreateLitMaterial(DarkMaterialPath, new Color32(0x5E, 0x56, 0x4B, 0xFF));
            environmentLayer = LayerMask.NameToLayer("Environment");

            Transform area = EditorAssetUtils.FindOrCreateRoot(RootName).transform;
            Block(area, "Floor", new Vector3(0f, -0.5f, 10f), new Vector3(60f, 1f, 60f), dark);

            Ramp(area, "Ramp_45_Walkable", x: 8f, startZ: 4f, angle: 45f, length: 5f);
            Ramp(area, "Ramp_55_TooSteep", x: 13f, startZ: 4f, angle: 55f, length: 5f);
            Stairs(area, x: -7f, startZ: 4f, steps: 10, rise: 0.25f, depth: 0.4f);

            Block(area, "JumpBox_0.8m", new Vector3(2f, 0.4f, 8f), new Vector3(1.5f, 0.8f, 1.5f), stone);
            Block(area, "JumpBox_1.6m", new Vector3(4f, 0.8f, 8f), new Vector3(1.5f, 1.6f, 1.5f), stone);

            // Narrow corridor, 1.4 m wide: turn the camera here to show it never goes through walls.
            Block(area, "Corridor_WallLeft", new Vector3(-14.95f, 1.5f, 10f), new Vector3(0.5f, 3f, 10f), stone);
            Block(area, "Corridor_WallRight", new Vector3(-13.05f, 1.5f, 10f), new Vector3(0.5f, 3f, 10f), stone);
            Block(area, "Corridor_Roof", new Vector3(-14f, 3.25f, 10f), new Vector3(2.4f, 0.5f, 10f), stone);

            // Low tunnel, 1.3 m high: only passable while crouching (crouch height 1.1 m).
            Block(area, "Tunnel_WallLeft", new Vector3(19.25f, 0.65f, 10f), new Vector3(0.5f, 1.3f, 6f), stone);
            Block(area, "Tunnel_WallRight", new Vector3(20.75f, 0.65f, 10f), new Vector3(0.5f, 1.3f, 6f), stone);
            Block(area, "Tunnel_Roof", new Vector3(20f, 1.55f, 10f), new Vector3(2f, 0.5f, 6f), stone);

            // A few pillars near the start for quick camera-collision checks.
            Block(area, "Pillar_A", new Vector3(-3f, 2f, -3f), new Vector3(1f, 4f, 1f), stone);
            Block(area, "Pillar_B", new Vector3(3f, 2f, -3f), new Vector3(1f, 4f, 1f), stone);
        }

        private static GameObject Block(Transform parent, string name, Vector3 position, Vector3 size, Material material,
            Quaternion? rotation = null)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.layer = environmentLayer;
            go.isStatic = true;
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(position, rotation ?? Quaternion.identity);
            go.transform.localScale = size;
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            return go;
        }

        // A tilted slab whose top surface starts at floor level (startZ) and rises along +Z, plus a landing at the top.
        private static void Ramp(Transform parent, string name, float x, float startZ, float angle, float length)
        {
            const float thickness = 0.5f;
            const float width = 3f;
            Quaternion rotation = Quaternion.Euler(-angle, 0f, 0f);
            Vector3 up = rotation * Vector3.up;
            Vector3 forward = rotation * Vector3.forward;

            Vector3 topCenter = new Vector3(x, 0f, startZ) + forward * (length * 0.5f);
            Block(parent, name, topCenter - up * (thickness * 0.5f), new Vector3(width, thickness, length), stone, rotation);

            float topHeight = length * Mathf.Sin(angle * Mathf.Deg2Rad);
            float topZ = startZ + length * Mathf.Cos(angle * Mathf.Deg2Rad);
            Block(parent, name + "_Landing", new Vector3(x, topHeight * 0.5f, topZ + 1.5f),
                new Vector3(width, topHeight, 3f), dark);
        }

        private static void Stairs(Transform parent, float x, float startZ, int steps, float rise, float depth)
        {
            for (int i = 0; i < steps; i++)
            {
                float height = rise * (i + 1);
                Block(parent, $"Stair_{i:00}", new Vector3(x, height * 0.5f, startZ + depth * (i + 0.5f)),
                    new Vector3(3f, height, depth), stone);
            }
            float top = rise * steps;
            Block(parent, "Stairs_Landing", new Vector3(x, top * 0.5f, startZ + depth * steps + 1.5f),
                new Vector3(3f, top, 3f), dark);
        }
    }
}
