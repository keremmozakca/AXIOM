// Edit-mode tool for the guard AI slice. Menu: AXIOM/Setup/4. Place Guards (Courtyard).
//   1. Creates the shared assets: GuardProfile, NoiseSettings, the Noise and GuardAlert event channels.
//   2. Adds the stealth components to the Player (health, footstep noise, StealthTarget) and wires them.
//   3. Turns the courtyard route markers into PatrolRoute components (with wait times).
//   4. Rebuilds the guard prefab and places two guard instances under "NPCs", one per route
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
        private const string MarkersPath = "Zone2_Courtyard/Markers/";

        private readonly struct GuardSpec
        {
            public readonly string Name;
            public readonly string RouteName;
            public readonly float[] WaitSeconds;

            public GuardSpec(string name, string routeName, float[] waitSeconds)
            {
                Name = name;
                RouteName = routeName;
                WaitSeconds = waitSeconds;
            }
        }

        private static readonly GuardSpec[] Guards =
        {
            new GuardSpec("Guard_Courtyard_A", "PatrolRoute_A_West", new[] { 2f, 3f, 0f, 2f }),
            new GuardSpec("Guard_Courtyard_B", "PatrolRoute_B_East", new[] { 3f, 2f, 0f, 2f }),
        };

        [MenuItem("AXIOM/Setup/4. Place Guards (Courtyard)")]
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
            GameObject prefab = GuardPrefabBuilder.Build(profile, noiseChannel, alertChannel);
            Transform npcs = EditorAssetUtils.FindOrCreateRoot("NPCs").transform;

            foreach (GuardSpec spec in Guards)
            {
                Transform routeTransform = level.Find(MarkersPath + spec.RouteName);
                if (routeTransform == null)
                {
                    Debug.LogError($"[AXIOM] {spec.RouteName} not found. Run 'AXIOM/Setup/3. Build Academy Greybox' first.");
                    return;
                }
                PatrolRoute route = SetUpRoute(routeTransform, spec.WaitSeconds);
                PlaceGuard(spec.Name, prefab, npcs, route, target);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[AXIOM] Guards placed in the Courtyard.");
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

        private static PatrolRoute SetUpRoute(Transform routeTransform, float[] waitSeconds)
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
