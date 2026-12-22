// Edit-mode tool for REDESIGN_PLAN phase R4. Menu: AXIOM/Setup/27. Build Landscape (Forest and City).
// Rebuilds the "Landscape" root of Academy.unity: the land round the hilltop (LandscapeShape, 4 m grid in 64 m pieces,
// so what is behind the camera is skipped), the forest in the west (ForestBuilder) and the city in the east (CityBuilder).
// All of it is scenery: no colliders, not under "Level", so the NavMesh and the walls that keep the player on the
// hilltop do not change. Step 15 runs it after the level. Saves the scene. Safe to run again.
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Axiom.EditorTools
{
    public static class LandscapeSetupTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string MeshPath = "Assets/_Project/Art/Models/Generated/Landscape_Ground.asset";
        private const float Cell = 4f, TextureMetres = 5f;
        private const int PieceCells = 16;
        private const float West = -204f, South = -108f;
        private const int PiecesX = 7, PiecesZ = 5; // 448 x 320 m

        [MenuItem("AXIOM/Setup/27. Build Landscape (Forest and City)")]
        public static void Run()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            }
            LandscapeKitBuilder.Init();
            GameObject old = GameObject.Find("Landscape");
            if (old != null) Object.DestroyImmediate(old);
            Transform root = new GameObject("Landscape").transform;

            int triangles = BuildGround(GreyboxKit.Group(root, "Ground"));
            int trees = ForestBuilder.Build(GreyboxKit.Group(root, "Forest"));
            int buildings = CityBuilder.Build(GreyboxKit.Group(root, "City"));

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[AXIOM] Landscape built: ground {triangles / 1000} k triangles, {trees} trees and plants, {buildings} city buildings.");
        }

        private static int BuildGround(Transform group)
        {
            AssetDatabase.DeleteAsset(MeshPath);
            Mesh first = null;
            int triangles = 0;
            for (int px = 0; px < PiecesX; px++)
            for (int pz = 0; pz < PiecesZ; pz++)
            {
                Mesh mesh = Piece(West + px * PieceCells * Cell, South + pz * PieceCells * Cell);
                if (mesh == null) continue;
                mesh.name = $"Landscape_Ground_{px}_{pz}";
                if (first == null) AssetDatabase.CreateAsset(first = mesh, MeshPath);
                else AssetDatabase.AddObjectToAsset(mesh, first);
                triangles += (int)mesh.GetIndexCount(0) / 3;

                var go = new GameObject(mesh.name);
                go.transform.SetParent(group, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = go.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = LandscapeKitBuilder.Ground;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
            }
            AssetDatabase.SaveAssets();
            return triangles;
        }

        // One 64 m piece; cells that lie wholly under the Academy (more than 3 m inside its edge) are left out.
        private static Mesh Piece(float x0, float z0)
        {
            const int n = PieceCells + 1;
            var vertices = new Vector3[n * n];
            var normals = new Vector3[n * n];
            var uvs = new Vector2[n * n];
            var inside = new bool[n * n];
            for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
            {
                float x = x0 + i * Cell, z = z0 + j * Cell;
                int v = i * n + j;
                vertices[v] = new Vector3(x, LandscapeShape.Height(x, z), z);
                normals[v] = new Vector3(LandscapeShape.Height(x - 1f, z) - LandscapeShape.Height(x + 1f, z), 2f,
                    LandscapeShape.Height(x, z - 1f) - LandscapeShape.Height(x, z + 1f)).normalized;
                uvs[v] = new Vector2(x, z) / TextureMetres;
                inside[v] = LandscapeShape.Distance(x, z) < -3f;
            }
            var indices = new List<int>();
            for (int i = 0; i < PieceCells; i++)
            for (int j = 0; j < PieceCells; j++)
            {
                int a = i * n + j, b = a + 1, c = a + n, d = c + 1;
                if (inside[a] || inside[b] || inside[c] || inside[d]) continue;
                indices.AddRange(new[] { a, b, d, a, d, c });
            }
            if (indices.Count == 0) return null;
            var mesh = new Mesh { vertices = vertices, normals = normals, uv = uvs };
            mesh.SetTriangles(indices, 0);
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
