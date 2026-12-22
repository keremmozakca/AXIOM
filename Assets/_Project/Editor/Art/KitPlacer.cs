// Building blocks for laying out levels with the gothic kit (used by the zone builders in Editor/Greybox).
//   Module   : one kit prefab instance (wall, column, pier ...), static on the Environment layer.
//   WallRun  : fills a straight span with wall modules. It picks the module count that keeps the scale
//              closest to 1 and stretches them slightly to fit (35.5 m -> 9 modules of 3.94 m), so any
//              grey-box length can be kept without a visible seam.
//   Box      : a textured box for pieces the kit has no module for (tiers, ramps, desks, fountain, hedges).
//              Its mesh is generated at the real size with UVs in kit units (2 m per repeat), so textures
//              never stretch; meshes are shared assets in Art/Models/Generated, one per size.
// Anything that is not a floor gets a NavMeshModifier "Not Walkable", so NPCs never pick a point on a roof.
using System.Collections.Generic;
using System.Globalization;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class KitPlacer
    {
        private const string MeshFolder = "Assets/_Project/Art/Models/Generated";
        private const string MaterialFolder = "Assets/_Project/Art/Materials/Architecture";
        private const float UvTile = 2f;
        private const float ModuleLength = 4f;
        private const int NotWalkableArea = 1;

        private static readonly Dictionary<string, Material> Materials = new();

        public static void Init()
        {
            ArchitectureKitBuilder.BuildPrefabs(ArchitectureKitBuilder.BuildMaterials());
            Materials.Clear();
            if (!AssetDatabase.IsValidFolder(MeshFolder))
                AssetDatabase.CreateFolder("Assets/_Project/Art/Models", "Generated");
        }

        public static Material Mat(string surface)
        {
            if (Materials.TryGetValue(surface, out Material cached)) return cached;
            var material = AssetDatabase.LoadAssetAtPath<Material>($"{MaterialFolder}/M_Arch_{surface}.mat");
            if (material == null) Debug.LogError($"[AXIOM] Missing kit material M_Arch_{surface}");
            Materials[surface] = material;
            return material;
        }

        public static GameObject Module(Transform parent, string prefab, Vector3 localPosition, float yaw,
            Vector3? scale = null, string name = null)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(ArchitectureKitBuilder.Load(prefab), parent);
            if (name != null) go.name = name;
            go.transform.localPosition = localPosition;
            go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            go.transform.localScale = scale ?? Vector3.one;
            NotWalkable(go);
            return go;
        }

        // A wall from `from` to `to` (local, bottom of the wall, along X or Z; both faces of a module look the
        // same, so direction does not matter). `modules` picks the prefab for each slot from (index, count).
        public static void WallRun(Transform parent, string name, Vector3 from, Vector3 to,
            System.Func<int, int, string> modules, float yawOffset = 0f)
        {
            Vector3 span = to - from;
            float length = span.magnitude;
            int count = Mathf.Max(1, BestCount(length));
            float stretch = length / (count * ModuleLength);
            float yaw = (Mathf.Abs(span.x) >= Mathf.Abs(span.z) ? 0f : 90f) + yawOffset; // offset: one-sided modules
            Vector3 step = span / count;
            for (int i = 0; i < count; i++)
                Module(parent, modules(i, count), from + step * (i + 0.5f), yaw, new Vector3(stretch, 1f, 1f), $"{name}_{i}");
        }

        public static System.Func<int, int, string> All(string prefab) => (_, _) => prefab;

        // How many modules WallRun puts on a run of this length (for placing things at its joints).
        public static int ModuleCount(float length) => Mathf.Max(1, BestCount(length));

        // Count whose module length is closest to 4 m on a log scale (3.33 m and 5 m are equally far).
        private static int BestCount(float length)
        {
            int low = Mathf.Max(1, Mathf.FloorToInt(length / ModuleLength));
            int high = low + 1;
            float lowError = Mathf.Abs(Mathf.Log(length / (low * ModuleLength)));
            float highError = Mathf.Abs(Mathf.Log(length / (high * ModuleLength)));
            return lowError <= highError ? low : high;
        }

        public static GameObject Box(Transform parent, string name, Vector3 localPosition, Vector3 size, string surface,
            Quaternion? localRotation = null, bool walkable = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localRotation = localRotation ?? Quaternion.identity;
            go.layer = LayerMask.NameToLayer("Environment");
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.ContributeGI | StaticEditorFlags.OccluderStatic |
                StaticEditorFlags.OccludeeStatic | StaticEditorFlags.BatchingStatic | StaticEditorFlags.ReflectionProbeStatic);
            go.AddComponent<MeshFilter>().sharedMesh = BoxMesh(size);
            go.AddComponent<MeshRenderer>().sharedMaterial = Mat(surface);
            go.AddComponent<BoxCollider>().size = size;
            if (!walkable) NotWalkable(go);
            return go;
        }

        // A moving or gameplay piece (lever handle, gate panel): textured box mesh only. Not static, no collider,
        // default layer; the caller adds what it needs.
        public static GameObject Prop(Transform parent, string name, Vector3 localPosition, Vector3 size, string surface)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.AddComponent<MeshFilter>().sharedMesh = BoxMesh(size);
            go.AddComponent<MeshRenderer>().sharedMaterial = Mat(surface);
            return go;
        }

        public static GameObject Floor(Transform parent, string name, Vector3 localPosition, Vector3 size, string surface) =>
            Box(parent, name, localPosition, size, surface, null, walkable: true);

        // Same contract as GreyboxKit.Ramp: the top surface starts at bottomEdge and rises along +Z by `angle`.
        public static GameObject Ramp(Transform parent, string name, Vector3 bottomEdge, float angle, float length,
            float width, string surface, float thickness = 0.5f)
        {
            Quaternion rotation = Quaternion.Euler(-angle, 0f, 0f);
            Vector3 topCenter = bottomEdge + rotation * Vector3.forward * (length * 0.5f);
            Vector3 center = topCenter - rotation * Vector3.up * (thickness * 0.5f);
            return Box(parent, name, center, new Vector3(width, thickness, length), surface, rotation, walkable: true);
        }

        private static void NotWalkable(GameObject go)
        {
            var modifier = go.AddComponent<NavMeshModifier>();
            modifier.overrideArea = true;
            modifier.area = NotWalkableArea;
        }

        private static Mesh BoxMesh(Vector3 size)
        {
            string key = string.Format(CultureInfo.InvariantCulture, "Box_{0:0.###}x{1:0.###}x{2:0.###}", size.x, size.y, size.z);
            string path = $"{MeshFolder}/{key}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null) return existing;

            Vector3 h = size * 0.5f;
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();
            // Each face: normal, and the two in-plane axes (u, v) that its corners span.
            (Vector3 n, Vector3 u, Vector3 v)[] faces =
            {
                (Vector3.right, Vector3.forward, Vector3.up), (Vector3.left, Vector3.back, Vector3.up),
                (Vector3.up, Vector3.right, Vector3.forward), (Vector3.down, Vector3.right, Vector3.back),
                (Vector3.forward, Vector3.left, Vector3.up), (Vector3.back, Vector3.right, Vector3.up),
            };
            foreach (var (n, u, v) in faces)
            {
                int start = vertices.Count;
                foreach (Vector2 corner in new[] { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(1, 1), new Vector2(-1, 1) })
                {
                    Vector3 p = Vector3.Scale(n + u * corner.x + v * corner.y, h);
                    vertices.Add(p);
                    normals.Add(n);
                    uvs.Add(new Vector2(Vector3.Dot(p, u), Vector3.Dot(p, v)) / UvTile);
                }
                triangles.AddRange(new[] { start, start + 2, start + 1, start, start + 3, start + 2 });
            }

            var mesh = new Mesh { name = key };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            Unwrapping.GenerateSecondaryUVSet(mesh); // lightmap UVs
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }
    }
}
