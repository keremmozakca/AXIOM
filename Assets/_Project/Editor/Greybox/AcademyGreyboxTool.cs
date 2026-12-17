// Edit-mode tool: builds the Amphitheatre and Courtyard grey-box under a "Level" root in Academy.unity,
// bakes one NavMesh for the whole level, moves the player to the Amphitheatre spawn and saves the scene.
// Zones that already exist are skipped (delete a zone root to rebuild it); the NavMesh is always re-baked.
// The old player test yard is moved aside, switched off and tagged EditorOnly so it never ships.
using System.IO;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace Axiom.EditorTools
{
    public static class AcademyGreyboxTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string NavMeshFolder = "Assets/_Project/Scenes/Academy";
        private const string NavMeshAssetPath = NavMeshFolder + "/NavMesh-Level.asset";

        // NavMesh agent (Humanoid) size from the GDD: radius 0.35 m. Climb 0.35 m keeps NPCs off the 0.5 m tiers.
        private const float AgentRadius = 0.35f;
        private const float AgentHeight = 1.8f;
        private const float AgentClimb = 0.35f;
        private const float AgentSlope = 45f;

        [MenuItem("AXIOM/Setup/3. Build Academy Greybox (Amphitheatre + Courtyard)")]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Scene scene = SceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath) scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);

            GreyboxKit.Init();
            Transform level = EditorAssetUtils.FindOrCreateRoot("Level").transform;

            BuildGround(level);
            BuildZone(level, AmphitheatreBuilder.RootName, AmphitheatreBuilder.Build);
            BuildZone(level, CourtyardBuilder.RootName, CourtyardBuilder.Build);

            ParkTestArea();
            MovePlayerToSpawn(level);
            ConfigureAgentType();
            BakeNavMesh(level);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[AXIOM] Academy grey-box built and NavMesh baked.");
        }

        private static void BuildZone(Transform level, string rootName, System.Action<Transform> build)
        {
            if (level.Find(rootName) != null)
            {
                Debug.Log($"[AXIOM] {rootName} already exists, skipped. Delete it to rebuild.");
                return;
            }
            build(level);
        }

        // Ground at y = 0. Only the Courtyard floor is walkable; the strips outside the walls (seen through the
        // Amphitheatre windows) are not, so NPCs never pick a point they cannot reach.
        // The sunken Amphitheatre (x -12.5..12.5, z -0.5..20.5) is left open.
        private static void BuildGround(Transform level)
        {
            if (level.Find("Ground") != null) return;
            Transform ground = GreyboxKit.Group(level, "Ground");
            Material dark = GreyboxKit.Dark;
            GreyboxKit.Floor(ground, "Ground_Courtyard", new Vector3(0f, -0.5f, 38.25f), new Vector3(40f, 1f, 35.5f), dark);
            GreyboxKit.Block(ground, "Outside_W", new Vector3(-23f, -0.5f, 28f), new Vector3(6f, 1f, 68f), dark);
            GreyboxKit.Block(ground, "Outside_E", new Vector3(23f, -0.5f, 28f), new Vector3(6f, 1f, 68f), dark);
            GreyboxKit.Block(ground, "Outside_N", new Vector3(0f, -0.5f, 59f), new Vector3(40f, 1f, 6f), dark);
            GreyboxKit.Block(ground, "Outside_SW", new Vector3(-16.25f, -0.5f, 7.25f), new Vector3(7.5f, 1f, 26.5f), dark);
            GreyboxKit.Block(ground, "Outside_SE", new Vector3(16.25f, -0.5f, 7.25f), new Vector3(7.5f, 1f, 26.5f), dark);
            GreyboxKit.Block(ground, "Outside_S", new Vector3(0f, -0.5f, -3.25f), new Vector3(25f, 1f, 5.5f), dark);
        }

        private static void ParkTestArea()
        {
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root.name != "PlayerTestArea") continue;
                root.transform.position = new Vector3(-100f, 0f, 0f);
                root.tag = "EditorOnly";
                root.SetActive(false);
            }
        }

        private static void MovePlayerToSpawn(Transform level)
        {
            Transform spawn = level.Find(AmphitheatreBuilder.RootName + "/Markers/PlayerSpawn");
            GameObject player = EditorAssetUtils.FindOrCreateRoot("Player");
            GameObject followCamera = EditorAssetUtils.FindOrCreateRoot("PlayerFollowCamera");
            if (spawn == null) return;

            player.transform.SetPositionAndRotation(spawn.position, spawn.rotation);
            // Put the virtual camera behind the shoulder already, so the first frame does not sweep across the hall.
            Vector3 behindShoulder = spawn.position + spawn.rotation * new Vector3(0.55f, 1.8f, -3.2f);
            followCamera.transform.SetPositionAndRotation(behindShoulder, spawn.rotation);
        }

        // Writes the Humanoid agent size into ProjectSettings/NavMeshAreas.asset (same as the Navigation window).
        private static void ConfigureAgentType()
        {
            var settingsAsset = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/NavMeshAreas.asset")[0]);
            SerializedProperty humanoid = settingsAsset.FindProperty("m_Settings").GetArrayElementAtIndex(0);
            humanoid.FindPropertyRelative("agentRadius").floatValue = AgentRadius;
            humanoid.FindPropertyRelative("agentHeight").floatValue = AgentHeight;
            humanoid.FindPropertyRelative("agentClimb").floatValue = AgentClimb;
            humanoid.FindPropertyRelative("agentSlope").floatValue = AgentSlope;
            settingsAsset.ApplyModifiedPropertiesWithoutUndo();
        }

        // One NavMeshSurface on the Level root. It only collects colliders under Level on the Environment layer,
        // so the player, the parked test yard and invisible window glass are ignored.
        private static void BakeNavMesh(Transform level)
        {
            var surface = EditorAssetUtils.GetOrAdd<NavMeshSurface>(level.gameObject);
            surface.agentTypeID = NavMesh.GetSettingsByIndex(0).agentTypeID;
            surface.collectObjects = CollectObjects.Children;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.layerMask = LayerMask.GetMask("Environment");

            surface.RemoveData();
            surface.BuildNavMesh();

            if (!AssetDatabase.IsValidFolder(NavMeshFolder))
                AssetDatabase.CreateFolder(Path.GetDirectoryName(NavMeshFolder).Replace('\\', '/'), Path.GetFileName(NavMeshFolder));
            AssetDatabase.DeleteAsset(NavMeshAssetPath);
            AssetDatabase.CreateAsset(surface.navMeshData, NavMeshAssetPath);
            EditorUtility.SetDirty(surface);
            AssetDatabase.SaveAssets();
        }
    }
}
