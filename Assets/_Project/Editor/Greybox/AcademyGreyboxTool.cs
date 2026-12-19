// Edit-mode tool: builds the Amphitheatre, Courtyard, Great Library, Laboratory wing and Clock Tower from the gothic architecture kit under a "Level" root
// in Academy.unity, bakes one NavMesh for the whole level, moves the player to the Amphitheatre spawn and saves.
// Re-running it rebuilds the ground and each zone's Geometry but keeps its Markers, so guard routes, pickups,
// checkpoints and every reference to a marker survive. The NavMesh is always re-baked.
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

        [MenuItem("AXIOM/Setup/3. Build Academy Level (all zones)")]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Scene scene = SceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath) scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);

            KitPlacer.Init();
            Transform level = EditorAssetUtils.FindOrCreateRoot("Level").transform;

            BuildGround(level);
            BuildZone(level, AmphitheatreBuilder.RootName, AmphitheatreBuilder.Build, AmphitheatreBuilder.BuildGeometry);
            BuildZone(level, CourtyardBuilder.RootName, CourtyardBuilder.Build, CourtyardBuilder.BuildGeometry);
            BuildZone(level, LibraryBuilder.RootName, LibraryBuilder.Build, LibraryBuilder.BuildGeometry);
            BuildZone(level, LabBuilder.RootName, LabBuilder.Build, LabBuilder.BuildGeometry);
            BuildZone(level, TowerBuilder.RootName, TowerBuilder.Build, TowerBuilder.BuildGeometry);

            ParkTestArea();
            MovePlayerToSpawn(level);
            ConfigureAgentType();
            BakeNavMesh(level);
            CheckPaths(level);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[AXIOM] Academy level built from the gothic kit and NavMesh baked.");
        }

        // New zone: geometry and markers. Existing zone: only the Geometry child is replaced.
        private static void BuildZone(Transform level, string rootName, System.Action<Transform> build,
            System.Action<Transform> buildGeometry)
        {
            Transform zone = level.Find(rootName);
            if (zone == null)
            {
                build(level);
                return;
            }
            Transform oldGeometry = zone.Find("Geometry");
            if (oldGeometry != null) Object.DestroyImmediate(oldGeometry.gameObject);
            buildGeometry(zone);
            zone.Find("Geometry").SetAsFirstSibling();
        }

        // Ground at y = 0. Only the Courtyard floor is walkable; the strips outside the walls (seen through the
        // Amphitheatre windows) are not, so NPCs never pick a point they cannot reach.
        // The sunken Amphitheatre (x -12.5..12.5, z -0.5..20.5) is left open; the Library has its own floor.
        private static void BuildGround(Transform level)
        {
            Transform old = level.Find("Ground");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            Transform ground = GreyboxKit.Group(level, "Ground");
            KitPlacer.Floor(ground, "Ground_Courtyard", new Vector3(0f, -0.5f, 38.25f), new Vector3(40f, 1f, 35.5f), "Cobble");
            KitPlacer.Box(ground, "Outside_W", new Vector3(-23f, -0.5f, 28f), new Vector3(6f, 1f, 68f), "Cobble");
            KitPlacer.Box(ground, "Outside_E", new Vector3(23f, -0.5f, 28f), new Vector3(6f, 1f, 68f), "Cobble");
            KitPlacer.Box(ground, "Outside_SW", new Vector3(-16.25f, -0.5f, 7.25f), new Vector3(7.5f, 1f, 26.5f), "Cobble");
            KitPlacer.Box(ground, "Outside_SE", new Vector3(16.25f, -0.5f, 7.25f), new Vector3(7.5f, 1f, 26.5f), "Cobble");
            KitPlacer.Box(ground, "Outside_S", new Vector3(0f, -0.5f, -3.25f), new Vector3(25f, 1f, 5.5f), "Cobble");
            ground.SetAsFirstSibling();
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

        // For tools that add level objects after the build (gameplay props): bake again and re-check the routes.
        public static void RebakeNavMesh()
        {
            Transform level = EditorAssetUtils.FindOrCreateRoot("Level").transform;
            BakeNavMesh(level);
            CheckPaths(level);
        }

        // Logs whether NPCs can walk every leg of each patrol route, and whether the player spawn connects to the
        // Courtyard gate, and each stretch of the Library between its doors. Closed doors carve the NavMesh even
        // in edit mode (NavMeshObstacle), so no check crosses a door. Anything but PathComplete is an error.
        private static void CheckPaths(Transform level)
        {
            CheckRoutes(level, CourtyardBuilder.RootName, "PatrolRoute_A_West", "PatrolRoute_B_East");
            CheckRoutes(level, LibraryBuilder.RootName, "PatrolRoute_Hall", "PatrolRoute_Gallery");
            Transform spawn = level.Find(AmphitheatreBuilder.RootName + "/Markers/PlayerSpawn");
            CheckPath("PlayerSpawn -> Library gate", spawn.position, new Vector3(0f, 0f, 54.5f));
            Vector3 libraryEntrance = new Vector3(0f, 0f, 58.5f);
            CheckPath("Library entrance -> east gallery", libraryEntrance, new Vector3(14f, LibraryBuilder.GalleryHeight, 74f));
            CheckPath("Library entrance -> archive door", libraryEntrance, new Vector3(-10f, 0f, 83.4f));
            CheckPath("Archive door -> Laboratory door", new Vector3(-10f, 0f, 86.2f), new Vector3(10f, 0f, 95.6f));
            CheckRoutes(level, LabBuilder.RootName, "PatrolRoute_LabWest", "PatrolRoute_LabEast", "PatrolRoute_Capacitor");
            Vector3 labEntrance = new Vector3(10f, 0f, 98.2f);
            CheckPath("Lab entrance -> fuse box", labEntrance, new Vector3(-6.6f, 0f, 110f));
            CheckPath("Lab entrance -> panel door", labEntrance, LabBuilder.PanelDoor + new Vector3(0f, 0f, -1.2f));
            CheckPath("Panel door -> capacitor console", LabBuilder.PanelDoor + new Vector3(0f, 0f, 1.2f), new Vector3(4f, 0f, 123.2f));
            CheckPath("Capacitor console -> tower door", new Vector3(4f, 0f, 123.2f), LabBuilder.TowerDoor + new Vector3(0f, 0f, -1.2f));
            CheckRoutes(level, TowerBuilder.RootName, "PatrolRoute_TowerGround", "PatrolRoute_TowerGallery");
            Vector3 towerEntrance = LabBuilder.TowerDoor + new Vector3(0f, 0f, 1.5f);
            CheckPath("Tower entrance -> plans table", towerEntrance, new Vector3(0.5f, TowerBuilder.Gallery1, 146.6f));
            CheckPath("Tower entrance -> radio console", towerEntrance, new Vector3(4f, TowerBuilder.Gallery2, 146.8f));
            CheckPath("Tower entrance -> roof escape", towerEntrance, new Vector3(10.5f, TowerBuilder.RoofHeight, 147.8f));
            Transform rally = level.Find(TowerBuilder.RootName + "/Markers/AlarmRallyPoints");
            if (rally != null)
                for (int i = 0; i < rally.childCount; i++)
                    CheckPath($"Tower entrance -> alarm rally point {i}", towerEntrance, rally.GetChild(i).position);
        }

        private static void CheckRoutes(Transform level, string zone, params string[] routes)
        {
            foreach (string route in routes)
            {
                Transform r = level.Find($"{zone}/Markers/{route}");
                if (r == null) continue;
                for (int i = 0; i < r.childCount; i++)
                    CheckPath($"{route} {i}->{(i + 1) % r.childCount}", r.GetChild(i).position, r.GetChild((i + 1) % r.childCount).position);
            }
        }

        private static void CheckPath(string label, Vector3 from, Vector3 to)
        {
            var path = new NavMeshPath();
            bool onMesh = NavMesh.SamplePosition(from, out NavMeshHit a, 1f, NavMesh.AllAreas) &
                          NavMesh.SamplePosition(to, out NavMeshHit b, 1f, NavMesh.AllAreas);
            if (onMesh) NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, path);
            string result = onMesh ? path.status.ToString() : "point not on NavMesh";
            if (result == "PathComplete") Debug.Log($"[AXIOM] NavMesh {label}: PathComplete");
            else Debug.LogError($"[AXIOM] NavMesh {label}: {result}");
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
