// Edit-mode tool for the guard AI slice. Menu: AXIOM/Setup/4. Place Guards (all zones).
//   1. Creates the shared assets: GuardProfile, NoiseSettings, the Noise and GuardAlert event channels.
//   2. Adds the stealth components to the Player (health, footstep noise, StealthTarget) and wires them.
//   3. Turns each zone's route markers into PatrolRoute components (with wait times).
//   4. Rebuilds the guard prefab and places one guard instance under "NPCs" per route (two in the Courtyard,
//      two in the Library, three in the Laboratory, two in the Clock Tower; a zone that is not built yet is skipped)
//      (each instance's suspicion indicator is pointed at the Main Camera).
// Then it saves Academy.unity. Safe to run again: existing objects are reused and re-wired.
using Axiom.AI;
using Axiom.AI.Guard;
using Axiom.Core.Events;
using Axiom.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class GuardSetupTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string ProfilePath = "Assets/_Project/Data/Guards/GuardProfile_Concordat.asset";
        private const string NoiseSettingsPath = "Assets/_Project/Data/Player/NoiseSettings.asset";
        private const string NoiseChannelPath = "Assets/_Project/Data/Events/NoiseChannel.asset";
        private const string AlertChannelPath = "Assets/_Project/Data/Events/GuardAlertChannel.asset";

        private readonly struct GuardSpec
        {
            public readonly string Name;
            public readonly string Zone;
            public readonly string RouteName;
            public readonly float[] WaitSeconds;
            public readonly GuardPrefabBuilder.Look Look;

            public GuardSpec(string name, string zone, string routeName, float[] waitSeconds,
                GuardPrefabBuilder.Look look = GuardPrefabBuilder.Look.Helmet)
            {
                Name = name;
                Zone = zone;
                RouteName = routeName;
                WaitSeconds = waitSeconds;
                Look = look;
            }
        }

        private static readonly GuardSpec[] Guards =
        {
            new GuardSpec("Guard_Courtyard_A", CourtyardBuilder.RootName, "PatrolRoute_A_West", new[] { 2f, 3f, 0f, 2f }, GuardPrefabBuilder.Look.Greatcoat),
            new GuardSpec("Guard_Courtyard_B", CourtyardBuilder.RootName, "PatrolRoute_B_East", new[] { 3f, 2f, 0f, 2f }, GuardPrefabBuilder.Look.Greatcoat),
            // REDESIGN_PLAN §8.3: the main block, the theatre, the tower's yard and the Service Walk.
            new GuardSpec("Guard_EastCorridor", MainBlockBuilder.RootName, "PatrolRoute_EastCorridor", new[] { 4f, 4f }),
            new GuardSpec("Guard_GrandCorridor", MainBlockBuilder.RootName, "PatrolRoute_GrandCorridor", new[] { 3f, 3f }, GuardPrefabBuilder.Look.Lantern),
            new GuardSpec(MeetingOfficerName, MainBlockBuilder.RootName, "PatrolRoute_Meeting", new[] { 8f, 8f }, GuardPrefabBuilder.Look.Officer),
            new GuardSpec("Guard_Theatre", TheatreBuilder.RootName, "PatrolRoute_Theatre", new[] { 3f, 2f, 4f, 0f }, GuardPrefabBuilder.Look.Lantern),
            new GuardSpec("Guard_Courtyard_Tower", CourtyardBuilder.RootName, "PatrolRoute_C_Tower", new[] { 2f, 2f, 2f, 2f }, GuardPrefabBuilder.Look.Greatcoat),
            new GuardSpec("Guard_ServiceWalk", ServiceWalkBuilder.RootName, "PatrolRoute_ServiceWalk", new[] { 4f, 4f }, GuardPrefabBuilder.Look.Greatcoat),
            new GuardSpec("Guard_Library_Hall", LibraryBuilder.RootName, "PatrolRoute_Hall", new[] { 3f, 2f, 3f, 2f }),
            new GuardSpec(ArchivistName, LibraryBuilder.RootName, "PatrolRoute_Gallery", new[] { 3f, 0f, 3f, 0f }),
            new GuardSpec(LabWestName, LabBuilder.RootName, "PatrolRoute_LabWest", new[] { 3f, 2f, 0f, 3f }),
            new GuardSpec(LabEastName, LabBuilder.RootName, "PatrolRoute_LabEast", new[] { 2f, 3f, 2f, 0f }),
            new GuardSpec("Guard_Lab_Capacitor", LabBuilder.RootName, "PatrolRoute_Capacitor", new[] { 3f, 2f, 3f, 2f }),
            new GuardSpec("Guard_Tower_Ground", TowerBuilder.RootName, "PatrolRoute_TowerGround", new[] { 3f, 2f, 3f, 2f }),
            new GuardSpec("Guard_Tower_Gallery", TowerBuilder.RootName, "PatrolRoute_TowerGallery", new[] { 2f, 4f, 0f, 3f }, GuardPrefabBuilder.Look.Officer),
        };

        public const string ArchivistName = "Guard_Library_Archivist"; // carries the archive key
        public const string LabWestName = "Guard_Lab_West"; // the two lab guards that answer the fuse box
        public const string LabEastName = "Guard_Lab_East";
        public const string MeetingOfficerName = "Guard_MeetingOfficer"; // paces at the head of the meeting table

        [MenuItem("AXIOM/Setup/4. Place Guards (all zones)")]
        public static void Run()
        {
            if (!UiKit.EnsureTmpEssentials()) return; // the suspicion indicator uses TextMeshPro
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            }

            var profile = EditorAssetUtils.LoadOrCreate<GuardProfile>(ProfilePath);
            var noiseSettings = EditorAssetUtils.LoadOrCreate<NoiseSettings>(NoiseSettingsPath);
            var noiseChannel = EditorAssetUtils.LoadOrCreate<NoiseEventChannel>(NoiseChannelPath);
            var alertChannel = EditorAssetUtils.LoadOrCreate<GuardAlertChannel>(AlertChannelPath);

            StealthTarget target = SetUpPlayer(noiseSettings, noiseChannel);
            if (target == null) return;

            Transform level = EditorAssetUtils.FindOrCreateRoot("Level").transform;
            var prefabs = new System.Collections.Generic.Dictionary<GuardPrefabBuilder.Look, GameObject>();
            foreach (GuardPrefabBuilder.Look look in System.Enum.GetValues(typeof(GuardPrefabBuilder.Look)))
                prefabs[look] = GuardPrefabBuilder.Build(look, profile, noiseChannel, alertChannel);
            Transform npcs = EditorAssetUtils.FindOrCreateRoot("NPCs").transform;

            foreach (GuardSpec spec in Guards)
            {
                Transform routeTransform = level.Find($"{spec.Zone}/Markers/{spec.RouteName}");
                if (routeTransform == null)
                {
                    Debug.LogWarning($"[AXIOM] {spec.RouteName} not found, {spec.Name} skipped. Run 'AXIOM/Setup/3. Build Academy Level'.");
                    continue;
                }
                PatrolRoute route = SetUpRoute(routeTransform, spec.WaitSeconds);
                PlaceGuard(spec.Name, prefabs[spec.Look], npcs, route, target);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[AXIOM] Guards placed in every zone.");
        }

        // Called by batch mode: Unity.exe -batchmode -executeMethod Axiom.EditorTools.GuardSetupTool.RunFromCommandLine
        public static void RunFromCommandLine()
        {
            EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            Run();
        }

        private static StealthTarget SetUpPlayer(NoiseSettings noiseSettings, NoiseEventChannel noiseChannel)
        {
            GameObject player = EditorAssetUtils.FindOrCreateRoot("Player");
            if (!player.TryGetComponent(out PlayerMotor motor) || !player.TryGetComponent(out PlayerStance stance))
            {
                Debug.LogError("[AXIOM] Player is missing. Run 'AXIOM/Setup/2. Build Player and Camera' first.");
                return null;
            }

            var health = EditorAssetUtils.GetOrAdd<PlayerHealth>(player);
            var emitter = EditorAssetUtils.GetOrAdd<PlayerNoiseEmitter>(player);
            var target = EditorAssetUtils.GetOrAdd<StealthTarget>(player);

            EditorAssetUtils.Wire(emitter, ("settings", noiseSettings), ("noiseChannel", noiseChannel),
                ("motor", motor), ("stance", stance));
            EditorAssetUtils.Wire(target, ("controller", player.GetComponent<CharacterController>()),
                ("stance", stance), ("motor", motor), ("health", health));
            return target;
        }

        internal static PatrolRoute SetUpRoute(Transform routeTransform, float[] waitSeconds)
        {
            var route = EditorAssetUtils.GetOrAdd<PatrolRoute>(routeTransform.gameObject);
            var so = new SerializedObject(route);
            SerializedProperty waypoints = so.FindProperty("waypoints");
            waypoints.arraySize = routeTransform.childCount;
            for (int i = 0; i < routeTransform.childCount; i++)
            {
                SerializedProperty element = waypoints.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("point").objectReferenceValue = routeTransform.GetChild(i);
                element.FindPropertyRelative("waitSeconds").floatValue = i < waitSeconds.Length ? waitSeconds[i] : 0f;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            return route;
        }

        private static void PlaceGuard(string name, GameObject prefab, Transform parent, PatrolRoute route, StealthTarget target)
        {
            Transform existing = parent.Find(name);
            // A guard who changed clothes comes from another prefab: replace him (the later setup steps wire him again).
            if (existing != null && PrefabUtility.GetCorrespondingObjectFromSource(existing.gameObject) != prefab)
            {
                Object.DestroyImmediate(existing.gameObject);
                existing = null;
            }
            GameObject guard = existing != null
                ? existing.gameObject
                : (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            guard.name = name;

            // Start on the first waypoint, facing the second one.
            Vector3 start = route.GetPosition(0);
            Vector3 toNext = route.GetPosition(1) - start;
            toNext.y = 0f;
            guard.transform.SetPositionAndRotation(start, Quaternion.LookRotation(toNext));

            EditorAssetUtils.Wire(guard.GetComponent<GuardBrain>(), ("target", target), ("patrolRoute", route));
            EditorAssetUtils.Wire(guard.GetComponent<VisionSensor>(), ("target", target));
            EditorAssetUtils.Wire(guard.GetComponentInChildren<Axiom.UI.SuspicionIndicator>(),
                ("cameraTransform", EditorAssetUtils.FindOrCreateRoot("Main Camera").transform));
        }
    }
}
