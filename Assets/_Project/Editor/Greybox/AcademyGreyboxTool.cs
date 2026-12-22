// Edit-mode tool: builds the Academy (REDESIGN_PLAN §2) from the gothic architecture kit under a "Level" root:
// Lecture Hall A (Amphitheatre), the main block (corridors, dormitory, offices, meeting room), the open-air
// theatre, the Courtyard, the Great Library, the Laboratory wing, the Service Walk and the free-standing Clock Tower,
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
            LandscapeKitBuilder.Init(); // the theatre's garden uses the forest's trees and floor
            Transform level = EditorAssetUtils.FindOrCreateRoot("Level").transform;

            BuildGround(level);
            BuildZone(level, AmphitheatreBuilder.RootName, AmphitheatreBuilder.Build, AmphitheatreBuilder.BuildGeometry);
            BuildZone(level, MainBlockBuilder.RootName, MainBlockBuilder.Build, MainBlockBuilder.BuildGeometry);
            BuildZone(level, TheatreBuilder.RootName, TheatreBuilder.Build, TheatreBuilder.BuildGeometry);
            BuildZone(level, CourtyardBuilder.RootName, CourtyardBuilder.Build, CourtyardBuilder.BuildGeometry);
            BuildZone(level, LibraryBuilder.RootName, LibraryBuilder.Build, LibraryBuilder.BuildGeometry);
            BuildZone(level, LabBuilder.RootName, LabBuilder.Build, LabBuilder.BuildGeometry);
            BuildZone(level, ServiceWalkBuilder.RootName, ServiceWalkBuilder.Build, ServiceWalkBuilder.BuildGeometry);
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

        // Ground at y = 0: the Courtyard (with its east extension) and the open ground west of the main block
        // round the theatre bowl. The main block, the Library, the Laboratory and the Service Walk have their own
        // floors; the theatre has its sunken orchestra. Low walls with iron fences close the outer edges; the forest
        // and the city beyond them are scenery (LandscapeSetupTool, step 27).
        private static void BuildGround(Transform level)
        {
            Transform old = level.Find("Ground");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            Transform ground = GreyboxKit.Group(level, "Ground");
            KitPlacer.Floor(ground, "Ground_Courtyard", new Vector3(12f, -0.5f, 41.375f), new Vector3(64.5f, 1f, 29.75f), "Cobble");
            KitPlacer.Floor(ground, "Ground_Apron", new Vector3(-38.25f, -0.5f, 5.25f), new Vector3(11.5f, 1f, 42.5f), "Cobble");
            KitPlacer.Floor(ground, "Ground_WestPath", new Vector3(-32.125f, -0.5f, 37.25f), new Vector3(23.75f, 1f, 21.5f), "Cobble");
            KitPlacer.Floor(ground, "Ground_Theatre_S", new Vector3(-60f, -0.5f, -8.5f), new Vector3(32f, 1f, 15f), "Garden");
            KitPlacer.Floor(ground, "Ground_Theatre_N", new Vector3(-60f, -0.5f, 37.5f), new Vector3(32f, 1f, 21f), "Garden");
            KitPlacer.Floor(ground, "Ground_Theatre_W", new Vector3(-74f, -0.5f, 13f), new Vector3(4f, 1f, 28f), "Garden");
            ServiceWalkBuilder.LowWall(ground, "Edge_W", new Vector3(-76f, 0f, -16f), new Vector3(-76f, 0f, 48f));
            ServiceWalkBuilder.LowWall(ground, "Edge_S", new Vector3(-76f, 0f, -16f), new Vector3(-32.5f, 0f, -16f));
            ServiceWalkBuilder.LowWall(ground, "Edge_SE", new Vector3(-32.5f, 0f, -16f), new Vector3(-32.5f, 0f, -12.5f));
            ServiceWalkBuilder.LowWall(ground, "Edge_N", new Vector3(-76f, 0f, 48f), new Vector3(CourtyardBuilder.WestEdge, 0f, 48f));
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
            CheckRoutes(level, MainBlockBuilder.RootName, "PatrolRoute_EastCorridor", "PatrolRoute_GrandCorridor");
            CheckRoutes(level, TheatreBuilder.RootName, "PatrolRoute_Theatre");
            CheckRoutes(level, CourtyardBuilder.RootName, "PatrolRoute_A_West", "PatrolRoute_B_East", "PatrolRoute_C_Tower");
            CheckRoutes(level, LibraryBuilder.RootName, "PatrolRoute_Hall", "PatrolRoute_Gallery");
            CheckRoutes(level, ServiceWalkBuilder.RootName, "PatrolRoute_ServiceWalk");
            Transform spawn = level.Find(AmphitheatreBuilder.RootName + "/Markers/PlayerSpawn");
            Vector3 corridor = new Vector3(14.5f, 0f, 22.5f);
            CheckPath("PlayerSpawn -> Grand Corridor", spawn.position, corridor);
            CheckPath("Grand Corridor -> dormitory", corridor, MainBlockBuilder.DormDoor + new Vector3(-3f, 0f, 0f));
            CheckPath("Grand Corridor -> Lenz's office", corridor, MainBlockBuilder.LenzOfficeDoor + new Vector3(3f, 0f, 0f));
            CheckPath("Grand Corridor -> Prof. Vale's office", corridor, MainBlockBuilder.ValeOfficeDoor + new Vector3(3f, 0f, 0f));
            CheckPath("Grand Corridor -> meeting room", corridor, MainBlockBuilder.MeetingDoor + new Vector3(5f, 0f, 0f));
            CheckPath("Grand Corridor -> west door", corridor, MainBlockBuilder.WestDoor + new Vector3(1.5f, 0f, 0f));
            Vector3 outsideWestDoor = MainBlockBuilder.WestDoor + new Vector3(-1.8f, 0f, 0f);
            CheckPath("West door -> theatre orchestra", outsideWestDoor, TheatreBuilder.Centre + new Vector3(4f, TheatreBuilder.FloorY, 0f));
            CheckPath("West door -> Courtyard west gate", outsideWestDoor, CourtyardBuilder.WestGate + new Vector3(-1.5f, 0f, 0f));
            CheckPath("West gate -> Library gate", CourtyardBuilder.WestGate + new Vector3(2f, 0f, 0f), new Vector3(0f, 0f, 54.5f));
            Vector3 libraryEntrance = new Vector3(0f, 0f, 58.5f);
            CheckPath("Library entrance -> east gallery", libraryEntrance, new Vector3(14f, LibraryBuilder.GalleryHeight, 74f));
            CheckPath("Library entrance -> archive door", libraryEntrance, new Vector3(-10f, 0f, 83.4f));
            CheckPath("Archive door -> Laboratory door", new Vector3(-10f, 0f, 86.2f), new Vector3(10f, 0f, 95.6f));
            CheckRoutes(level, LabBuilder.RootName, "PatrolRoute_LabWest", "PatrolRoute_LabEast", "PatrolRoute_Capacitor");
            Vector3 labEntrance = new Vector3(10f, 0f, 98.2f);
            CheckPath("Lab entrance -> fuse box", labEntrance, new Vector3(-6.6f, 0f, 110f));
            CheckPath("Lab entrance -> panel door", labEntrance, LabBuilder.PanelDoor + new Vector3(0f, 0f, -1.2f));
            CheckPath("Panel door -> capacitor console", LabBuilder.PanelDoor + new Vector3(0f, 0f, 1.2f), new Vector3(4f, 0f, 123.2f));
            CheckPath("Capacitor console -> service door", new Vector3(4f, 0f, 123.2f), LabBuilder.ServiceDoor + new Vector3(-1.2f, 0f, 0f));
            CheckPath("Service door -> tower door", LabBuilder.ServiceDoor + new Vector3(1.8f, 0f, 0f), TowerBuilder.Entrance + new Vector3(0f, 0f, -1.5f));
            CheckRoutes(level, TowerBuilder.RootName, "PatrolRoute_TowerGround", "PatrolRoute_TowerGallery");
            Vector3 towerEntrance = TowerBuilder.Entrance + new Vector3(0f, 0f, 1.5f);
            CheckPath("Tower entrance -> plans table", towerEntrance, TowerBuilder.W(new Vector3(0.5f, TowerBuilder.Gallery1, 146.6f)));
            CheckPath("Tower entrance -> radio console", towerEntrance, TowerBuilder.W(new Vector3(4f, TowerBuilder.Gallery2, 146.8f)));
            CheckPath("Tower entrance -> roof escape", towerEntrance, TowerBuilder.W(new Vector3(10.5f, TowerBuilder.RoofHeight, 147.8f)));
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
