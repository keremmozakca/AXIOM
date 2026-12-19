// Edit-mode tool. Menu: AXIOM/Art/Build Architecture Kit + Test Scene.
// Runs ArchitectureKitBuilder (materials, prefabs), then builds Scenes/Dev/KitTest.unity: a small gothic hall
// (8 x 16 m) with a doorway, lancet windows, corner piers, columns, a gallery reached by stairs with a railing,
// gable walls and a slate roof, and a cobbled forecourt. It bakes a NavMesh there and logs whether an agent can
// walk from the forecourt through the door and up the stairs to the gallery: the kit's "done" test.
// The test scene is not part of the build; the Academy is rebuilt with the kit in the next step.
using System.IO;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.EditorTools
{
    public static class KitTestSceneBuilder
    {
        private const string ScenePath = "Assets/_Project/Scenes/Dev/KitTest.unity";

        [MenuItem("AXIOM/Art/Build Architecture Kit + Test Scene")]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            ArchitectureKitBuilder.BuildPrefabs(ArchitectureKitBuilder.BuildMaterials());
            LogModuleBounds();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            Transform level = new GameObject("Level").transform;
            BuildHall(level);

            var surface = level.gameObject.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.Children;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.layerMask = LayerMask.GetMask("Environment");
            surface.BuildNavMesh();
            CheckPath("forecourt -> hall", new Vector3(-2f, 0f, -2f), new Vector3(-2f, 0f, 6f));
            CheckPath("hall -> gallery", new Vector3(-2f, 0f, 6f), new Vector3(-2f, 2f, 14f));

            Camera.main.transform.SetPositionAndRotation(new Vector3(11f, 7f, -9f),
                Quaternion.LookRotation(new Vector3(0f, 3f, 8f) - new Vector3(11f, 7f, -9f)));
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("[AXIOM] Architecture kit built; test hall saved to " + ScenePath);
        }

        private static void BuildHall(Transform level)
        {
            // Floors: cobbled forecourt, parquet hall, marble gallery (top surface at y = 2).
            for (int x = -2; x <= 2; x += 4)
            {
                Place(level, "Floor_4x4_Cobble", new Vector3(x, 0f, -2f), 0f);
                for (int z = 2; z <= 14; z += 4) Place(level, "Floor_4x4_Parquet", new Vector3(x, 0f, z), 0f);
                Place(level, "Floor_4x4_Marble", new Vector3(x, 2f, 14f), 0f);
            }

            // Front wall with the doorway, back wall with windows, long sides alternating window and plain.
            Place(level, "Wall_Door_4m", new Vector3(-2f, 0f, 0f), 0f);
            Place(level, "Wall_Window_4m", new Vector3(2f, 0f, 0f), 0f);
            Place(level, "Wall_Window_4m", new Vector3(-2f, 0f, 16f), 0f);
            Place(level, "Wall_Window_4m", new Vector3(2f, 0f, 16f), 0f);
            for (int z = 2; z <= 14; z += 4)
            {
                string module = z % 8 == 2 ? "Wall_Window_4m" : "Wall_4m_Plaster";
                Place(level, module, new Vector3(-4f, 0f, z), 90f);
                Place(level, module, new Vector3(4f, 0f, z), 90f);
            }
            foreach (float x in new[] { -4f, 4f })
            foreach (float z in new[] { 0f, 16f })
                Place(level, "Pillar_4m", new Vector3(x, 0f, z), 0f);

            Place(level, "Column_4m", new Vector3(-2.2f, 0f, 6f), 0f);
            Place(level, "Column_4m", new Vector3(1f, 0f, 6f), 0f);
            Place(level, "Stairs_2m_Stone", new Vector3(2.7f, 0f, 8f), ForwardAngle("Stairs_2m_Stone"));
            Place(level, "Railing_4m", new Vector3(-2f, 2f, 12f), 0f);

            // Roof: gable ends and two rows of 45 degree slate panels meeting over the middle.
            Place(level, "Wall_Gable_8m", new Vector3(0f, 4f, 0f), 0f);
            Place(level, "Wall_Gable_8m", new Vector3(0f, 4f, 16f), 0f);
            float roofForward = ForwardAngle("Roof_Slope_4m");
            for (int z = 2; z <= 14; z += 4)
            {
                Place(level, "Roof_Slope_4m", new Vector3(-4f, 4f, z), roofForward + 90f); // rises towards +X
                Place(level, "Roof_Slope_4m", new Vector3(4f, 4f, z), roofForward - 90f);  // rises towards -X
            }

            var lamp = new GameObject("Lamp_Warm").AddComponent<Light>();
            lamp.transform.SetParent(level, false);
            lamp.transform.localPosition = new Vector3(0f, 3f, 8f);
            lamp.type = LightType.Point;
            lamp.color = new Color(1f, 0.75f, 0.45f);
            lamp.range = 12f;
            lamp.intensity = 3f;
        }

        private static void Place(Transform parent, string prefab, Vector3 position, float yaw)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(ArchitectureKitBuilder.Load(prefab), parent);
            go.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
        }

        // Stairs and roof panels climb along their local forward. Unity's FBX axis conversion may flip it,
        // so measure where the mesh sits: centre at +Z means it climbs towards +Z (angle 0), else 180.
        private static float ForwardAngle(string prefab)
        {
            var renderer = ArchitectureKitBuilder.Load(prefab).GetComponentInChildren<MeshFilter>();
            return renderer.sharedMesh.bounds.center.z * renderer.transform.lossyScale.z >= 0f ? 0f : 180f;
        }

        private static void LogModuleBounds()
        {
            foreach (string module in ArchitectureKitBuilder.Modules)
            {
                GameObject prefab = ArchitectureKitBuilder.Load(module);
                Bounds bounds = prefab.GetComponentInChildren<MeshFilter>().sharedMesh.bounds;
                Debug.Log($"[AXIOM] {module}: size {bounds.size}, centre {bounds.center}, root rotation {prefab.transform.rotation.eulerAngles}");
            }
        }

        private static void CheckPath(string label, Vector3 from, Vector3 to)
        {
            var path = new NavMeshPath();
            bool found = NavMesh.SamplePosition(from, out NavMeshHit start, 1f, NavMesh.AllAreas) &
                         NavMesh.SamplePosition(to, out NavMeshHit end, 1f, NavMesh.AllAreas);
            if (found) NavMesh.CalculatePath(start.position, end.position, NavMesh.AllAreas, path);
            Debug.Log($"[AXIOM] NavMesh {label}: {(found ? path.status.ToString() : "point not on NavMesh")}");
        }
    }
}
